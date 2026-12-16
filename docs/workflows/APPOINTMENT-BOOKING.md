# Appointment booking workflow

1. The Vue form selects synthetic patient, doctor, date, time, duration and reason.
2. `toAppointmentPayload` converts the Berlin-local form slot to a UTC instant.
3. `POST /api/appointments` is authenticated and enters `PracticeService`.
4. FluentValidation checks the command; the service checks future time, patient existence and 08:00–18:00 `Europe/Berlin` business hours.
5. PostgreSQL checks overlap and the `EX_Appointments_DoctorTime` GiST exclusion index protects concurrent active inserts.
6. The successful write records `ActivityLog`, then the API broadcasts `appointmentChanged` via SignalR.
7. Connected dashboards reload; a failed broadcast is logged without undoing persistence.

Validation failures map to 400, conflicts/domain failures to 409, and missing patients/appointments to 404. The seed data and all test data are synthetic.
