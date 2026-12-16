# Domain class diagram

```plantuml
@startuml
class Patient
class Appointment
class ActivityLog
class Conversation
class ConversationMessage
class AIWorkflowExecution
class AIWorkflowToolExecution
class Integration
class IntegrationExecution
class IntegrationWebhookEvent
Patient "1" <-- "0..*" Appointment
Conversation "1" <-- "0..*" ConversationMessage
Conversation "1" <-- "0..*" AIWorkflowExecution
AIWorkflowExecution "1" <-- "0..*" AIWorkflowToolExecution
Integration "1" <-- "0..*" IntegrationExecution
Integration "1" <-- "0..*" IntegrationWebhookEvent
@enduml
```

The diagram omits private setters and scalar fields for readability. Relationships and cardinalities match EF foreign keys and delete behaviors.

![Rendered domain class diagram](../assets/diagrams/domain-class.svg)
