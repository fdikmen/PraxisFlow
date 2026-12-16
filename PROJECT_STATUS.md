# Projektstatus

## Stand 2026-12-16

### Erledigt

- Foundation: .NET-Solution mit Domain/Application/Infrastructure/API und Vue/Vite-Frontend.
- PostgreSQL/Npgsql-Datenmodell, EF-Konfiguration, synthetischer Seed.
- JWT-Demo-Login, geschützte API-Routen, Patienten- und Terminabfragen.
- Terminvalidierung (Patient, Zukunft, Geschäftszeiten, Konfliktprüfung).
- Dashboard, Patientenliste, Terminliste, deutsche responsive UI.
- Mock-KI-Rezeption mit nachvollziehbaren Workflow-Schritten.
- Swagger, SignalR-Hub, Aktivitätsmodell und technische Dokumentation.

### Noch offen

- Persistente EF-Migration statt `EnsureCreated`, echte SignalR-Client-Verbindung.
- Vollständige CRUD-Flows für Reschedule/Cancel und Confirm-Token.
- OpenAI-kompatibler Provider, Playwright-End-to-End-Suite und tiefere Integrationstests.

### Verifikation

- NuGet-Abhängigkeiten erfolgreich wiederhergestellt.
- API-Build erfolgreich (`dotnet build backend/src/PraxisFlow.Api/PraxisFlow.Api.csproj`).
- xUnit erfolgreich: 2 Tests bestanden; Vitest erfolgreich: 1 Test bestanden; Vite-Produktionsbuild erfolgreich.
- PostgreSQL-Smoke-Test ist noch offen, weil lokal aktuell kein `praxisflow`-PostgreSQL-Service läuft (`pg_isready`: no response).
- Push wurde noch nicht versucht.
