# System context

## Actors and external systems

| Actor/system | Relationship | Current reality |
|---|---|---|
| Practice team | Uses the Vue application | Implemented through the synthetic admin login |
| OpenAI-compatible LLM | Receives backend-managed chat requests | Optional; Mock provider is the default |
| PostgreSQL | Stores practice, AI, integration and audit data | Implemented and verified locally |
| Webhook sender | Sends signed HTTP events | Generic provider implemented; sender is external to this repo |
| Calendar/email/medical systems | Future provider targets | Not connected |

```mermaid
flowchart TB
  Team[Practice team] --> PF[PraxisFlow]
  PF --> DB[(PostgreSQL)]
  PF -. optional .-> LLM[OpenAI-compatible endpoint]
  Sender[Webhook sender] -->|HMAC signed request| PF
  PF -. future only .-> External[Calendar / email / medical systems]
```

The API is the trust boundary for database access, LLM credentials, confirmation, ownership and webhook validation. The browser never connects directly to PostgreSQL or an LLM provider.
