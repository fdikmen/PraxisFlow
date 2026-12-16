# Technische Übersicht

PraxisFlow ist eine .NET-10-API mit Vue-3-Frontend und PostgreSQL.

Die Application-Schicht steuert die Use Cases. Domain enthält die Regeln. Infrastructure verbindet PostgreSQL, AI-Provider und Integrations-Provider. Controller und LLM greifen nicht direkt auf EF Core zu.

Die KI nutzt Function Calling, strikte Schemas und Bestätigung für Schreibaktionen. PostgreSQL schützt parallele Termine und doppelte Requests. SignalR aktualisiert verbundene Dashboards.

Bekannte Grenzen: Demo-Login, keine externen Kalender-/E-Mail-/Medizinsysteme, manuelle Schlüsselrotation und kein Produktionsbetrieb.
