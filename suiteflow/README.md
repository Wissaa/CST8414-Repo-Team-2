# SuiteFlow console (Administrator and Leadership)

Static front end with no runtime dependencies and no build step. Node 20+ is only needed to serve it and run tests.

## Run locally

Start the ASP.NET Core backend from the repository root:

```powershell
dotnet run --project .\backend\CST8414.Backend.csproj
```

Start the frontend in a second terminal:

```powershell
cd .\suiteflow
node server.mjs
```

Open `http://localhost:5173`. The sign-in screen defaults to the live backend at `http://localhost:5209`.

Development-only accounts (created only when the AppUsers table is empty):

- Administrator: `admin@demo.com` / `1234`
- Leadership: `leader@demo.com` / `1234`

Change these passwords before using the application outside local development. The backend seeds these accounts only in the Development environment.

## Backend connection

The browser calls the ASP.NET API under `/api/v1`. JWTs are held in memory and sent as Bearer tokens. The API enforces Administrator and Leadership access on the server. CORS is restricted to `http://localhost:5173`.

Connected console endpoints:

- `POST /api/v1/auth/login`
- `POST /api/v1/auth/change-password`
- `POST /api/v1/auth/invite`
- `GET /api/v1/suites`
- `GET /api/v1/cases`
- `GET /api/v1/inventory`
- `GET /api/v1/users` (Administrator)
- `POST /api/v1/users` and `PUT /api/v1/users/{id}` (Administrator)
- `GET /api/v1/templates` (Administrator)
- `POST /api/v1/templates` and `PUT /api/v1/templates/{id}` (Administrator)
- `GET /api/v1/audit-logs` (Administrator)
- `GET /api/v1/sync/status`

The dashboard's simplified console data is stored in `ConsoleSuites`, `ConsoleCases`, `ConsoleInventory`, `ConsoleTemplates`, `ConsoleAudit`, and `ConsoleSync` tables in SQLite. These are console read-model tables; the existing normalized housekeeping tables and their `/api/...` endpoints are retained separately.

A new local database starts with empty suite, case, inventory, template, audit, and sync lists. Add/import operational records before expecting dashboard counts. Staff invitations are recorded as pending, but SMTP/email delivery is not configured. Password recovery is not configured.

## Tests

```powershell
npm test
```

## Project structure

```text
public/
  index.html
  css/
  js/
    app.js       boot, sign-in, navigation, event wiring
    api.js       demo/live API adapter
    data.js      demo-only seed data
    model.js     state, filtering, sorting, derived queues
    views.js     overview and results views
    drawers.js   detail and create/edit forms
    auth-ui.js   account status and credential screens
    config.js    pages, columns, filters and role descriptions
    analytics.js format.js export.js ui.js
  assets/
test/
```
