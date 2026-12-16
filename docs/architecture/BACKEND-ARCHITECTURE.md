# Backend

Die API ist ein modularer Monolith mit vier Projekten:

- **API:** Controller, JWT, Swagger, SignalR und Fehlerbehandlung.
- **Application:** Use Cases, DTOs, Validierung und Provider-Schnittstellen.
- **Domain:** Entitäten, Statuswechsel und Geschäftsregeln.
- **Infrastructure:** EF Core, PostgreSQL, Migrationen, AI- und Integrations-Provider.

Wichtige Use Cases:

- `PracticeService` verwaltet Patienten und Termine.
- `AIAssistantService` steuert Function Calling und Workflow-Speicherung.
- `ConversationService` schützt und speichert Gespräche.
- `IntegrationService` verwaltet Integrationen und Webhooks.

Controller greifen nicht direkt auf EF Core oder Provider zu. SignalR wird erst nach erfolgreicher Termin-Speicherung ausgelöst. Ein getrenntes Dashboard kann daher höchstens ein Update verpassen, aber keinen gespeicherten Termin verlieren.
