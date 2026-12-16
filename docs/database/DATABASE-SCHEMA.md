# Database schema

This inventory was checked against the live `praxisflow` database and EF mappings.

| Table | Purpose | Important keys/constraints |
|---|---|---|
| `Patients` | Synthetic patient records | PK `Id`; index `(LastName, FirstName)` |
| `Appointments` | Scheduled/cancelled appointments | FK `PatientId` RESTRICT; index `(DoctorName, StartsAtUtc, Status)`; active overlap exclusion index |
| `Activities` | Audit/activity records | PK `Id`; index `OccurredAtUtc` |
| `Conversations` | Owner-scoped AI conversations | PK `Id`; index `(Owner, UpdatedAtUtc)` |
| `ConversationMessages` | Ordered user/assistant messages | FK Conversation CASCADE; unique `(ConversationId, Sequence)` |
| `AIWorkflowExecutions` | One AI request lifecycle | FK Conversation CASCADE; unique `(ConversationId, RequestId)` |
| `AIWorkflowToolExecutions` | Validated tool-call records | FK Workflow CASCADE; unique `(WorkflowExecutionId, Sequence)`; JSONB arguments/results |
| `Integrations` | Owner-scoped provider configuration/status | unique `(Owner, Name)`; encrypted configuration |
| `IntegrationExecutions` | Connection/webhook execution history | FK Integration CASCADE; index `(IntegrationId, StartedAtUtc)` |
| `IntegrationWebhookEvents` | Webhook idempotency/status | FK Integration CASCADE; unique `(IntegrationId, EventId)` |

All entity IDs are PostgreSQL `uuid`. Nullable timestamps represent not-yet-tested or incomplete operations. `Appointments.Status` is the integer-backed `AppointmentStatus` enum (`Scheduled=0`, `Completed=1`, `Cancelled=2`).

The full column-level representation is in [schema.dbml](schema.dbml) and [er-diagram.mmd](diagrams/er-diagram.mmd).

![PostgreSQL entity relationship diagram](../assets/diagrams/database-schema.svg)
