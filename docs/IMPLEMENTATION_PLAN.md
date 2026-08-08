# EMT Implementation Plan

## Repository assessment

The repository was empty at implementation start. The workstation provides .NET 8 LTS and .NET 9; EMT will target .NET 8 LTS for long-term support. No existing MVC, authentication, database, styling, JavaScript, migrations, or application code needs preservation.

## Delivery plan

1. Create an ASP.NET Core MVC solution with Razor views, ASP.NET Core Identity, EF Core SQL Server, Bootstrap, nullable reference types, and role-aware navigation.
2. Model users, patients, visits, treatment plans, medications, speech transcripts, appointments, SMS notifications, PDF-report metadata, and append-only audit records; add constraints, indexes, relationships, seed roles, and an initial migration.
3. Implement centralized audit, patient, visit, appointment/reminder, SMS, and PDF services using dependency injection and asynchronous I/O.
4. Implement secure authentication/password reset demo delivery, staff/role administration, patient workflows, clinical history and transcription, appointments/reminders, authorized reports, role dashboards, and friendly error pages.
5. Add browser Web Speech API dictation with explicit review-before-save behavior and graceful fallback.
6. Add development seed data/configuration, automated business-logic tests, architecture/security/operations documentation, requirements traceability, and a graduation-demo guide.
7. Restore, build, migrate where the local database permits, test, start the application, smoke-test core routes, and correct defects found.

## Security boundaries

- Doctors own clinical creation workflows; Medical Admins manage demographics and appointments; System Admins manage staff/security but receive no implicit clinical-write permission.
- Identity handles password hashing and reset tokens. Clinical records and audit records have no normal hard-delete workflow.
- Mutating forms use antiforgery validation and dedicated view models. Sensitive endpoints enforce controller/action authorization; navigation visibility is only a secondary affordance.
- UTC is stored internally. Patient-content logging is minimized, secrets are configuration-only, and authenticated report generation is audited.

