# Datenschutz und Geheimnisse

- AI-Schlüssel bleiben im Backend.
- Integrationskonfiguration wird mit AES-GCM verschlüsselt.
- Der 32-Byte-Schlüssel kommt aus `INTEGRATION_ENCRYPTION_KEY` oder der Backend-Konfiguration.
- Workflowdaten werden vor der Speicherung bereinigt.
- Rohe Webhook-Payloads werden nicht gespeichert.
- Zeitstempel werden in UTC gespeichert.

Schlüsselrotation ist aktuell manuell. Für Produktion sollte ein KMS oder Secret Manager verwendet werden.
