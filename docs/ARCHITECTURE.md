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

Die Vue-Oberfläche hält keine Geschäftslogik. Sie zeigt die Antwort, Bestätigungszustände und den sanitisierten Workflow-Inspector. Die Gesprächsorchestrierung ist aktuell request-scoped; eine persistierte Konversationshistorie ist ein bewusst offener nächster Schritt.
