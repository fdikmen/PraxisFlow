# AI Function Calling

The implemented tools are `SearchAvailableAppointments`, `FindPatient`, `CreatePatient`, `CreateAppointment`, `RescheduleAppointment`, `CancelAppointment` and `GetPracticeInformation`. Definitions include descriptions, strict object schemas and confirmation metadata.

The orchestration is:

```text
user -> provider request -> tool call -> schema validation -> confirmation gate
     -> Application use case -> structured tool result -> provider follow-up
     -> final German response -> persisted workflow
```

The model never supplies authority: the authenticated actor, backend validation, domain rules and database constraints remain authoritative. Maximum iterations prevent loops. The workflow inspector exposes status, timing and sanitized payload summaries.
