# Requirements traceability

| Requirement | Status | Implementation / limitation |
|---|---|---|
| FR-01 Login; FR-03 secure password; FR-04 login log | Implemented | Identity, AccountController, AuditLog |
| FR-02 RBAC | Implemented | controller/action policies and role navigation |
| FR-05 registration; FR-06 ID; FR-07 search | Implemented | PatientService, indexed/paged query |
| FR-08 manual transcription; FR-11 review | Implemented | Visit aggregate/workbench; explicit Save |
| FR-09 capture; FR-10 voice-to-text | Partially implemented | Web Speech API; browser/external recognition dependency |
| FR-12 reminders; FR-13 bulk process | Implemented | configurable abstraction and demo provider; real gateway external |
| FR-14 append-only audit | Implemented | centralized service; view-only endpoint |
| FR-15 PDF | Implemented | authorized QuestPDF service |
| PR-01 search performance | Implemented | indexes, no-tracking, 25-row pages; deployment load testing remains |
| PR-02 transcription responsiveness | External dependency / limitation | controlled by browser recognition service/network |
| NFR-01 no permanent medical deletion | Implemented | no clinical deletes; patient soft archive |
| NFR-02 90% speech target | External dependency / limitation | cannot be guaranteed by Web Speech API |
| NFR-03 authorized access | Implemented | Identity role policies |
| NFR-04 20-minute inactivity | Implemented | sliding Identity cookie expiration |
| NFR-05 balanced UI | Implemented | responsive Bootstrap clinical workspace |
