# Projektstatus

## Stand 2026-12-16

### Audit-Klassifikation

| Bereich | Status | Nachweis |
|---|---|---|
| Clean Architecture / PostgreSQL / Npgsql | Implemented and verified | API build, migration and live PostgreSQL smoke test |
| EF Core migration | Complete and verified | `InitialCreate` applied; `__EFMigrationsHistory` and exclusion constraint exist |
| Login, dashboard, patients | Complete and verified | Authenticated API smoke tests and Playwright login flow |
| Create/reschedule/cancel appointments | Implemented and verified | Live API calls returned 200/204 |
| Concurrent conflict detection | Complete and verified | Parallel requests returned exactly one 200 and one 409 |
| Mock AI tool workflow | Implemented and verified | Live `/api/ai/chat` returned tool workflow |
| OpenAI-compatible provider | Implemented but not verified | Adapter exists; no external API credential available |
| SignalR backend and Vue client | Complete and verified | Playwright created an appointment and a second dashboard updated without reload |
| Integration Hub | Partially implemented | Simulated integrations endpoint exists; UI is placeholder |
| Appointment creation UI | Complete and verified | German form with patient, doctor, date, slot, duration, reason, success and 409 states |
| Playwright E2E | Complete and verified | 2 browser journeys passed, including booking, dashboard update and conflict handling |
| .NET 10 / C# | Complete and verified | All backend projects target `net10.0`; SDK 10.0.405 build and tests pass |

### Erledigt

- Foundation: .NET-Solution mit Domain/Application/Infrastructure/API und Vue/Vite-Frontend.
- PostgreSQL/Npgsql-Datenmodell, EF-Konfiguration, synthetischer Seed.
- JWT-Demo-Login, geschützte API-Routen, Patienten- und Terminabfragen.
- Terminvalidierung (Patient, Zukunft, Geschäftszeiten, Konfliktprüfung).
- Dashboard, Patientenliste, Terminliste, deutsche responsive UI.
- Mock-KI-Rezeption mit nachvollziehbaren Workflow-Schritten.
- Swagger, SignalR-Hub plus Vue SignalR client, simulated Integration Hub, activity model and technical documentation.
- Deutsche Appointment-Buchungsoberfläche mit Patient, Arzt, Datum, Praxis-Slot, Dauer, Anlass, Erfolgsmeldung und Konfliktanzeige.

### Noch offen

- Persisted conversation/workflow records and full AI create/cancel/reschedule tool schemas.
- External OpenAI-compatible provider verification with a real test endpoint.
- The repository still has the broader product limitations listed above; the .NET 10 upgrade itself is complete.

### Verifikation

- NuGet-Abhängigkeiten erfolgreich wiederhergestellt.
- API-Build erfolgreich (`dotnet build backend/src/PraxisFlow.Api/PraxisFlow.Api.csproj`).
- xUnit erfolgreich: 2 Tests bestanden; Vitest erfolgreich: 3 Tests bestanden; Vite-Produktionsbuild erfolgreich.
- PostgreSQL 16.15 was started natively and verified with `pg_isready`, `psql`, EF migration, seed and API calls.
- API build passed; xUnit 2/2 passed; Vite build passed; Vitest 3/3 passed; Playwright 2/2 passed.
- Appointment E2E covered login, patient/doctor/date/time selection, successful booking, second-dashboard SignalR refresh and HTTP 409 conflict handling.
- SDK 10.0.405 restore, solution build and backend tests passed. EF Core CLI 10.0.1 discovered `20261216053613_InitialCreate`; `database update` reported the database is up to date.
- Vulnerability audit reported no vulnerable packages for the API project.
- Existing remote is configured; this workflow change is ready for the requested commit and push.
