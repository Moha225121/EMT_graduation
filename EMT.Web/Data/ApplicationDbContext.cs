using EMT.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EMT.Web.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Patient> Patients=>Set<Patient>(); public DbSet<Visit> Visits=>Set<Visit>(); public DbSet<TreatmentPlan> TreatmentPlans=>Set<TreatmentPlan>(); public DbSet<Medication> Medications=>Set<Medication>(); public DbSet<SpeechTranscription> SpeechTranscriptions=>Set<SpeechTranscription>(); public DbSet<Appointment> Appointments=>Set<Appointment>(); public DbSet<SmsNotification> SmsNotifications=>Set<SmsNotification>(); public DbSet<PdfReport> PdfReports=>Set<PdfReport>(); public DbSet<AuditLog> AuditLogs=>Set<AuditLog>();
    protected override void OnModelCreating(ModelBuilder b) { base.OnModelCreating(b); b.Entity<Patient>().HasIndex(x=>x.PatientCode).IsUnique(); b.Entity<Patient>().HasIndex(x=>x.FullName); b.Entity<Patient>().HasIndex(x=>x.Phone); b.Entity<Visit>().HasOne(x=>x.Doctor).WithMany().HasForeignKey(x=>x.DoctorUserId).OnDelete(DeleteBehavior.Restrict); b.Entity<Visit>().HasOne(x=>x.TreatmentPlan).WithOne(x=>x.Visit).HasForeignKey<TreatmentPlan>(x=>x.VisitId).OnDelete(DeleteBehavior.Restrict); b.Entity<Appointment>().HasIndex(x=>new{x.ScheduledAtUtc,x.Status}); b.Entity<SmsNotification>().HasIndex(x=>new{x.AppointmentId,x.Status}); }
}
