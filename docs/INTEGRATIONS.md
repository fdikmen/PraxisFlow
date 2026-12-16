# Integration Hub

## Unterstützte Provider

- `Mock`: vollständig lokaler Connection-Test ohne externe Systeme.
- `Webhook`: generischer Eingang mit HMAC-SHA256-Signaturprüfung und eindeutiger Event-ID.

Kalender-, E-Mail- und medizinische Systeme sind bewusst nicht als verbunden zu betrachten. Dafür existiert nur die Provider-Schnittstelle für zukünftige Implementierungen.

## Verwaltung

Die authentifizierten Endpunkte sind:

- `GET/POST /api/integrations`
- `GET/PUT /api/integrations/{id}`
- `POST /api/integrations/{id}/test`
- `POST /api/integrations/{id}/enable` und `/disable`
- `DELETE /api/integrations/{id}`

Integrationen gehören dem eingeloggten Benutzer. Eine fremde oder unbekannte ID liefert keine Details. Löschen ist eine explizite, dauerhafte Aktion und löscht abhängige Execution- und Webhook-Historie per Cascade.

## Secrets und Rotation

Konfigurationen werden backendseitig mit AES-GCM verschlüsselt. Der 32-Byte-Schlüssel kommt ausschließlich aus `INTEGRATION_ENCRYPTION_KEY` oder `Integration:EncryptionKey` und muss Base64-kodiert sein:

```bash
export INTEGRATION_ENCRYPTION_KEY="$(openssl rand -base64 32)"
```

Der Schlüssel darf nicht in Git, Vue-Konfigurationen oder API-Antworten gelangen. Bei Rotation müssen vorhandene verschlüsselte Blobs mit dem alten Schlüssel entschlüsselt und mit dem neuen Schlüssel erneut verschlüsselt werden; ein produktiver KMS/Secret-Manager ist für eine reale Umgebung vorzuziehen.

## Webhooks

`POST /api/webhooks/{integrationId}` erwartet `X-Event-Id` und `X-Signature`. Die Signatur ist `sha256=<hex-HMAC>` über den unveränderten Request-Body mit dem konfigurierten Secret. Ungültige Signaturen werden abgewiesen. Event-IDs sind je Integration eindeutig; Wiederholungen liefern `Duplicate` und führen keine zweite Verarbeitung aus. Nur Event-Hash, ID und Status werden gespeichert, nicht der Payload.

## Audit und Fehler

Anlegen, Ändern, Aktivieren, Deaktivieren und Löschen werden im bestehenden ActivityLog protokolliert. Connection Tests und Webhook-Verarbeitung werden in `IntegrationExecutions` mit Status, Dauer und Fehlern gespeichert. Provider-Aufrufe finden außerhalb offener Datenbanktransaktionen statt.
