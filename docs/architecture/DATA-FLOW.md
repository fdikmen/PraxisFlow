# Data flow

```mermaid
sequenceDiagram
  participant B as Browser
  participant A as API
  participant U as Application use case
  participant P as Provider
  participant D as PostgreSQL
  B->>A: Authenticated command
  A->>U: Owner and DTO
  U->>D: Validate/read/write
  U->>P: Optional external/mock operation
  P-->>U: Result
  U->>D: Execution/audit result
  U-->>A: DTO/status
  A-->>B: JSON response
```

AI and integration provider calls do not hold open database transactions. Appointment persistence precedes the best-effort SignalR broadcast. Webhook payloads are validated and hashed; raw payloads are not stored.
