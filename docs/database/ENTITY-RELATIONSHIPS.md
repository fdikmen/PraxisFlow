# Entity relationships

- Patient 1:N Appointment. Appointment deletion is not allowed to cascade to patients (`RESTRICT`).
- Conversation 1:N ConversationMessage. Deleting a conversation cascades its messages.
- Conversation 1:N AIWorkflowExecution. Deleting a conversation cascades workflow executions.
- AIWorkflowExecution 1:N AIWorkflowToolExecution. Tool records cascade with their workflow.
- Integration 1:N IntegrationExecution. Deleting an integration removes its execution history.
- Integration 1:N IntegrationWebhookEvent. Deleting an integration removes webhook idempotency history.

There are no EF navigation properties exposed for the conversation and integration collections; the relationships are represented by foreign-key mappings and queried by owner/service methods. Owner is an application-level boundary, not a database foreign key to a user table because the current demo has no persisted user table.
