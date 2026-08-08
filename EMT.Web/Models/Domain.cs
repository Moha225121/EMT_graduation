using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace EMT.Web.Models;

public static class Roles { public const string Doctor="Doctor", MedicalAdmin="MedicalAdmin", SystemAdmin="SystemAdmin"; public static readonly string[] All=[Doctor,MedicalAdmin,SystemAdmin]; }
public enum AppointmentStatus { Scheduled, Completed, Cancelled, NoShow }
public enum SmsStatus { Pending, Sent, Failed }

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(120)] public string FullName { get; set; } = "";
    [StringLength(100)] public string? Specialty { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
public class Patient
{
    public int PatientId { get; set; }
    [Required, StringLength(20)] public string PatientCode { get; set; }="";
    [Required, StringLength(160)] public string FullName { get; set; }="";
    [DataType(DataType.Date)] public DateTime DateOfBirth { get; set; }
    [Required, StringLength(20)] public string Gender { get; set; }="";
    [Required, Phone, StringLength(30)] public string Phone { get; set; }="";
    [Required, StringLength(300)] public string Address { get; set; }="";
    [StringLength(5)] public string? BloodType { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAtUtc { get; set; }=DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; }=DateTime.UtcNow;
    [Timestamp] public byte[] RowVersion { get; set; }=[];
    public ICollection<Visit> Visits { get; set; }=[]; public ICollection<Appointment> Appointments { get; set; }=[];
}
public class Visit
{
    public int VisitId { get; set; } public int PatientId { get; set; } public Patient Patient { get; set; }=null!;
    [Required] public string DoctorUserId { get; set; }=""; public ApplicationUser Doctor { get; set; }=null!;
    public DateTime VisitDateUtc { get; set; }=DateTime.UtcNow;
    [Required, StringLength(4000)] public string Symptoms { get; set; }="";
    [Required, StringLength(8000)] public string ClinicalNotes { get; set; }="";
    [Required, StringLength(4000)] public string Diagnosis { get; set; }="";
    public DateTime CreatedAtUtc { get; set; }=DateTime.UtcNow;
    public TreatmentPlan? TreatmentPlan { get; set; } public ICollection<Medication> Medications { get; set; }=[]; public ICollection<SpeechTranscription> SpeechTranscriptions { get; set; }=[];
}
public class TreatmentPlan { public int TreatmentPlanId { get; set; } public int VisitId { get; set; } public Visit Visit { get; set; }=null!; [Required,StringLength(6000)] public string Instructions { get; set; }=""; [StringLength(3000)] public string? FollowUpNotes { get; set; } public DateTime CreatedAtUtc { get; set; }=DateTime.UtcNow; }
public class Medication { public int MedicationId { get; set; } public int VisitId { get; set; } public Visit Visit { get; set; }=null!; [Required,StringLength(150)] public string Name { get; set; }=""; [Required,StringLength(100)] public string Dosage { get; set; }=""; [Required,StringLength(100)] public string Frequency { get; set; }=""; [StringLength(100)] public string? Duration { get; set; } [StringLength(500)] public string? Instructions { get; set; } }
public class SpeechTranscription { public int SpeechTranscriptionId { get; set; } public int VisitId { get; set; } public Visit Visit { get; set; }=null!; public string DoctorUserId { get; set; }=""; [Required,StringLength(40)] public string TargetField { get; set; }=""; [Required,StringLength(8000)] public string TranscribedText { get; set; }=""; public double? Confidence { get; set; } public DateTime CreatedAtUtc { get; set; }=DateTime.UtcNow; }
public class Appointment { public int AppointmentId { get; set; } public int PatientId { get; set; } public Patient Patient { get; set; }=null!; public DateTime ScheduledAtUtc { get; set; } public AppointmentStatus Status { get; set; } public bool SmsReminderEnabled { get; set; } public string CreatedByUserId { get; set; }=""; public DateTime CreatedAtUtc { get; set; }=DateTime.UtcNow; [StringLength(1000)] public string? Notes { get; set; } public ICollection<SmsNotification> SmsNotifications { get; set; }=[]; }
public class SmsNotification { public int SmsNotificationId { get; set; } public int AppointmentId { get; set; } public Appointment Appointment { get; set; }=null!; [Required,StringLength(30)] public string PhoneNumber { get; set; }=""; [Required,StringLength(500)] public string Message { get; set; }=""; public SmsStatus Status { get; set; } public DateTime CreatedAtUtc { get; set; }=DateTime.UtcNow; public DateTime? SentAtUtc { get; set; } [StringLength(1000)] public string? ProviderResponse { get; set; } [StringLength(1000)] public string? ErrorMessage { get; set; } }
public class PdfReport { public int PdfReportId { get; set; } public int PatientId { get; set; } public string GeneratedByUserId { get; set; }=""; public DateTime GeneratedAtUtc { get; set; }=DateTime.UtcNow; [Required,StringLength(255)] public string FileName { get; set; }=""; }
public class AuditLog { public long AuditLogId { get; set; } public string? UserId { get; set; } [StringLength(256)] public string? UserName { get; set; } [Required,StringLength(100)] public string Action { get; set; }=""; [StringLength(100)] public string? EntityType { get; set; } [StringLength(100)] public string? EntityId { get; set; } public DateTime TimestampUtc { get; set; }=DateTime.UtcNow; [StringLength(64)] public string? IpAddress { get; set; } [StringLength(2000)] public string? Details { get; set; } public bool Success { get; set; }=true; }
