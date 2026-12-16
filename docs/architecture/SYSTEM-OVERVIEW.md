# System overview

PraxisFlow is a synthetic German-practice reception application. A practice team can authenticate, inspect patients and appointments, create appointments, use a controlled AI receptionist, review persistent conversations and workflow executions, and manage local mock/webhook integrations.

The current system is a macOS-native development demo. PostgreSQL is the only database. The application is intentionally not a connected medical, calendar, email, or production-compliance system.

## Implemented capabilities

- JWT demo login and authenticated API routes.
- Patient listing and synthetic seed data.
- Appointment creation, rescheduling, cancellation, validation and PostgreSQL exclusion-based conflict prevention.
- SignalR appointment notifications to connected Vue clients.
- Mock and OpenAI-compatible AI providers, Function Calling, confirmation gates and workflow inspection.
- Owner-scoped persistent conversations, ordered messages and request-id deduplication.
- Owner-scoped Integration Hub with AES-GCM configuration protection, Mock provider and HMAC-SHA256 Webhook provider.

## High-level architecture

```mermaid
flowchart LR
  User[Practice team] --> Vue[Vue 3 + TypeScript frontend]
  Vue -->|JWT HTTP| API[ASP.NET Core API]
  Vue <-->|SignalR appointmentChanged| API
  API --> App[Application use cases]
  App --> Domain[Domain entities and rules]
  App --> Infra[Infrastructure ports]
  Infra --> PG[(PostgreSQL via EF Core/Npgsql)]
  Infra --> AI[Mock or OpenAI-compatible provider]
  Infra --> Int[Mock/Webhook integration providers]
  API --> Hub[SignalR hub]
```

Rendered source: ![System architecture](../assets/diagrams/component.svg)

## Current limitations

The login is a fixed synthetic demo identity, authorization is authenticated-owner based rather than a full multi-tenant practice/role policy, and external calendar/email/medical integrations are not implemented. The OpenAI-compatible adapter is tested with mocked HTTP responses; no external provider credential is committed or required.
