# KI-Workflow

## Architektur

Der Browser ruft `POST /api/ai/chat` sowie die authentifizierten Conversation-Endpunkte auf. `ConversationService` prüft die Owner-Identität und persistiert Nachrichten und Workflow-Ausführungen über EF Core/Npgsql. `AIAssistantService` kennt die freigegebenen Tool-Schemas und orchestriert den LLM-Dialog. Kein Provider erhält einen `DbContext`; jede Operation läuft über `IPracticeService` im Application Layer.

## Function-Calling-Lifecycle

1. Die deutsche Nutzernachricht wird zusammen mit einer sicheren Systemanweisung an den Provider gesendet.
2. Der Provider liefert entweder eine Antwort oder strukturierte Tool Calls.
3. Tool-Name und JSON-Argumente werden gegen ein striktes Schema mit `additionalProperties: false` geprüft.
4. Der Application-Use-Case validiert IDs, Berechtigungen, Geschäftsregeln und PostgreSQL-Zustand.
5. Das strukturierte Ergebnis wird als Tool-Nachricht an den Provider zurückgegeben.
6. Der Loop läuft höchstens fünf Iterationen und endet mit einer deutschen Antwort oder einer sicheren Fehlermeldung.

Freigegebene Tools sind `SearchAvailableAppointments`, `FindPatient`, `CreatePatient`, `CreateAppointment`, `RescheduleAppointment`, `CancelAppointment` und `GetPracticeInformation`. Schreibende Tools benötigen `ChatRequest.Confirmed == true`. Ein Modelltext allein ist niemals ein Erfolg; nur das Ergebnis des Application-Use-Cases zählt. Identische schreibende Tool Calls werden innerhalb eines Requests dedupliziert.

## Sicherheit und Inspector

Der Controller verlangt die bestehende Authentifizierung. Der Provider erhält ausschließlich Backend-Konfiguration. Der Workflow-Inspector zeigt Nachricht, LLM-Schritt, Tool, validierte Argumentnamen, Ergebnisstatus, Dauer und Fehler, aber keine API-Schlüssel und keine vollständigen sensiblen Patientendaten. Die UI fordert vor Create-, Reschedule- und Cancel-Aktionen eine ausdrückliche Bestätigung oder Ablehnung an.

## Persistenz und Konsistenz

Eine Conversation gehört zur authentifizierten `Owner`-Identität. Nachrichten erhalten eine eindeutige Sequenz pro Conversation. Eine Anfrage besitzt eine `RequestId`; ein Retry derselben ID liefert den abgeschlossenen Workflow zurück und erzeugt keine zweite Ausführung. User-Nachricht und Workflow-Record werden vor dem externen LLM-Aufruf gespeichert; die Assistant-Nachricht, Tool-Records und der Abschlussstatus werden danach in einem separaten kurzen Datenbankvorgang geschrieben. Während des HTTP-Aufrufs zum Provider bleibt keine Datenbanktransaktion offen.

Tool-Argumente und Ergebnisse werden erst nach JSON-Validierung als JSONB gespeichert. API-Schlüssel, Tokens und unnötige Patientendaten werden nicht persistiert. Archivieren setzt `ArchivedAtUtc` und entfernt die Conversation aus der aktiven Liste. Löschen ist eine explizite, dauerhafte Benutzeraktion und löscht über Foreign-Key-Cascade die abhängige Message- und Workflow-Historie. Eine automatische Retention-Löschung ist nicht aktiv.

## Provider-Konfiguration

Standardmäßig ist `AI__Provider=Mock` aktiv; damit funktionieren lokale Demos ohne Zugangsdaten. Für einen OpenAI-kompatiblen Endpoint:

```bash
AI__Provider=OpenAICompatible
AI__Endpoint=https://provider.example/v1/chat/completions
AI__Model=your-model
AI__ApiKey=backend-only-secret
AI__TimeoutSeconds=30
```

Der Adapter verwendet Bearer-Authentifizierung, Cancellation Tokens, einen konfigurierbaren Timeout und abstrahiert HTTP- sowie malformed-response-Fehler. Die Tests verwenden kontrollierte Mock-HTTP-Antworten. Ein echter Provider-Test ist nur mit gültigem Schlüssel sinnvoll und wurde in der aktuellen Umgebung nicht ausgeführt.
