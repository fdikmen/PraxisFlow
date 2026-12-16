# Design decisions

1. **PostgreSQL only**: PostgreSQL provides the exclusion constraint used for overlapping active appointments and JSONB for validated AI records.
2. **Application ports instead of generic repositories**: the use cases need specific operations; `IPracticeDb` keeps EF details out of Application services without adding a broad abstraction.
3. **Backend-only AI credentials**: the browser sends business requests to the API; only Infrastructure reads `AI:ApiKey`.
4. **Function Calling with confirmation**: the model proposes structured operations, while Application validates and executes side effects.
5. **Request-scoped database writes around LLM calls**: user messages/workflow starts are saved before the external call and final records after it; no DB transaction spans provider latency.
6. **Provider interfaces**: Mock and Webhook providers are meaningful local implementations; future calendar/email providers can be added without controller changes.
7. **AES-GCM configuration protection**: secrets are encrypted at rest with a 32-byte environment/config key. Rotation is an operational migration, not an implicit fallback.
8. **Best-effort SignalR**: persistence is authoritative; realtime delivery failure is logged and does not roll back an appointment.
