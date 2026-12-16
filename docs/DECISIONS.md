# Architekturentscheidungen

- PostgreSQL ist die alleinige Datenbank, weil Termin- und Zeitabfragen relational und im Zielmarkt gut betreibbar sind.
- Vue 3 mit TypeScript liefert eine kompakte, zugängliche SaaS-Oberfläche.
- Clean Architecture trennt fachliche Regeln von EF Core, HTTP und AI-Providern.
- KI-Tools rufen Application-Use-Cases auf und erhalten niemals direkten Datenbankzugriff.
- Der Mock-Provider ist Standard, damit die Demo ohne API-Key reproduzierbar bleibt.
- Das Repository targetet aktuell net8.0, da auf dem Entwicklungsgerät nur .NET 8 SDK vorhanden ist; die Zielarchitektur bleibt auf ein späteres net10.0-Upgrade vorbereitet.
