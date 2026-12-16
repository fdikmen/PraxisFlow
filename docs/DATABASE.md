# PostgreSQL

Die Datenbank enthält `Patients`, `Appointments` und `ActivityLogs`. Beziehungen: ein Patient kann mehrere Termine haben; ein Termin verweist mit Restrict-Delete auf den Patienten. UTC wird für gespeicherte Instants verwendet; die Präsentation kann auf `Europe/Berlin` umrechnen.

Die Anwendung nutzt ausschließlich PostgreSQL/Npgsql. Für den lokalen Betrieb reicht PostgreSQL via Homebrew: `brew install postgresql@16`, `brew services start postgresql@16`, `createdb praxisflow`. Der Seed ist synthetisch und idempotent. Das Schema wird über `backend/src/PraxisFlow.Infrastructure/Migrations` verwaltet. Die Migration aktiviert `btree_gist` und verwendet eine PostgreSQL-Exclusion-Constraint, damit aktive Termine desselben Arztes auch bei parallelen Buchungen nicht überlappen.

Migration ausführen: `/Users/fd/.dotnet/tools/dotnet-ef database update --project backend/src/PraxisFlow.Infrastructure --startup-project backend/src/PraxisFlow.Api`.
