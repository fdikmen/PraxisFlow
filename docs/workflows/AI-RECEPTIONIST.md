# AI receptionist workflow

The authenticated Vue AI view posts `ChatRequest` to `/api/ai/chat`. `AIAssistantService` begins or continues an owner-scoped conversation, sends system/user context to `IAIProvider`, validates returned tool calls, invokes Application use cases, and persists the final workflow. The loop is capped at five iterations.

The Mock provider is deterministic and credential-free. `OpenAICompatibleProvider` is backend-only, reads endpoint/model/key from configuration, sends chat-completion tool schemas and handles timeout, cancellation, HTTP and malformed responses. No provider can access EF Core directly.

Create, reschedule and cancel tools require `Confirmed=true`. Tool names and arguments are validated before execution; repeated write calls are suppressed within a request. Conversation messages and workflow execution status are persisted even for failures. Sensitive fields are redacted in persisted tool records.
