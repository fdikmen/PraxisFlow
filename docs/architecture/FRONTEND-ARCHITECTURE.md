# Frontend architecture

The frontend is a Vue 3/Vite single-page application. The current UI is concentrated in `frontend/src/App.vue`, with appointment validation/payload mapping in `appointmentForm.ts`, a shared Axios client in `api.ts`, and global styling in `style.css`.

The Axios interceptor reads the JWT from `localStorage` and adds an Authorization header. The app loads dashboard, patients, appointments, conversations and integrations after login. The AI view renders conversation history and persisted workflow details. The Integration Hub calls owner-scoped REST endpoints and never receives encrypted configuration values.

SignalR is created in `onMounted` with `/hubs/updates`, uses the JWT access-token factory, and reloads dashboard data when `appointmentChanged` arrives. There is no separate frontend state-management store or router currently used for these flows; section navigation is local component state.
