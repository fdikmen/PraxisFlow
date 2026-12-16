# PraxisFlow

![PraxisFlow demo](artifacts/local-demo/praxisflow-demo.gif)

![PraxisFlow Clean Architecture](artifacts/local-demo/screenshots/05-architecture.png)

PraxisFlow ist eine synthetische Demo einer KI-gestützten digitalen Rezeption für deutsche Arztpraxen. Die Anwendung zeigt Patientenverwaltung, Terminplanung, kontrolliertes LLM-Tool-Calling, Workflow-Transparenz und Echtzeit-Updates.

Die Demo-Animation zeigt den realen lokalen UI-Flow sowie die Clean-Architecture-Struktur. Die einzelnen Screenshots liegen unter [artifacts/local-demo/screenshots](artifacts/local-demo/screenshots); das SVG-Logo ist [hier](frontend/src/assets/praxisflow-logo.svg) verfügbar.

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
npm run test:e2e
```

## Stack und Grenzen

ASP.NET Core/C#, PostgreSQL mit EF Core/Npgsql, Vue 3, Vite, TypeScript, SignalR und Swagger. Das Backend targetet `net10.0` und wurde mit SDK 10.0.405 verifiziert. PostgreSQL ist die einzige Datenbank. `AI__Provider=Mock` ist Standard; ein OpenAI-kompatibler Provider kann ausschließlich im Backend konfiguriert werden.

Mehr Details: [`docs/README.md`](docs/README.md), [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md), [`docs/AI-WORKFLOW.md`](docs/AI-WORKFLOW.md) und [`PROJECT_STATUS.md`](PROJECT_STATUS.md).

Der Integration Hub unterstützt owner-scoped Mock- und generische Webhook-Integrationen. Für lokale Nutzung muss ein 32-Byte-Schlüssel als Base64 gesetzt werden: `export INTEGRATION_ENCRYPTION_KEY="$(openssl rand -base64 32)"`. Dieser Schlüssel wird nicht in Git gespeichert; bei Rotation müssen bestehende Secrets mit dem alten Schlüssel migriert oder erneut eingegeben werden. Externe Kalender-, E-Mail- und medizinische Systeme sind nicht verbunden.

### KI-Rezeption konfigurieren

Ohne Zugangsdaten läuft die KI-Rezeption mit dem deterministischen Mock-Provider. Ein OpenAI-kompatibler Provider wird ausschließlich im Backend aktiviert; der API-Schlüssel wird nie an Vue oder den Browser ausgeliefert:

```bash
export AI__Provider=OpenAICompatible
export AI__Endpoint=https://example.invalid/v1/chat/completions
export AI__Model=your-model
export AI__ApiKey=your-backend-only-secret
export AI__TimeoutSeconds=30
dotnet run --project backend/src/PraxisFlow.Api
```

Der Provider unterstützt Chat-Completions mit Function Calling, Cancellation und HTTP-Fehlerbehandlung. Unter `KI-Rezeption` werden Conversations und Workflow-Ausführungen in PostgreSQL gespeichert und nach einem Reload wieder geladen. Die automatisierten Tests verwenden Mock-HTTP-Antworten; ein echter Provider-Test wird nur mit einem gültigen Schlüssel und einem erreichbaren Endpoint ausgeführt und ist in dieser Umgebung nicht enthalten.

Conversation-Endpunkte sind authentifiziert: `POST/GET /api/conversations`, `GET /api/conversations/{id}`, `POST /api/conversations/{id}/archive` und `DELETE /api/conversations/{id}`. Jeder Datensatz ist an die authentifizierte Identität gebunden. Archivieren blendet eine Conversation aus der aktiven Liste aus; Löschen ist eine explizite, dauerhafte Löschung der Conversation samt abhängiger Historie.

Die Terminbuchung erfolgt über die deutsche Terminansicht. Patient, synthetischer Arzt, Datum, Praxis-Zeitfenster, Dauer und Anlass werden an die bestehende API gesendet. Die Geschäftszeiten-, UTC-, Autorisierungs- und Konfliktregeln bleiben im Backend; ein konkurrierender Zeitraum wird als verständlicher HTTP-409-Hinweis angezeigt. Erfolgreiche Buchungen lösen das bestehende SignalR-Ereignis aus und aktualisieren verbundene Dashboards.
