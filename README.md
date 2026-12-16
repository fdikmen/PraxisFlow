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

Die API läuft unter `http://127.0.0.1:5080`, Swagger unter `/swagger`. Demo-Login: `admin@praxisflow.local` / `PraxisFlow-Demo-2026!`. Wenn das Development-Profil `localhost` dynamisch bindet, nutze explizit `ASPNETCORE_URLS=http://127.0.0.1:5080`.

```bash
dotnet test backend/PraxisFlow.sln
cd frontend && npm test
```

## Stack und Grenzen

ASP.NET Core/C#, PostgreSQL mit EF Core/Npgsql, Vue 3, Vite, TypeScript, SignalR und Swagger. Die lokale Maschine stellt derzeit .NET 8 SDK bereit; die feste .NET-10-Anforderung bleibt deshalb als Upgrade-Limit dokumentiert. PostgreSQL ist die einzige Datenbank. `AI__Provider=Mock` ist Standard; ein OpenAI-kompatibler Provider kann ausschließlich im Backend konfiguriert werden.

Mehr Details: [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md), [`docs/AI-WORKFLOW.md`](docs/AI-WORKFLOW.md), [`docs/INTERVIEW-GUIDE.md`](docs/INTERVIEW-GUIDE.md) und [`PROJECT_STATUS.md`](PROJECT_STATUS.md).
