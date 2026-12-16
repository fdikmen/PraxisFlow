# Authentication and authorization

`POST /api/auth/login` validates the synthetic demo credential and issues an eight-hour HMAC-SHA256 JWT with name and Admin role claims. Protected controllers use `[Authorize]`. There is no persisted user table or external identity provider in the current repository.

Conversation and Integration Application services apply owner filters using `User.Identity.Name`. This prevents a caller with a valid token from reading another owner’s records. Appointment and patient endpoints are authenticated but currently operate within the single demo practice identity; granular Doctor/Receptionist policies are not implemented. Webhooks are deliberately anonymous and use signature authentication instead.
