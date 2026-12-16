# Migrations

| Migration | Purpose | Verification |
|---|---|---|
| `20261216053613_InitialCreate` | Patients, appointments, activities, PostgreSQL extension and appointment exclusion constraint | Applied |
| `20261216084718_AddPersistentAIConversations` | Conversations, ordered messages and AI workflow records | Applied |
| `20261216091841_AddIntegrationHub` | Integrations, execution history and webhook events | Applied |

The migrations are additive. No migration is removed or rewritten by this documentation milestone. Discovery was executed with `dotnet ef migrations list`; the live database reported all three migrations in `__EFMigrationsHistory`. No destructive database operation was used.
