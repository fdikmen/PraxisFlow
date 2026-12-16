# KI-Workflow

Der Mock-Provider demonstriert den kontrollierten Ablauf: Nachricht → Intent → Tool `SearchAvailableAppointments` → Backend-Validierung → PostgreSQL → Antwort. Der Provider erhält keinen DbContext und darf keine SQL-Anweisung erzeugen. Ein echter OpenAI-kompatibler Adapter kann später denselben Tool-Vertrag nutzen; Endpoint, Modell und API-Key gehören ausschließlich in Backend-Konfiguration.

Schreibende Operationen wie `CreateAppointment`, `CancelAppointment` und `RescheduleAppointment` müssen in der vollständigen Orchestrierung ein explizites `Confirmed` erhalten. Ein Modelltext gilt niemals als Beleg für Erfolg; nur das Ergebnis des Application-Use-Cases darf Erfolg melden. Workflow-Ereignisse werden ohne Geheimnisse und ohne unnötige Gesundheitsdaten dargestellt.
