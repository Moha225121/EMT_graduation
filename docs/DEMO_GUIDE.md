# Graduation demo guide

1. Configure `Demo:Password`, migrate, and run. Sign in as `admin@emt.demo`; show staff, role management/final-admin protection, and audit events.
2. Sign in as `medicaladmin@emt.demo`; register a clearly fake patient, search it, update demographics, schedule a next-day appointment with SMS enabled, then process reminders.
3. Sign in as `doctor1@emt.demo`; search/open the patient and review the timeline. Start a visit, focus Clinical Observations, grant microphone permission, dictate, stop, review/edit, add diagnosis/treatment and two medications, then Save.
4. Reopen the timeline, generate its authorized PDF, then return as System Admin and show appended access, visit, reminder and report audit events.

If speech is unsupported, demonstrate the graceful typed-input fallback. For reminder eligibility, schedule between 23 and 25 hours ahead.
