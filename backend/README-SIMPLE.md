# CST8414 Backend

ASP.NET Core 10 Web API with SQLite local development support and the original MySQL-backed operational endpoints.

## Run

From the repository root:

```powershell
dotnet run --project .\backend\CST8414.Backend.csproj
```

The local API listens at `http://localhost:5209`. SQLite uses `backend/housekeeping.db` by default. The SQLite schema is applied at startup, and the AppUsers console columns are migrated if needed.

## SuiteFlow console integration

The Administrator/Leadership web console at `http://localhost:5173` uses `/api/v1` endpoints and JWT authentication. Start it separately with:

```powershell
cd .\suiteflow
node server.mjs
```

Development-only seed credentials (created only if AppUsers is empty):

- `admin@demo.com` / `1234` (Administrator)
- `leader@demo.com` / `1234` (Leadership)

Change these credentials and replace the development JWT key before deployment. Invitations are marked pending but email delivery is not configured. Password recovery is not configured.

## Health checks

- `GET /` - backend availability
- `GET /api/health/sqlite` - SQLite table count
- `GET /api/v1/health` - SuiteFlow API status

## Existing operational endpoints

The existing `/api/properties`, `/api/suites`, `/api/assignments`, `/api/cases`, `/api/inventory`, `/api/amenities`, and `/api/lookups` endpoints remain available. The new console endpoints use separate `Console*` read-model tables so the existing normalized schema is not silently reinterpreted.
