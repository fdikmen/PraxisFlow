# Integration Hub

Der Integration Hub ist auf den angemeldeten Besitzer begrenzt und bietet zwei lokale Provider:

- **Mock:** deterministischer Verbindungstest.
- **Webhook:** HMAC-SHA256-Signatur, Event-ID und Schutz vor doppelter Verarbeitung.

Konfigurationen werden mit AES-GCM verschlüsselt. Die API gibt weder Klartext noch Chiffretext an Vue zurück. Status, Verbindungstests und Ausführungshistorie werden gespeichert.

Externe Kalender-, E-Mail- und medizinische Systeme sind noch nicht verbunden. Die Provider-Schnittstellen sind Erweiterungspunkte für spätere Implementierungen.
