# KI-Rezeption

1. Vue sendet die deutsche Nachricht an `/api/ai/chat`.
2. Die API lädt oder erstellt ein eigenes Gespräch.
3. Der Provider erhält Nachricht und Tool-Schemas.
4. Tool-Aufrufe werden geprüft und über Application Use Cases ausgeführt.
5. Schreibende Aktionen benötigen eine Bestätigung.
6. Antwort, Tools, Status und Dauer werden gespeichert.

Der Mock-Provider funktioniert ohne Zugangsdaten. Der OpenAI-kompatible Provider liest Endpoint, Modell und Schlüssel ausschließlich im Backend. Der Tool-Loop ist auf fünf Durchläufe begrenzt.
