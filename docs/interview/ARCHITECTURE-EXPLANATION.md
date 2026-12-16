# Five-to-ten minute architecture explanation

“PraxisFlow is a small but deliberately layered .NET 10 system for a German medical-practice reception demo. The browser is a Vue 3 TypeScript SPA; it talks only to an authenticated ASP.NET Core API. The API composes Domain, Application and Infrastructure rather than letting controllers or the LLM talk to EF Core directly.

The Domain contains appointment, conversation and integration state transitions. Application services implement use cases and ports. Infrastructure maps those ports to EF Core/Npgsql, a Mock or OpenAI-compatible provider, and Mock/Webhook integrations. PostgreSQL is the source of truth: an exclusion constraint protects concurrent appointment ranges, unique conversation request IDs make retries idempotent, and unique webhook event IDs prevent replayed duplicates.

The AI path sends tool schemas to the provider, validates tool calls, applies confirmation gates and executes only Application use cases. Conversation messages and workflow results are persisted around the provider call, without holding a transaction open during network latency. The Integration Hub encrypts configuration with AES-GCM, verifies webhook HMAC signatures, and records execution/audit history.

SignalR is an optimization for dashboard freshness, not the persistence mechanism. The current limitations are the fixed demo identity, absence of external calendar/email/medical providers, manual key rotation and no production KMS or distributed deployment.”

## Kurze deutsche Version

„PraxisFlow ist eine geschichtete .NET-10-Anwendung mit Vue-Frontend und PostgreSQL. Die Application-Schicht steuert die Use Cases; weder Controller noch LLM greifen direkt auf EF Core zu. Function Calling liefert strukturierte Vorschläge, aber Backend-Validierung und Bestätigung kontrollieren Seiteneffekte. Conversations, Workflows und Integrationen werden owner-bezogen gespeichert. PostgreSQL schützt parallele Termine und doppelte Requests. SignalR aktualisiert Dashboards, bleibt aber ein optionaler Realtime-Kanal. Externe Kalender- oder Medizinsysteme sind noch nicht angebunden.“
