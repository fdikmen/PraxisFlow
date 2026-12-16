# Component diagram

```plantuml
@startuml
skinparam componentStyle rectangle
component "Vue 3 SPA" as Vue
component "ASP.NET Core API" as Api
component "Application use cases" as App
component "Domain" as Domain
component "Infrastructure" as Infra
database "PostgreSQL" as Db
component "IAIProvider" as AI
component "IIntegrationProvider" as Int
component "SignalR Hub" as SignalR
Vue --> Api : REST / JWT
Vue --> SignalR : appointmentChanged
Api --> App
Api --> SignalR
App --> Domain
Infra --> App : implementations
Infra --> Domain
Infra --> Db
Infra --> AI
Infra --> Int
@enduml
```

![Rendered component diagram](../assets/diagrams/component.svg)
