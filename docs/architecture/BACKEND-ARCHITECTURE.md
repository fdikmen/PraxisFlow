# Backend architecture

`Program.cs` composes authentication, authorization, controllers, CORS, SignalR and Infrastructure registrations. `ServiceCollectionExtensions.AddInfrastructure` registers the PostgreSQL context, Application services, AI provider selection, integration providers and secret protector.

The principal use cases are:

- `PracticeService`: patient and appointment operations, business-hour validation in `Europe/Berlin`, conflict query and audit activity.
- `AIAssistantService`: system prompt, tool schemas, provider loop, confirmation, iteration limit, duplicate side-effect guard and workflow persistence.
- `ConversationService`: owner checks, ordered messages, archive/delete policy and request-id deduplication.
- `IntegrationService`: owner-scoped lifecycle, encrypted configuration, provider resolution, connection execution and webhook event idempotency.

Exception mapping in the API converts validation errors to 400, missing resources to 404, domain conflicts to 409 and unauthorized webhook signatures to 401. SignalR broadcast is deliberately best effort after appointment persistence; a disconnected client does not turn a successful write into a failed request.
