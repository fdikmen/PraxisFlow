# Interview-Guide

## 10-Minuten-Demo

1. Mit dem Demo-Admin anmelden und das Dashboard mit echten PostgreSQL-Kennzahlen zeigen.
2. Patienten suchen und die Terminliste öffnen.
3. In der KI-Rezeption die deutsche Anfrage nach verfügbaren Terminen senden.
4. Den Workflow mit Intent, Tool-Auswahl, Validierung und Datenbankergebnis erklären.
5. SignalR und die geplante Erweiterung für bestätigte Schreiboperationen erläutern.

## Gesprächsnotizen

„Ich habe mit PraxisFlow eine Full-Stack-Anwendung für die digitale Rezeption einer Arztpraxis entwickelt. Das Backend basiert auf ASP.NET Core und C#, das Frontend auf Vue 3 und TypeScript. Als Datenbank verwende ich PostgreSQL mit Entity Framework Core und Npgsql.

Ein besonderer Schwerpunkt ist die KI-Rezeption. Ich verwende das LLM nicht nur als Chatbot, sondern als Orchestrierungsschicht. Das Modell interpretiert die Anfrage des Benutzers und entscheidet, welches Backend-Tool benötigt wird. Über Function Calling werden klar definierte Tools aufgerufen.

Die eigentliche Geschäftslogik bleibt vollständig in der Application Layer. Das LLM hat keinen direkten Datenbankzugriff. Validierung, Autorisierung und Geschäftsregeln werden im Backend ausgeführt.“

Clean Architecture hält Geschäftsregeln testbar. Dependency Injection macht Provider und Datenzugriff austauschbar. SignalR ist für Ereignisse wie neue Termine vorgesehen. Unit-Tests prüfen Regeln isoliert, Integrationstests prüfen PostgreSQL. Die Demo ist bewusst nicht als zertifiziertes Medizinprodukt oder DSGVO-Nachweis zu verstehen.
