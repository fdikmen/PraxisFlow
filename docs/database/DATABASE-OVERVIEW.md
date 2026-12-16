# Datenbankübersicht

PraxisFlow verwendet ausschließlich PostgreSQL über EF Core und Npgsql.

- Verbindung: `ConnectionStrings:Postgres`
- Migrationen: `backend/src/PraxisFlow.Infrastructure/Migrations`
- Anwendung: beim API-Start
- Zeitstempel: UTC
- Geschäftsstunden: `Europe/Berlin`

PostgreSQL schützt parallele Termine mit einer Exclusion Constraint. AI-Tooldaten werden als validiertes JSONB gespeichert. Integrationsgeheimnisse liegen verschlüsselt vor. Webhook-Payloads werden nicht gespeichert; nur Hash und Verarbeitungsstatus bleiben erhalten.

Die lokale Datenbank wurde mit den drei vorhandenen Migrationen geprüft: InitialCreate, AddPersistentAIConversations und AddIntegrationHub.
