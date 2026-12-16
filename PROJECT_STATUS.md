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
| SignalR backend and Vue client | Implemented but not fully verified | Hub broadcasts appointment changes; client reconnects and reloads |
| Integration Hub | Partially implemented | Simulated integrations endpoint exists; UI is placeholder |
| Playwright E2E | Implemented and verified | 1 browser journey passed |
| .NET 10 / C# | Complete and verified | All backend projects target `net10.0`; SDK 10.0.405 build and tests pass |

### Erledigt

- Foundation: .NET-Solution mit Domain/Application/Infrastructure/API und Vue/Vite-Frontend.
- PostgreSQL/Npgsql-Datenmodell, EF-Konfiguration, synthetischer Seed.
- JWT-Demo-Login, geschützte API-Routen, Patienten- und Terminabfragen.
- Terminvalidierung (Patient, Zukunft, Geschäftszeiten, Konfliktprüfung).
- Dashboard, Patientenliste, Terminliste, deutsche responsive UI.
- Mock-KI-Rezeption mit nachvollziehbaren Workflow-Schritten.
- Swagger, SignalR-Hub plus Vue SignalR client, simulated Integration Hub, activity model and technical documentation.

### Noch offen

- Appointment create form in the Vue template and complete integration-hub UI.
- Persisted conversation/workflow records and full AI create/cancel/reschedule tool schemas.
- External OpenAI-compatible provider verification with a real test endpoint.
- The repository still has the broader product limitations listed above; the .NET 10 upgrade itself is complete.

### Verifikation

- NuGet-Abhängigkeiten erfolgreich wiederhergestellt.
- API-Build erfolgreich (`dotnet build backend/src/PraxisFlow.Api/PraxisFlow.Api.csproj`).
- xUnit erfolgreich: 2 Tests bestanden; Vitest erfolgreich: 1 Test bestanden; Vite-Produktionsbuild erfolgreich.
- PostgreSQL 16.15 was started natively and verified with `pg_isready`, `psql`, EF migration, seed and API calls.
- API build passed; xUnit 2/2 passed; Vite build passed; Vitest 1/1 passed; Playwright 1/1 passed.
- SDK 10.0.405 restore, solution build and backend tests passed. EF Core CLI 10.0.1 discovered `20261216053613_InitialCreate`; `database update` reported the database is up to date.
- Vulnerability audit reported no vulnerable packages for the API project.
- Existing remote is configured; the new changes are not pushed yet.
