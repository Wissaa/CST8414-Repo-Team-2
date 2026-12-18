# CST8414 Backend

ASP.NET Core 10 Web API with SQLite local-development support, JWT authentication for the SuiteFlow Administrator/Leadership console, and the existing normalized housekeeping endpoints.

## Run from repository root

```powershell
dotnet run --project .\backend\CST8414.Backend.csproj
```

Local HTTP address: `http://localhost:5209`.

The backend applies `Database/SQLiteSchema.sql` at startup. Unless `ConnectionStrings:LocalDB` is configured, the SQLite file is `backend/housekeeping.db`.

## SuiteFlow console

Start the frontend separately:

```powershell
cd .\suiteflow
node server.mjs
```

Open `http://localhost:5173`. The login form defaults to the live backend.

Development-only accounts are created only when `AppUsers` is empty and the ASP.NET environment is `Development`:

| Role | Email | Password |
|---|---|---|
| Administrator | admin@demo.com | 1234 |
| Leadership | leader@demo.com | 1234 |

These credentials and the development JWT signing key must be replaced before deployment. The default JWT key is stored in `appsettings.Development.json` for local use only.

The console API is under `/api/v1` and uses JWT Bearer authentication. CORS allows `http://localhost:5173`. Console endpoints enforce Administrator/Leadership access; Administrator-only endpoints protect user management, templates, and audit history.

### Console endpoints

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/v1/auth/login` | Public |
| POST | `/api/v1/auth/change-password` | Authenticated |
| POST | `/api/v1/auth/invite` | Administrator |
| GET | `/api/v1/suites` | Administrator, Leadership |
| GET | `/api/v1/cases` | Administrator, Leadership |
| GET | `/api/v1/inventory` | Administrator, Leadership |
| GET / POST / PUT | `/api/v1/users` | Administrator |
| GET / POST / PUT | `/api/v1/templates` | Administrator |
| GET | `/api/v1/audit-logs` | Administrator |
| GET | `/api/v1/sync/status` | Administrator, Leadership |
| GET | `/api/v1/health` | Public |

The console's display-oriented data is stored in `ConsoleSuites`, `ConsoleCases`, `ConsoleInventory`, `ConsoleTemplates`, `ConsoleAudit`, and `ConsoleSync`. These are separate console read-model tables. The original normalized housekeeping schema and `/api/...` controllers remain in place.

The supplied SQLite database contains no operational records in its business tables. Consequently, a live dashboard initially displays empty suite/case/inventory/template/audit/sync lists until records are inserted or imported. User invitations are recorded as pending, but SMTP/email delivery is not configured. Password recovery email is not configured.

## Existing operational endpoints

The original `/api/properties`, `/api/suites`, `/api/assignments`, `/api/cases`, `/api/inventory`, `/api/amenities`, and `/api/lookups` controllers are retained. Their SQL was originally designed for the MySQL schema; validate provider compatibility before using their write operations against SQLite.

## Health checks

- `GET /` - backend availability
- `GET /api/health/sqlite` - SQLite table count
- `GET /api/v1/health` - SuiteFlow API status

## Security notes

- Passwords are stored as PBKDF2-SHA256 hashes with per-password random salts.
- JWT access tokens expire after four hours and are kept in frontend memory only.
- Do not deploy the development credentials or JWT key.
- Existing legacy `/api/...` operational controllers have not been retrofitted with JWT authorization in this integration.
