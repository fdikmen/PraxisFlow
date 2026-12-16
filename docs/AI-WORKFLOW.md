# KI-Workflow

Der Mock-Provider demonstriert den kontrollierten Ablauf: Nachricht → Intent → Tool `SearchAvailableAppointments` → Backend-Validierung → PostgreSQL → Antwort. Der Provider erhält keinen DbContext und darf keine SQL-Anweisung erzeugen. Der `OpenAICompatibleProvider` sendet konfigurierbare Chat-Completions mit Function-Calling-Schemas; Endpoint, Modell und API-Key gehören ausschließlich in Backend-Konfiguration. Der externe Provider wurde mangels API-Credentials nicht live verifiziert.

Schreibende Operationen wie `CreateAppointment`, `CancelAppointment` und `RescheduleAppointment` müssen in der vollständigen Orchestrierung ein explizites `Confirmed` erhalten. Ein Modelltext gilt niemals als Beleg für Erfolg; nur das Ergebnis des Application-Use-Cases darf Erfolg melden. Workflow-Ereignisse werden ohne Geheimnisse und ohne unnötige Gesundheitsdaten dargestellt.
