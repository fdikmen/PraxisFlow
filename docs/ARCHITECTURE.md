# Architektur

PraxisFlow ist in Domain, Application, Infrastructure und API gegliedert. Die Abhängigkeiten zeigen nach innen: Domain kennt keine Datenbank oder HTTP-Schicht; Application kennt nur Use-Case-Verträge; Infrastructure implementiert PostgreSQL; API komponiert die Anwendung.

Die Praxis-Use-Cases liegen in `PracticeService`. Controller sind dünne Adapter. PostgreSQL wird über EF Core/Npgsql verwendet. Termine werden vor dem Insert gegen aktive Termine desselben Arztes geprüft; zusätzlich schützt ein Index die häufige Abfrage. Für eine Produktionsversion wäre eine PostgreSQL-Exclusion-Constraint oder serialisierbare Transaktion die nächste Härtungsstufe.

Der Frontend-Client hält keine Geschäftslogik. Vue zeigt Zustände an und ruft typisierte API-Funktionen auf. Der AI-Controller ist im Demo-Slice ein Mock-Orchestrator; Tool-Aufrufe bleiben hinter der Application-Schnittstelle.
