# Security architecture

The API uses JWT Bearer authentication. The demo login issues an eight-hour token for the synthetic admin identity. Protected controllers use `[Authorize]`; conversation and integration services additionally filter by the authenticated owner. Webhook receipt is anonymous by design, but processing requires an active Webhook integration and valid HMAC-SHA256 signature.

The browser never receives AI API keys or encrypted integration configuration. Integration config is AES-GCM encrypted with `INTEGRATION_ENCRYPTION_KEY`/`Integration:EncryptionKey`; workflow records redact selected patient/contact fields before JSONB persistence. AI write tools require explicit confirmation and tool calls are validated before Application use cases run. Request IDs and webhook event IDs prevent duplicate effects.

This is not a complete production identity or compliance solution: the demo credential and signing key are development values, there is no external identity provider, no rate limiting, no KMS integration, and no automated secret rotation.
