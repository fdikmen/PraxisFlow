# Persistent conversations

`Conversation.Owner` is the authenticated identity. Conversation queries always filter by owner; unknown or foreign IDs are returned as not found. Messages use a unique `(ConversationId, Sequence)` index. `RequestId` has a unique `(ConversationId, RequestId)` index, so a client retry returns the prior workflow rather than executing the request twice.

The initial user message and running workflow are saved before the LLM call. Assistant message, validated tool records, duration and final status are saved afterward. This avoids holding a database transaction while waiting for provider HTTP. Archive hides a conversation from the active list. Delete is explicit and cascades dependent history.
