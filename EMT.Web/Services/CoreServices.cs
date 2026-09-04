using System.Security.Claims;
using EMT.Web.Data;
using EMT.Web.Models;
using EMT.Web.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EMT.Web.Services;
public interface IAuditService { Task LogAsync(string action,string? entityType=null,string? entityId=null,bool success=true,string? details=null,string? userName=null); }
public class AuditService(ApplicationDbContext db,IHttpContextAccessor http):IAuditService { public async Task LogAsync(string action,string? entityType=null,string? entityId=null,bool success=true,string? details=null,string? userName=null) { var c=http.HttpContext; db.AuditLogs.Add(new(){UserId=c?.User.FindFirstValue(ClaimTypes.NameIdentifier),UserName=userName??c?.User.Identity?.Name,Action=action,EntityType=entityType,EntityId=entityId,Success=success,Details=details,IpAddress=c?.Connection.RemoteIpAddress?.ToString()}); await db.SaveChangesAsync(); } }
public interface IPatientService { Task<Patient> RegisterAsync(PatientVm vm); Task UpdateAsync(PatientVm vm); Task ArchiveAsync(int id); Task<List<Patient>> SearchAsync(string? q,int page=1); }
public class PatientService(ApplicationDbContext db,IAuditService audit):IPatientService
{
 public async Task<Patient> RegisterAsync(PatientVm v){ if(v.DateOfBirth.Date>DateTime.UtcNow.Date) throw new ArgumentException("Date of birth cannot be in the future."); var phone=LibyanPhone.Normalize(v.Phone); await using var tx=await db.Database.BeginTransactionAsync(); var seq=(await db.Patients.MaxAsync(x=>(int?)x.PatientId)??0)+1; var p=new Patient{PatientCode=$"EMT-{seq:000000}",FullName=v.FullName.Trim(),DateOfBirth=v.DateOfBirth.Date,Gender=v.Gender,Phone=phone,Address=v.Address,BloodType=v.BloodType}; db.Add(p); await db.SaveChangesAsync(); await tx.CommitAsync(); await audit.LogAsync("PatientRegistered","Patient",p.PatientId.ToString()); return p; }
 public async Task UpdateAsync(PatientVm v){var p=await db.Patients.FindAsync(v.PatientId)??throw new KeyNotFoundException(); if(v.DateOfBirth.Date>DateTime.UtcNow.Date)throw new ArgumentException("Date of birth cannot be in the future."); p.FullName=v.FullName.Trim();p.DateOfBirth=v.DateOfBirth.Date;p.Gender=v.Gender;p.Phone=LibyanPhone.Normalize(v.Phone);p.Address=v.Address;p.BloodType=v.BloodType;p.UpdatedAtUtc=DateTime.UtcNow;await db.SaveChangesAsync();await audit.LogAsync("PatientDemographicsUpdated","Patient",p.PatientId.ToString());}
 public async Task ArchiveAsync(int id){var p=await db.Patients.FindAsync(id)??throw new KeyNotFoundException();p.IsArchived=true;p.UpdatedAtUtc=DateTime.UtcNow;await db.SaveChangesAsync();await audit.LogAsync("PatientArchived","Patient",id.ToString());}
 public Task<List<Patient>> SearchAsync(string? q,int page=1){var x=db.Patients.AsNoTracking().Where(p=>!p.IsArchived);if(!string.IsNullOrWhiteSpace(q)){q=q.Trim();x=x.Where(p=>p.PatientCode.Contains(q)||p.FullName.Contains(q)||p.Phone.Contains(q));}return x.OrderBy(p=>p.FullName).Skip((Math.Max(1,page)-1)*25).Take(25).ToListAsync();}
}
public interface IVisitService { Task<Visit> CreateAsync(VisitVm vm,string doctorId); Task<List<Visit>> HistoryAsync(int patientId); }
public class VisitService(ApplicationDbContext db,IAuditService audit):IVisitService { public async Task<Visit> CreateAsync(VisitVm v,string doctorId){if(string.IsNullOrWhiteSpace(v.Diagnosis)&&string.IsNullOrWhiteSpace(v.ClinicalNotes))throw new ArgumentException("Clinical content is required.");if(!await db.Patients.AnyAsync(x=>x.PatientId==v.PatientId&&!x.IsArchived))throw new KeyNotFoundException();var visit=new Visit{PatientId=v.PatientId,DoctorUserId=doctorId,Symptoms=v.Symptoms,ClinicalNotes=v.ClinicalNotes,Diagnosis=v.Diagnosis,TreatmentPlan=new(){Instructions=v.TreatmentInstructions,FollowUpNotes=v.FollowUpNotes},Medications=v.Medications.Where(x=>!string.IsNullOrWhiteSpace(x.Name)).Select(x=>new Medication{Name=x.Name,Dosage=x.Dosage,Frequency=x.Frequency,Duration=x.Duration,Instructions=x.Instructions}).ToList()};if(!string.IsNullOrWhiteSpace(v.SpeechText))visit.SpeechTranscriptions.Add(new(){DoctorUserId=doctorId,TargetField=v.SpeechTarget??"ClinicalNotes",TranscribedText=v.SpeechText});db.Add(visit);await db.SaveChangesAsync();await audit.LogAsync("MedicalVisitCreated","Visit",visit.VisitId.ToString());return visit;} public Task<List<Visit>> HistoryAsync(int id)=>db.Visits.AsNoTracking().Where(x=>x.PatientId==id).Include(x=>x.Doctor).Include(x=>x.TreatmentPlan).Include(x=>x.Medications).OrderByDescending(x=>x.VisitDateUtc).ToListAsync(); }
public static class LibyanPhone { public static string Normalize(string? value){if(string.IsNullOrWhiteSpace(value))throw new ArgumentException("Phone number is required.");var phone=new string(value.Where(char.IsDigit).ToArray());if(phone.StartsWith("00218"))phone=phone[2..];else if(phone.StartsWith('0'))phone="218"+phone[1..];else if(!phone.StartsWith("218"))phone="218"+phone;if(phone.Length!=12||!phone.StartsWith("2189"))throw new ArgumentException("Enter a valid Libyan mobile number, for example 0912345678.");return phone;} }
public record SmsSendResult(bool Success,string Response,string? Error=null); public class SmsOptions { public bool Enabled{get;set;} public string Provider{get;set;}="Development";public string BaseUrl{get;set;}="https://dev.resala.ly";public string? ApiKey{get;set;}public string SenderId{get;set;}="Afhamha";public int PinLength{get;set;}=4;public string ReminderTemplateId{get;set;}="897c767f-84b7-4d06-aa04-3f40961d7249"; }
public interface ISmsService { Task<SmsSendResult> SendAsync(string phone,string message,CancellationToken ct=default); Task<SmsSendResult> SendAppointmentReminderAsync(Appointment appointment,CancellationToken ct=default); }
public class DevelopmentSmsService(ILogger<DevelopmentSmsService> log,IOptions<SmsOptions> options):ISmsService { public Task<SmsSendResult> SendAsync(string phone,string message,CancellationToken ct=default){var masked=phone.Length>4?new string('*',phone.Length-4)+phone[^4..]:"****";log.LogInformation("Development SMS simulated to {Phone}",masked);return Task.FromResult(new SmsSendResult(true,$"Simulated by {options.Value.Provider}"));} public Task<SmsSendResult> SendAppointmentReminderAsync(Appointment a,CancellationToken ct=default)=>SendAsync(a.Patient.Phone,$"Reminder: appointment {a.ScheduledAtUtc.ToLocalTime():g}",ct); }
public class ResalaSmsService(HttpClient client,IOptions<SmsOptions> configured,ILogger<ResalaSmsService> log):ISmsService
{
 readonly SmsOptions options=configured.Value;
 public Task<SmsSendResult> SendAsync(string phone,string message,CancellationToken ct=default)=>Task.FromResult(new SmsSendResult(false,"Resala template required","Free-form SMS is not supported by this integration."));
 public async Task<SmsSendResult> SendAppointmentReminderAsync(Appointment a,CancellationToken ct=default)
 {
  if(!options.Enabled)return new(false,"Resala disabled","SMS is not enabled.");
  if(string.IsNullOrWhiteSpace(options.ApiKey))return new(false,"Resala not configured","Sms:ApiKey is missing.");
  if(string.IsNullOrWhiteSpace(options.ReminderTemplateId))return new(false,"Resala not configured","Sms:ReminderTemplateId is missing.");
  string phone;
  try{phone=LibyanPhone.Normalize(a.Patient.Phone);}catch(ArgumentException e){return new(false,"Invalid phone",e.Message);}
  var local=a.ScheduledAtUtc.ToLocalTime();
  var culture=CultureInfo.GetCultureInfo("ar-LY");
  var record=new Dictionary<string,string>{{"phone",phone},{"$1",a.Patient.FullName},{"$2",local.ToString("dddd",culture)},{"$3",local.ToString("d MMMM yyyy",culture)},{"$4",local.ToString("h:mm tt",culture)}};
  var records=JsonSerializer.Serialize(new[]{record});
  var url=$"{options.BaseUrl.TrimEnd('/')}/api/v1/messages/send-template?sms_template_id={Uri.EscapeDataString(options.ReminderTemplateId)}";
  using var content=new MultipartFormDataContent();
  content.Add(new StringContent(records),"records");
  using var request=new HttpRequestMessage(HttpMethod.Post,url){Content=content};
  request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",options.ApiKey);
  try
  {
   using var response=await client.SendAsync(request,ct);
   var body=await response.Content.ReadAsStringAsync(ct);
   if(response.IsSuccessStatusCode)
   {
    try{using var json=JsonDocument.Parse(body);var root=json.RootElement;var succeeded=root.TryGetProperty("succeeded",out var sent)?sent.GetInt32():0;var failed=root.TryGetProperty("failed",out var rejected)?rejected.GetInt32():0;return succeeded>0&&failed==0?new(true,$"Accepted by Resala ({succeeded} sent)"):new(false,"Resala did not send the reminder",body.Length>1000?body[..1000]:body);}catch(JsonException){return new(true,"Accepted by Resala");}
   }
   log.LogWarning("Resala rejected SMS to {PhoneSuffix} with status {Status}",phone[^4..],(int)response.StatusCode);
   return new(false,$"Resala HTTP {(int)response.StatusCode}",body.Length>1000?body[..1000]:body);
  }
  catch(Exception e)when(e is HttpRequestException or TaskCanceledException){log.LogError(e,"Resala request failed");return new(false,"Resala request failed",e.Message);}
 }
}
public interface IAppointmentService { Task<Appointment> ScheduleAsync(AppointmentVm vm,string userId); Task<int> ProcessRemindersAsync(); }
public class AppointmentService(ApplicationDbContext db,ISmsService sms,IAuditService audit):IAppointmentService { public async Task<Appointment> ScheduleAsync(AppointmentVm v,string user){var utc=v.ScheduledLocal.ToUniversalTime();if(utc<=DateTime.UtcNow)throw new ArgumentException("Appointment must be in the future.");var p=await db.Patients.FindAsync(v.PatientId)??throw new KeyNotFoundException();var a=new Appointment{PatientId=p.PatientId,ScheduledAtUtc=utc,SmsReminderEnabled=v.SmsReminderEnabled,Notes=v.Notes,CreatedByUserId=user,Status=AppointmentStatus.Scheduled};db.Add(a);await db.SaveChangesAsync();await audit.LogAsync("AppointmentCreated","Appointment",a.AppointmentId.ToString());return a;} public async Task<int> ProcessRemindersAsync(){var from=DateTime.UtcNow.AddHours(23);var to=DateTime.UtcNow.AddHours(25);var items=await db.Appointments.Include(x=>x.Patient).Include(x=>x.SmsNotifications).Where(x=>x.Status==AppointmentStatus.Scheduled&&x.SmsReminderEnabled&&x.ScheduledAtUtc>=from&&x.ScheduledAtUtc<=to&&!x.SmsNotifications.Any(n=>n.Status==SmsStatus.Sent||n.Status==SmsStatus.Pending)).ToListAsync();foreach(var a in items){var n=new SmsNotification{AppointmentId=a.AppointmentId,PhoneNumber=a.Patient.Phone,Message=$"Appointment reminder for {a.ScheduledAtUtc.ToLocalTime():g}",Status=SmsStatus.Pending};db.Add(n);await db.SaveChangesAsync();try{var r=await sms.SendAppointmentReminderAsync(a);n.Status=r.Success?SmsStatus.Sent:SmsStatus.Failed;n.SentAtUtc=r.Success?DateTime.UtcNow:null;n.ProviderResponse=r.Response;n.ErrorMessage=r.Error;}catch(Exception ex){n.Status=SmsStatus.Failed;n.ErrorMessage=ex.Message;}await db.SaveChangesAsync();await audit.LogAsync("SmsReminderProcessed","Appointment",a.AppointmentId.ToString(),n.Status==SmsStatus.Sent);}return items.Count;} }
public interface IPatientReportService { Task<byte[]> GeneratePatientSummaryPdfAsync(int patientId,string generatedBy); }
public class PatientReportService(ApplicationDbContext db,IAuditService audit):IPatientReportService { public async Task<byte[]> GeneratePatientSummaryPdfAsync(int id,string user){var p=await db.Patients.AsNoTracking().Include(x=>x.Visits).ThenInclude(x=>x.Doctor).Include(x=>x.Visits).ThenInclude(x=>x.TreatmentPlan).Include(x=>x.Visits).ThenInclude(x=>x.Medications).SingleOrDefaultAsync(x=>x.PatientId==id)??throw new KeyNotFoundException();var bytes=Document.Create(doc=>doc.Page(page=>{page.Margin(30);page.Header().Text("Electronic Medical Transcription System - Patient Summary").Bold().FontSize(16);page.Content().Column(c=>{c.Spacing(8);c.Item().Text($"{p.FullName} | {p.PatientCode} | DOB {p.DateOfBirth:d} | {p.Gender} | Blood {p.BloodType??"N/A"}");c.Item().Text($"Phone: {p.Phone} | Address: {p.Address}");foreach(var v in p.Visits.OrderByDescending(x=>x.VisitDateUtc)){c.Item().LineHorizontal(1);c.Item().Text($"Visit {v.VisitDateUtc.ToLocalTime():g} - Dr. {v.Doctor.FullName}").Bold();c.Item().Text($"Symptoms: {v.Symptoms}");c.Item().Text($"Diagnosis: {v.Diagnosis}");c.Item().Text($"Clinical notes: {v.ClinicalNotes}");if(v.TreatmentPlan!=null)c.Item().Text($"Treatment: {v.TreatmentPlan.Instructions} Follow-up: {v.TreatmentPlan.FollowUpNotes}");foreach(var m in v.Medications)c.Item().Text($"Medication: {m.Name}, {m.Dosage}, {m.Frequency}, {m.Duration} {m.Instructions}");}});page.Footer().AlignCenter().Text($"Generated {DateTime.Now:g} by {user}");})).GeneratePdf();db.PdfReports.Add(new(){PatientId=id,GeneratedByUserId=user,FileName=$"{p.PatientCode}-summary.pdf"});await db.SaveChangesAsync();await audit.LogAsync("PatientPdfGenerated","Patient",id.ToString());return bytes;} }
