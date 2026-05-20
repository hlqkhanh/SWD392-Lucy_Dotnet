# LUCY Identity Service (.NET)

User & Payment service foundation for LUCY. Current scope covers week 1-2 Identity:

- Register/Login.
- Password hashing with PBKDF2-SHA256.
- HMAC JWT access tokens.
- Roles: `Lucy`, `Pro`, `Super`.
- Anonymous persona field for LUCY users.
- Protected profile endpoint and sample role-protected mentor endpoint.

## Run

```powershell
cd SWD-Lucy_Dotnet\Lucy.Identity.Api
dotnet run
```

Default HTTP URL: `http://localhost:5095`.

## API

### Register

`POST /api/auth/register`

```json
{
  "email": "mentor@lucy.local",
  "password": "Password123",
  "displayName": "Lucy Mentor",
  "role": "Pro",
  "avatarPersona": "calm-blue"
}
```

### Login

`POST /api/auth/login`

```json
{
  "email": "mentor@lucy.local",
  "password": "Password123"
}
```

### Current User

`GET /api/auth/me`

Header:

```text
Authorization: Bearer <accessToken>
```

## Local Storage

Users are stored in `Lucy.Identity.Api/App_Data/users.json` so the service can build and run without NuGet packages or a separate .NET database during infrastructure setup.

Before production, replace `Jwt:SigningKey` in `appsettings.json` with an environment-specific secret and move the repository implementation to the selected database.
