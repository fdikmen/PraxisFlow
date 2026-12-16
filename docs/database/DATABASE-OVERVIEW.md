# Database overview

PraxisFlow uses PostgreSQL exclusively through EF Core 10.0.1 and Npgsql 10.0.0. PostgreSQL was selected because it supports the appointment overlap exclusion index (`gist` + `tstzrange`) and JSONB for validated AI tool records.

The API reads `ConnectionStrings:Postgres`; migrations are under `backend/src/PraxisFlow.Infrastructure/Migrations` and are applied during startup by `SeedData.InitializeAsync`. The inspected local database is PostgreSQL 16.15. The live schema contains the three expected migrations: `InitialCreate`, `AddPersistentAIConversations` and `AddIntegrationHub`.

Stored timestamps use PostgreSQL `timestamp with time zone` and UTC values. Appointment business-hours validation converts instants to `Europe/Berlin`. The API does not keep a transaction open during LLM or provider HTTP calls. Conversation and integration writes use short EF Core save operations around external calls.

`AIWorkflowToolExecutions.ArgumentsJson` and `ResultJson` are JSONB. Tool data is schema-validated and selected patient/contact fields are redacted before persistence. Integration configuration is stored as AES-GCM ciphertext, not JSONB plaintext. Webhook payloads are not stored; only an SHA-256 hash and processing metadata are retained.
