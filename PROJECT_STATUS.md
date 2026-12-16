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
| .NET 10 / C# 14 | Not implemented | Machine only has .NET SDK 8.0.428 |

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
- Upgrade to .NET 10 when the SDK is installed on the development machine.

### Verifikation

- NuGet-Abhängigkeiten erfolgreich wiederhergestellt.
- API-Build erfolgreich (`dotnet build backend/src/PraxisFlow.Api/PraxisFlow.Api.csproj`).
- xUnit erfolgreich: 2 Tests bestanden; Vitest erfolgreich: 1 Test bestanden; Vite-Produktionsbuild erfolgreich.
- PostgreSQL 16.15 was started natively and verified with `pg_isready`, `psql`, EF migration, seed and API calls.
- API build passed; xUnit 2/2 passed; Vite build passed; Vitest 1/1 passed; Playwright 1/1 passed.
- Existing remote is configured; the new changes are not pushed yet.
