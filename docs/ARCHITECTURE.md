# Architektur

PraxisFlow ist in Domain, Application, Infrastructure und API gegliedert. Die Abhängigkeiten zeigen nach innen: Domain kennt keine Datenbank oder HTTP-Schicht; Application kennt nur Use-Case-Verträge; Infrastructure implementiert PostgreSQL und externe Provider; API komponiert die Anwendung.

Die Praxis-Use-Cases liegen in `PracticeService`. Controller sind dünne Adapter. PostgreSQL wird ausschließlich über EF Core/Npgsql verwendet. Termine werden durch Backend-Validierung und die bestehende Datenbank-Konfliktabsicherung geschützt.

## AI-Grenzen

```text
Vue AI view
    -> authenticated API controller
        -> AIAssistantService (max. 5 iterations, schemas, confirmation)
            -> IAIProvider (Mock oder OpenAI-compatible HTTP)
            -> IPracticeService use cases
                -> PostgreSQL via EF Core/Npgsql
```

Der LLM-Provider darf weder PostgreSQL noch EF Core direkt aufrufen. `AIAssistantService` validiert Tool-Namen und Argumente, erzwingt die Bestätigung für schreibende Aktionen und gibt nur strukturierte Use-Case-Ergebnisse an den Provider zurück. Der API-Key wird ausschließlich aus Backend-Konfiguration gelesen. Der Mock-Provider ist für lokale Demos verfügbar; der OpenAI-kompatible Provider unterstützt Tool Calls, Cancellation, Timeout und sichere Fehlerbehandlung.

## Persistente Conversations

```text
authenticated user
    -> ConversationsController (owner-scoped)
        -> IConversationService
            -> Conversation
            -> ConversationMessage (unique sequence)
            -> AIWorkflowExecution
                -> AIWorkflowToolExecution (validated JSONB)
```

`ConversationService` ist für Ownership, aktive/archivierte Zustände, geordnete Nachrichten und Retry-Deduplizierung zuständig. Die LLM-Anfrage läuft außerhalb einer Datenbanktransaktion. Nach dem LLM-Ergebnis werden Assistant-Nachricht, strukturierte Tool-Aufzeichnungen, Status, Fehler und Dauer in einem kurzen Schreibvorgang gespeichert. Foreign-Key-Cascade gilt nur innerhalb der explizit gelöschten Conversation.

Die Vue-Oberfläche hält keine Geschäftslogik. Sie zeigt Conversation-Sidebar, persistierte Nachrichten, Bestätigungszustände und den sanitisierten Workflow-Inspector. Conversation-Liste und Detailansicht sind ausschließlich owner-scoped über authentifizierte API-Endpunkte.

## Integration Hub

```text
Vue Integration Hub
    -> authenticated IntegrationsController
        -> IIntegrationService (ownership, lifecycle, audit)
            -> IIntegrationProviderResolver
                -> MockIntegrationProvider / WebhookIntegrationProvider
            -> ISecretProtector (AES-GCM, backend key)
            -> PostgreSQL Integration + Execution + WebhookEvent tables
```

Provider-spezifische Logik liegt hinter `IIntegrationProvider`; Controller und Vue kennen keine Secrets. Connection Tests werden außerhalb einer offenen Datenbanktransaktion ausgeführt. Webhooks sind anonyme Eingänge, aber nur mit owner-unabhängiger Integration-ID, aktivem Webhook-Typ und gültiger HMAC-Signatur verarbeitbar. Event-IDs sind pro Integration eindeutig und verhindern doppelte Verarbeitung.
