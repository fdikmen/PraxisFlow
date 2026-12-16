# Authentifizierung und Berechtigungen

`POST /api/auth/login` prüft die synthetischen Demo-Zugangsdaten und erstellt ein acht Stunden gültiges JWT. Geschützte Controller verlangen `[Authorize]`.

Gespräche und Integrationen werden zusätzlich nach `User.Identity.Name` gefiltert. Ein gültiger Benutzer kann daher nicht die Daten eines anderen Besitzers laden.

Die aktuelle Anmeldung ist nur für die Demo gedacht. Es gibt keine persistierten Benutzer, keinen externen Identity Provider und keine feinen Rollen für Arzt oder Rezeption.

Webhooks sind absichtlich anonym erreichbar, benötigen aber eine gültige HMAC-Signatur und eine aktive Webhook-Integration.
