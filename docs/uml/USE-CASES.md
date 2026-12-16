# Use cases

The current system exposes one synthetic authenticated practice-team actor. The unauthenticated webhook sender is a separate technical actor.

```plantuml
@startuml
left to right direction
actor "Practice team" as Team
actor "Webhook sender" as Sender
rectangle PraxisFlow {
  usecase "Login" as Login
  usecase "Manage patients" as Patients
  usecase "Create/reschedule/cancel appointment" as Appointment
  usecase "View realtime dashboard" as Dashboard
  usecase "Chat with AI receptionist" as AI
  usecase "Review persistent conversations" as Conversations
  usecase "Manage integrations" as Integrations
  usecase "Test integration connection" as Test
  usecase "Receive signed webhook" as Webhook
}
Team --> Login
Team --> Patients
Team --> Appointment
Team --> Dashboard
Team --> AI
Team --> Conversations
Team --> Integrations
Integrations --> Test
Sender --> Webhook
@enduml
```

The role enum exists in the Domain project, but the current demo login emits only the Admin role and controllers use authenticated ownership rather than role-specific policies.

![Rendered use-case diagram](../assets/diagrams/use-case.svg)
