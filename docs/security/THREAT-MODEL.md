# Threat model

| Asset | Threat surface | Implemented mitigation | Remaining limitation |
|---|---|---|---|
| Patient/appointment data | REST API and AI tools | JWT, Application validation, backend-only access | Demo identity and coarse roles |
| AI provider key | Configuration/browser boundary | Backend-only config, no inspector exposure | Environment/secret manager operational responsibility |
| Integration secrets | DB/API/UI | AES-GCM, no secret response fields | Manual key rotation; no KMS |
| Appointment integrity | Concurrent requests | Domain checks plus PostgreSQL exclusion constraint | Single database topology |
| AI side effects | Model output/retries | strict schemas, confirmation, request IDs, duplicate guard | Request-level orchestration, not distributed workflow engine |
| Webhook endpoint | Forged/replayed events | HMAC signature, unique event ID, concurrent duplicate handling, 120-request/minute policy and 1 MiB body cap | No provider-specific replay window |
| Audit history | Unauthorized access/deletion | owner filtering and explicit cascade policy | Activity log has no immutable/WORM storage |

Trust boundaries are the browser/API boundary, API/provider boundary, API/PostgreSQL boundary and anonymous webhook/API boundary. The authentication endpoint is limited to 10 requests/minute per application instance. Logging must not include tokens, API keys or raw webhook payloads. Responses include `X-Content-Type-Options`, `X-Frame-Options` and `Referrer-Policy`; deployment-specific CSP and HSTS remain reverse-proxy responsibilities.
