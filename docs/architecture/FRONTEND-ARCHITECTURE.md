# Frontend

Das Frontend ist eine Vue-3/Vite-Single-Page-App mit strict TypeScript.

- `App.vue` enthält die aktuelle Navigation und die Ansichten.
- `api.ts` enthält den Axios-Client.
- `appointmentForm.ts` wandelt lokale Zeit und Dauer in den API-Request um.
- `style.css` enthält das gemeinsame Layout.

Nach dem Login lädt die App Dashboard, Patienten, Termine, Gespräche und Integrationen. SignalR lädt die Daten nach einem Termin-Update neu.

Die App verwendet derzeit keinen separaten Router und keinen globalen Store. Die Navigation liegt bewusst in der kompakten Demo-Komponente.
