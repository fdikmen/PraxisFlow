# Integration Hub

The Integration Hub is owner-scoped and supports two real local providers:

- **Mock**: deterministic connection test and execution history.
- **Webhook**: anonymous signed input with `X-Event-Id` and `X-Signature`, HMAC-SHA256 validation, event hash storage and unique event-id deduplication.

Configuration is encrypted with AES-GCM using a backend-managed 32-byte Base64 key. API responses expose configuration keys/status only, not plaintext or ciphertext. Lifecycle operations are create, update, enable, disable, connection test and explicit delete. Activity operations are written to `Activities`; provider attempts are written to `IntegrationExecutions`.

External calendar, email and medical integrations are not implemented. The provider interfaces are extension points, not proof of external connectivity.
