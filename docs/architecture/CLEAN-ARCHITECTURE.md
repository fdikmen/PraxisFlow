# Clean Architecture

The solution is split into four projects:

```text
PraxisFlow.Api
  -> PraxisFlow.Application
  -> PraxisFlow.Infrastructure
       -> PraxisFlow.Application
       -> PraxisFlow.Domain
PraxisFlow.Application
  -> PraxisFlow.Domain
PraxisFlow.Domain
  -> no project references
```

## Responsibilities

- **Domain**: entities, state transitions and domain exceptions (`Patient`, `Appointment`, `Conversation`, AI workflow records, `Integration` and webhook records).
- **Application**: contracts, DTOs, use-case services (`PracticeService`, `AIAssistantService`, `ConversationService`, `IntegrationService`), validation and provider interfaces.
- **Infrastructure**: `PraxisDbContext`, PostgreSQL/Npgsql mappings, migrations, seed data, AI provider adapters, AES-GCM protector and integration providers.
- **API**: HTTP controllers, JWT setup, exception mapping, CORS, Swagger, SignalR hub and composition root.

Dependency inversion is visible in `IPracticeDb`, `IAIProvider`, `IConversationService`, `IIntegrationProviderResolver`, `ISecretProtector` and `IIntegrationService`. Controllers depend on Application contracts rather than EF Core or provider implementations. The repository uses EF Core directly through the Application database port; there is no generic repository abstraction.
