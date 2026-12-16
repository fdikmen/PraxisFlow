# PraxisFlow

PraxisFlow ist eine synthetische Demo einer KI-gestützten digitalen Rezeption für deutsche Arztpraxen. Die Anwendung zeigt Patientenverwaltung, Terminplanung, kontrolliertes LLM-Tool-Calling, Workflow-Transparenz und Echtzeit-Updates.

> **Hinweis:** Dieses Projekt verwendet ausschließlich Demo-Daten. Es ist kein Medizinprodukt und keine Aussage über GDPR-/DSGVO- oder medizinische Zertifizierung.

## Schnellstart auf macOS

```bash
brew install postgresql@16
brew services start postgresql@16
createdb praxisflow
dotnet run --project backend/src/PraxisFlow.Api
cd frontend && npm install && npm run dev
```

Die API läuft unter `http://localhost:5080`, Swagger unter `/swagger`. Demo-Login: `admin@praxisflow.local` / `PraxisFlow-Demo-2026!`.

```bash
dotnet test backend/PraxisFlow.sln
cd frontend && npm test
```

## Stack und Grenzen

ASP.NET Core/C#, PostgreSQL mit EF Core/Npgsql, Vue 3, Vite, TypeScript, Pinia, SignalR und Swagger. Die lokale Maschine stellt .NET 8 SDK bereit; daher targetet der erste runnable Slice `net8.0`. Der Code bleibt auf ein späteres Upgrade auf .NET 10 vorbereitet. PostgreSQL ist die einzige Datenbank. `AI__Provider=Mock` ist Standard; ein OpenAI-kompatibler Provider kann ausschließlich im Backend konfiguriert werden.

Mehr Details: [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md), [`docs/AI-WORKFLOW.md`](docs/AI-WORKFLOW.md), [`docs/INTERVIEW-GUIDE.md`](docs/INTERVIEW-GUIDE.md) und [`PROJECT_STATUS.md`](PROJECT_STATUS.md).
