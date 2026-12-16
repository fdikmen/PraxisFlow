# Interview talking points

- **Why Clean Architecture?** It keeps domain rules independent and makes AI/integration providers replaceable at the Infrastructure edge.
- **Why PostgreSQL?** It is the only supported database and supplies the range exclusion index needed for concurrent appointment conflict protection.
- **Why EF Core/Npgsql?** EF provides migrations/change tracking; Npgsql preserves PostgreSQL features such as JSONB, GiST and `tstzrange`.
- **Why SignalR?** Appointment changes can refresh connected dashboards without polling; persistence remains authoritative.
- **Why Vue/TypeScript?** Vue fits the compact SPA and strict TypeScript keeps API/UI contracts explicit.
- **Why Function Calling?** Structured tools constrain model output and make validation, authorization and confirmation observable.
- **Why no database access for the LLM?** It limits blast radius; all actions pass through authenticated Application use cases and domain validation.
- **How are side effects controlled?** Confirmation gates, strict schemas, domain checks, unique request IDs and duplicate write protection.
- **How are concurrent bookings handled?** Application checks overlap and PostgreSQL’s exclusion constraint is the final concurrency guard.
- **How are time zones handled?** Stored instants are UTC; business-hour checks convert to `Europe/Berlin`.
- **How are conversations persisted?** Owner-scoped conversation rows, unique message sequences, workflow rows and request-id deduplication.
- **How are secrets protected?** AI keys remain backend-only; integration config uses AES-GCM and a Base64 32-byte operational key.
- **How would it scale?** Add a real identity provider, managed PostgreSQL, background execution/outbox, distributed SignalR backplane and KMS; these are not current features.
- **What comes before production?** Replace demo auth/secrets, add rate limiting, retention, observability, compliance review, provider-specific contracts, retry policies and deployment hardening.
