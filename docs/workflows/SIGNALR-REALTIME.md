# SignalR realtime

The Vue app builds a SignalR connection to `/hubs/updates` using the JWT access-token factory. After appointment persistence, `PracticeController` sends `appointmentChanged` to all connected clients. Each client reloads dashboard/patient/appointment data through the REST API. The database remains the source of truth; broadcast failure is logged and does not change the successful HTTP result.
