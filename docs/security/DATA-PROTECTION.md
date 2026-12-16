# Data protection

- AI credentials stay in backend configuration and are never sent to Vue.
- Integration configuration is encrypted at rest with AES-GCM. The key must be supplied through `INTEGRATION_ENCRYPTION_KEY` or `Integration:EncryptionKey`; no hardcoded encryption key is used by the protector.
- Workflow JSONB records redact patient names/contact fields and appointment reasons where applicable.
- Webhook raw payloads are not stored; only payload hash, event ID and processing metadata are persisted.
- Database timestamps are UTC instants; business presentation uses `Europe/Berlin`.
- Audit/activity records store actor, operation and limited metadata.

Key rotation is manual in the current implementation: decrypt existing values with the old key and re-encrypt with the new key in a controlled migration. A production deployment should use a KMS or secret manager and versioned key identifiers.
