# Projektstatus

## Stand 2026-12-16

Die umfassende Architektur-, UML- und PostgreSQL-Dokumentation befindet sich im [Dokumentationsindex](docs/README.md). Sie wurde gegen die aktuellen Projekte, Migrationen und die verfügbare lokale PostgreSQL-Schema-Inspektion geprüft.

### Audit-Klassifikation

| Bereich | Status | Nachweis |
|---|---|---|
| Clean Architecture / PostgreSQL / Npgsql | Implemented and verified | API build, migration and live PostgreSQL smoke test |
| EF Core migration | Complete and verified | `InitialCreate` applied; `__EFMigrationsHistory` and exclusion constraint exist |
| Login, dashboard, patients | Complete and verified | Authenticated API smoke tests and Playwright login flow |
| Create/reschedule/cancel appointments | Implemented and verified | Live API calls returned 200/204 |
| Concurrent conflict detection | Complete and verified | Parallel requests returned exactly one 200 and one 409 |
| Mock AI tool workflow | Complete and verified | Multi-step mocked provider loop and live `/api/ai/chat` workflow |
| AI Function Calling tools | Complete and verified | Seven strict schemas, Application-layer handlers, validation and structured results |
| OpenAI-compatible provider | Implemented and verified with mocked HTTP | Timeout, cancellation, HTTP errors and malformed responses tested; no real credential available |
| AI confirmation and safety | Complete and verified | Create/reschedule/cancel require explicit confirmation; duplicate write calls are suppressed |
| AI workflow inspector | Complete and verified | German UI shows request, selected tool, sanitized arguments/results, duration, errors and final response |
| Persistent AI conversations | Complete and verified | PostgreSQL conversation ownership, ordered messages, continuation, archive and explicit delete policy |
| Persistent workflow history | Complete and verified | Execution status, errors, duration and validated tool records persisted per conversation |
| SignalR backend and Vue client | Complete and verified | Playwright created an appointment and a second dashboard updated without reload |
| Integration Hub | Complete and verified | Owner-scoped Mock/Webhook integrations, encrypted configuration, connection tests, lifecycle and execution history |
| Security hardening | Implemented and verified | Auth/webhook rate limits, 1 MiB webhook cap, baseline security headers and concurrent webhook duplicate handling |
| Appointment creation UI | Complete and verified | German form with patient, doctor, date, slot, duration, reason, success and 409 states |
| Playwright E2E | Complete and verified | 3 browser journeys passed, including AI workflow, booking, dashboard update and conflict handling |
| .NET 10 / C# | Complete and verified | All backend projects target `net10.0`; SDK 10.0.405 build and tests pass |

### Erledigt

- Foundation: .NET-Solution mit Domain/Application/Infrastructure/API und Vue/Vite-Frontend.
- PostgreSQL/Npgsql-Datenmodell, EF-Konfiguration, synthetischer Seed.
- JWT-Demo-Login, geschützte API-Routen, Patienten- und Terminabfragen.
- Terminvalidierung (Patient, Zukunft, Geschäftszeiten, Konfliktprüfung).
- Dashboard, Patientenliste, Terminliste, deutsche responsive UI.
- Mock-KI-Rezeption mit nachvollziehbaren Workflow-Schritten und mehrstufigem Function-Calling.
- OpenAI-kompatibler Backend-Provider mit konfigurierbarem Endpoint/Modell, Cancellation, Timeout und sicherer Fehlerbehandlung.
- Tools `SearchAvailableAppointments`, `FindPatient`, `CreatePatient`, `CreateAppointment`, `RescheduleAppointment`, `CancelAppointment` und `GetPracticeInformation`.
- Explizite Bestätigung für schreibende Aktionen, Backend-Autorisierung und Schutz vor doppelten Seiteneffekten.
- Persistente Conversations und Workflow-Historie mit Ownership-Prüfung, geordneten Nachrichten, Retry-Deduplizierung, Archivierung und expliziter Löschung.
- Funktionsfähiger Integration Hub mit Mock-Provider, signierten Webhooks, verschlüsselten Secrets, Statuswechseln und Execution-Historie.
- Swagger, SignalR-Hub plus Vue SignalR client, simulated Integration Hub, activity model and technical documentation.
- Deutsche Appointment-Buchungsoberfläche mit Patient, Arzt, Datum, Praxis-Slot, Dauer, Anlass, Erfolgsmeldung und Konfliktanzeige.
- Engineering review artifacts: canonical documentation index, rendered PlantUML/Mermaid/DBML diagrams, threat model and dependency audits.

### Noch offen

- Ein echter externer OpenAI-kompatibler Provider-Test konnte mangels gültiger Zugangsdaten nicht ausgeführt werden.
- Externe Kalender-, E-Mail- oder medizinische Systeme sind weiterhin nicht angeschlossen; diese Version demonstriert ausschließlich Mock und generische Webhook-Integrationen.

### Verifikation

- NuGet-Abhängigkeiten erfolgreich wiederhergestellt.
- API-Build erfolgreich (`dotnet build backend/src/PraxisFlow.Api/PraxisFlow.Api.csproj`).
- xUnit 16/16: AI-Workflow-, Conversation- und Integrationstests einschließlich Ownership, Verschlüsselung, Provider-Test, Statuswechsel und Webhook-Deduplizierung.
- PostgreSQL 16.15 was started natively and verified with `pg_isready`, `psql`, EF migration, seed and API calls.
- API build passed; xUnit 16/16 passed; Vite build passed; Vitest 3/3 passed; Playwright 4/4 passed.
- Appointment E2E covered login, patient/doctor/date/time selection, successful booking, second-dashboard SignalR refresh and HTTP 409 conflict handling.
- SDK 10.0.405 restore, solution build and backend tests passed. EF Core CLI 10.0.1 discovered all three migrations: `20261216053613_InitialCreate`, `20261216084718_AddPersistentAIConversations` and `20261216091841_AddIntegrationHub`; the live database reports all three applied and startup reports it is up to date.
- Vulnerability audit reported no vulnerable packages for the API project.
- Playwright persistence journey covered create, mock tool execution, page reload, conversation reopen and historical workflow display.
- Playwright Integration Hub covered login, mock creation, connection test, disable/enable, execution history and rejected unknown integration access.
- EF Core CLI 10.0.1 discovered and applied `20261216091841_AddIntegrationHub`; startup confirmed the database is up to date.
- Frontend `npm install --ignore-scripts` reported 0 vulnerabilities; NuGet audit reported no vulnerable packages across all solution projects.
- Documentation local-link validation passed for 43 Markdown files; all 9 PlantUML, 2 Mermaid and 1 DBML sources have rendered SVG artifacts under `docs/assets/diagrams/`.
