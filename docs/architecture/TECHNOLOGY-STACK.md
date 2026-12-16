# Technology stack

Versions below are taken from project files and installed lock/runtime state on the inspected machine. Frontend package manifests use `latest` ranges for several packages; the resolved versions are therefore documented separately.

| Technology | Version | Use and responsibility |
|---|---:|---|
| .NET / ASP.NET Core | `net10.0` / SDK 10.0.405 | API runtime and hosting |
| C# | SDK default (no explicit `LangVersion`; .NET 10 default is C# 14) | Backend language |
| EF Core | 10.0.1 | ORM, migrations and change tracking |
| Npgsql EF Core | 10.0.0 | PostgreSQL provider and PostgreSQL-specific types/SQL |
| PostgreSQL | Local 16.15 inspected | Durable relational store |
| FluentValidation | 12.2.0 | Patient and appointment command validation |
| JWT Bearer | 10.0.1 | API authentication |
| Swashbuckle | 11.0.1 | OpenAPI/Swagger |
| SignalR | ASP.NET Core plus JS client 11.0.0 | Appointment realtime notification |
| xUnit | 2.9.3 | Backend tests |
| Vue | resolved 3.5.47 | UI composition |
| TypeScript | resolved 7.0.2 | Strict frontend types; `strict: true` |
| Vite | 8.4.4 | Frontend build/dev server |
| Vitest | 5.1.2 | Frontend unit tests |
| Playwright | 1.66.0 | Browser journeys |
| Axios | resolved 1.22.0 | REST client |

AI uses an internal `IAIProvider` abstraction, a deterministic `MockAIProvider`, and an optional `OpenAICompatibleProvider` built on `HttpClient`. Integration uses `IIntegrationProvider`, `MockIntegrationProvider`, `WebhookIntegrationProvider`, AES-GCM and HMAC-SHA256. No provider SDK is required for either boundary.
