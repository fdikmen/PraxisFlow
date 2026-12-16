# PraxisFlow

![PraxisFlow demo](artifacts/local-demo/praxisflow-demo.gif)

PraxisFlow ist eine deutschsprachige Demo für eine digitale Praxisrezeption. Sie zeigt Patientenverwaltung, Terminbuchung, eine kontrollierte KI-Rezeption, persistente Workflows, SignalR-Updates und einen lokalen Integration Hub.

> Nur synthetische Demo-Daten. Kein Medizinprodukt und keine Aussage über DSGVO- oder medizinische Zertifizierung.

## Schnellstart auf macOS

Voraussetzungen: .NET SDK 10, Node.js, npm und PostgreSQL.

```bash
brew services start postgresql@16
createdb praxisflow 2>/dev/null || true
export ConnectionStrings__Postgres='Host=localhost;Port=5432;Database=praxisflow;Username='"$USER"''
export INTEGRATION_ENCRYPTION_KEY="$(openssl rand -base64 32)"
```

Terminal 1 – Backend:

```bash
ASPNETCORE_URLS=http://127.0.0.1:5080 \
  dotnet run --project backend/src/PraxisFlow.Api --no-launch-profile
```

Terminal 2 – Frontend:

```bash
cd frontend
npm install
npm run dev -- --host 127.0.0.1
```

Danach öffnen:

- Anwendung: <http://127.0.0.1:5173>
- API/Swagger: <http://127.0.0.1:5080/swagger>
- Demo-Login: `admin@praxisflow.local` / `PraxisFlow-Demo-2026!`

## KI-Rezeption

Ohne API-Schlüssel verwendet die Anwendung den deterministischen Mock-Provider. Für einen OpenAI-kompatiblen Dienst wird der Schlüssel nur im Backend gesetzt:

```bash
export AI__Provider=OpenAICompatible
export AI__Endpoint=https://example.invalid/v1/chat/completions
export AI__Model=your-model
export AI__ApiKey=your-backend-only-secret
dotnet run --project backend/src/PraxisFlow.Api --no-launch-profile
```

Ein echter externer Provider-Test ist in dieser Demo-Umgebung nicht enthalten. Externe Kalender-, E-Mail- und medizinische Systeme sind nicht angebunden; verfügbar sind Mock- und generische Webhook-Integrationen.

## Tests

```bash
dotnet test backend/PraxisFlow.sln
cd frontend
npm test
npm run test:e2e
```

## Dokumentation

- [Dokumentationsindex](docs/README.md)
- [Projektstatus](PROJECT_STATUS.md)
- [Architektur](docs/ARCHITECTURE.md)
- [KI-Workflow](docs/AI-WORKFLOW.md)
- [Lokale Demo-Screenshots](artifacts/local-demo/screenshots)
