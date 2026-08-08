# Electronic Medical Transcription System (EMT)

Graduation project for the Software Engineering Program at Libyan International University, designed for a standalone Libyan clinic/hospital deployment such as Specialized Benghazi Hospital. EMT replaces fragmented paper workflows with an authenticated, audited ASP.NET Core MVC record and transcription system.

## Features and roles

- **Doctor:** patient search/history, immutable visit creation, symptoms/observations/diagnosis, treatment plans, multiple medications, editable browser speech-to-text, follow-up appointments, authorized PDF summaries.
- **Medical Admin:** patient registration, demographic updates and soft archive, search, appointments, reminder enablement and bulk 24-hour processing. No clinical editing.
- **System Admin:** staff creation/activation, role changes with final-admin protection, security/audit viewing. No clinical record access by default.
- ASP.NET Core Identity password hashing/reset tokens, five-attempt lockout, 20-minute sliding authentication expiry, antiforgery-protected mutations, friendly status pages, SQL constraints/indexes, append-only audit UI, and development seed data.

## Architecture and technology

.NET 8 LTS, ASP.NET Core MVC/Razor, Bootstrap, ASP.NET Core Identity, EF Core 8 and Microsoft SQL Server. Domain operations live behind injected patient, visit, appointment, audit, SMS, and PDF services. QuestPDF Community is used under its community license for this academic/non-commercial project. See [architecture](docs/ARCHITECTURE.md) and [database design](docs/DATABASE.md).

## Prerequisites and setup

- .NET 8 SDK
- SQL Server or SQL Server LocalDB (the default connection uses `(localdb)\MSSQLLocalDB`)

```powershell
dotnet restore --configfile NuGet.config
dotnet tool restore
dotnet user-secrets --project EMT.Web set "Demo:Password" "Choose-A-Strong1-Demo-Password"
dotnet tool run dotnet-ef database update --project EMT.Web
dotnet run --project EMT.Web
```

For a full SQL Server, override `ConnectionStrings__DefaultConnection` in the environment. Copy values conceptually from `EMT.Web/appsettings.Example.json`; never commit credentials. In Development, startup applies migrations. Demo accounts are seeded only when `Demo:Password` is configured: `admin@emt.demo`, `medicaladmin@emt.demo`, `doctor1@emt.demo`, and `doctor2@emt.demo`, all using that configured password. Change/remove the demo credential before deployment.

## SMS, password reset, and speech configuration

`DevelopmentSmsService` simulates delivery, masks destinations in ordinary logs, and records notification results in SQL. It is not a production gateway. `ISmsService` is the replacement seam for a real configured HTTP/Libyan provider; `Sms__ApiKey` must come from secrets/environment variables. The bulk action selects scheduled, enabled appointments 23–25 hours away and does not resend a Pending/Sent reminder.

Identity generates cryptographically protected password-reset tokens. Development displays a reset link after a valid request; production must connect an email/SMS token-delivery provider and never display the token.

Dictation uses the browser Web Speech API and works best in browsers implementing `SpeechRecognition`/`webkitSpeechRecognition` with microphone permission (commonly Chromium-based browsers). Support, language, latency, and accuracy vary by browser, connection, language, accent, microphone, and environment. It cannot guarantee 90% medical terminology accuracy. A dedicated validated medical speech engine is required for clinical-grade guarantees. Doctors must review/edit text and explicitly Save.

## Security and limitations

Clinical history and audits have no Edit/Delete route; patients are archived rather than deleted. Reports require the Doctor role and are generated on demand, not exposed publicly. Application logs avoid clinical payloads. Review production cookie, TLS, backup, retention, QuestPDF eligibility, SMS-provider, and data-protection-key configuration before deployment.

This capstone does not implement a patient portal, national interoperability/FHIR/HL7, guaranteed medical speech accuracy, or a real Libyan SMS contract. Those are external deployment dependencies/out of scope.

## Project structure

- `EMT.Web/Models`, `Data`: entities, Identity context, migrations and controlled demo seed
- `EMT.Web/Services`: domain, auditing, reminders/SMS, and PDF logic
- `EMT.Web/Controllers`, `Views`, `wwwroot`: authorized MVC workflows and browser speech client
- `EMT.Tests`: critical business-logic tests
- `docs`: design, roles, demo flow and traceability
