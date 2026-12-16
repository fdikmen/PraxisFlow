# PostgreSQL

Die Datenbank enthält `Patients`, `Appointments` und `ActivityLogs`. Beziehungen: ein Patient kann mehrere Termine haben; ein Termin verweist mit Restrict-Delete auf den Patienten. UTC wird für gespeicherte Instants verwendet; die Präsentation kann auf `Europe/Berlin` umrechnen.

Die Anwendung nutzt ausschließlich PostgreSQL/Npgsql. Für den lokalen Betrieb reicht PostgreSQL via Homebrew: `brew install postgresql@16`, `brew services start postgresql@16`, `createdb praxisflow`. Der Seed ist synthetisch und idempotent. Der aktuelle Bootstrap verwendet `EnsureCreated`; für den nächsten Ausbau ist eine EF-Migrationshistorie mit `dotnet ef migrations add InitialCreate` vorgesehen.
