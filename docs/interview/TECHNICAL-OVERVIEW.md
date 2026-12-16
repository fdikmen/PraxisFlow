# Technical overview

PraxisFlow is a .NET 10/Vue 3 synthetic practice reception. ASP.NET Core exposes authenticated REST and SignalR endpoints. Application services own business workflows; Domain owns entities/rules; Infrastructure implements PostgreSQL/Npgsql, AI providers, encryption and integration providers. PostgreSQL stores appointments, AI conversations/workflows, integrations and audit records.

The AI receptionist is not a free-form database agent. It uses Function Calling schemas, a bounded loop, confirmation for writes and Application use cases for execution. The Integration Hub applies the same boundary: controllers select a use case, providers implement provider behavior, and secrets never leave the backend.
