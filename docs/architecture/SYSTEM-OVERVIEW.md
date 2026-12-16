# Systemübersicht

PraxisFlow ist eine lokale Demo für eine digitale Praxisrezeption. Die Anwendung kann:

- synthetische Patienten und Termine anzeigen,
- Termine anlegen und Konflikte verhindern,
- eine kontrollierte KI-Rezeption ausführen,
- Gespräche und Workflows speichern,
- verbundene Dashboards per SignalR aktualisieren,
- Mock- und Webhook-Integrationen verwalten.

## Aufbau

```text
Vue 3 / TypeScript
        |
ASP.NET Core API
        |
Application Use Cases -> Domain Rules
        |
Infrastructure -> PostgreSQL, AI- und Integration-Provider
```

![Systemarchitektur](../assets/diagrams/component.svg)

PostgreSQL ist die einzige Datenbank. Der Browser spricht nur mit der API. Der Browser greift weder auf PostgreSQL noch direkt auf einen LLM zu.

## Grenzen

Die Anmeldung ist eine feste Demo-Identität. Externe Kalender-, E-Mail- und medizinische Systeme sind nicht angeschlossen. Der OpenAI-kompatible Provider wurde nur mit Mock-HTTP-Antworten getestet.
