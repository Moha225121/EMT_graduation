# Architecture

EMT is a single deployable server-rendered ASP.NET Core MVC application. Controllers enforce role policies and bind dedicated view models; services own domain rules and asynchronous persistence; EF Core maps Identity and medical entities to SQL Server. Razor/Bootstrap renders the workstation UI. Browser JavaScript only supplies progressive speech recognition and dynamic medication rows—authorization and validation remain server-side.

`IPatientService` owns public-code generation, registration/search/update/archive. `IVisitService` atomically creates the visit aggregate. `IAppointmentService` owns validation, the 23–25 hour reminder window and duplicate prevention. `ISmsService` isolates the configured gateway, with a demonstration implementation today. `IPatientReportService` produces authenticated in-memory PDFs and metadata. `IAuditService` centrally snapshots actor, IP, action and target.

The deployment path is browser → HTTPS ASP.NET Core MVC → EF Core → SQL Server. SpeechRecognition stays in the browser; a future medical speech adapter can replace it. A future HTTP SMS adapter implements `ISmsService` without controller changes.
