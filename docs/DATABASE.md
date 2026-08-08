# Database design

Identity's `ApplicationUser` adds full name, specialty, active status and UTC creation time. A Patient has unique indexed `PatientCode`, indexed name/phone, concurrency token, soft archive and many Visits/Appointments. Visit belongs to one Patient and Doctor, has one TreatmentPlan, many Medications, and optional SpeechTranscriptions. Appointment has many SmsNotifications. Patient has PdfReport metadata. AuditLog is independent append-only application data with no modification routes.

Foreign keys restrict doctor/treatment deletion where history integrity matters. Required/string-length constraints are represented in EF migrations. Appointment schedule/status and reminder lookup columns are indexed. UTC timestamps are stored and converted for clinic display.
