# SQLite–MySQL Synchronization

The CST8414 backend supports local SQLite storage and bidirectional synchronization with a MySQL/MariaDB database. The backend can continue serving its CRUD endpoints using SQLite when MySQL is unavailable, then synchronize changes once the remote database becomes reachable again.

## Prerequisites

- .NET 10 SDK and ASP.NET Core runtime.
- A reachable MySQL/MariaDB database initialized with the project's MySQL schema.
- A valid `ConnectionStrings:HousekeepingDB` connection string in the backend configuration (for example, .NET user secrets). Do not commit credentials.
- The project's `Database/SQLiteSchema.sql` file. The backend initializes its local SQLite database at startup.

Run the following commands from the `backend/` directory.

## Selecting the database provider

MySQL is the default provider. SQLite can be selected explicitly without changing the controllers.

**Linux / macOS (Bash):**

```bash
DatabaseProvider=MySQL dotnet run
DatabaseProvider=SQLite dotnet run
```

**Windows (PowerShell):**

```powershell
$env:DatabaseProvider = "MySQL"
dotnet run
# Stop the server with Ctrl+C before switching.
$env:DatabaseProvider = "SQLite"
dotnet run
```

Alternatively, on either platform:

```bash
dotnet run -- --DatabaseProvider=SQLite
```

The API uses the selected provider for CRUD requests. The explicit MySQL and SQLite health endpoints are available at `/api/health` and `/api/health/sqlite`, respectively.

## Running synchronization

Stop the API and other writers before synchronizing. Both databases must be accessible. Use a development database and back up existing data before applying changes.

```bash
# Preview differences without applying changes.
dotnet run -- --SyncMode=check

# Synchronize changes and save the common baseline.
dotnet run -- --SyncMode=apply

# Verify that the databases now match.
dotnet run -- --SyncMode=check
```

These commands work on Linux and Windows. Sync mode runs as a command-line operation and exits instead of starting the HTTP server. It connects to both databases regardless of the selected API provider.

A successful verification after synchronizing three records looks like this:

```json
{
  "Applied": false,
  "IdenticalBeforeSync": true,
  "Unchanged": 3,
  "Pulls": 0,
  "Pushes": 0,
  "LocalDeletes": 0,
  "RemoteDeletes": 0,
  "Conflicts": []
}
```

| Field | Meaning |
| --- | --- |
| Applied | Whether the synchronization changes and baseline were committed. False in check mode. |
| IdenticalBeforeSync | Whether the scoped records matched before this invocation. |
| Unchanged | Number of matching entries in the comparison. |
| Pulls | Records to insert or update in SQLite from MySQL. |
| Pushes | Records to insert or update in MySQL from SQLite. |
| LocalDeletes | Records to delete from SQLite. |
| RemoteDeletes | Records to delete from MySQL. |
| Conflicts | Table names and record IDs requiring manual resolution. |

The desired final check has `IdenticalBeforeSync: true`, zero pending changes and an empty conflict list. An apply run can correctly report `IdenticalBeforeSync: false` even when it successfully synchronizes the databases.

## Offline demonstration

1. With MySQL reachable, run check, apply and check to establish a common baseline.
2. Stop the backend. Disconnect it from the remote database, or stop **your own local** MariaDB development service (on Arch Linux, `sudo systemctl stop mariadb`).
3. Start the backend with `dotnet run -- --DatabaseProvider=SQLite`.
4. Read existing records using `GET /api/amenities` and create a new synthetic record using `POST /api/amenities` (example below).
5. Stop the backend and restore MySQL connectivity. For the local Arch Linux test instance, use `sudo systemctl start mariadb`.
6. Run sync in check mode. A single new amenity should result in `Pushes: 1`, assuming no other changes or conflicts.
7. Run apply mode, then check again. The databases should match.
8. Start the backend with `dotnet run -- --DatabaseProvider=MySQL` and retrieve the new record using its ID.

To demonstrate the reverse direction, create a different test record using the MySQL provider, then run check/apply/check. The new record should be pulled into SQLite.

### Example amenity

Send the following JSON to `POST http://localhost:5209/api/amenities` with the `Content-Type: application/json` header (use the port printed by your backend if different):

```json
{
  "ownerId": 1,
  "userId": 1,
  "name": "Offline Sync Test",
  "status": true,
  "type": 1,
  "level": 1,
  "agroup": "Test",
  "sortOrder": 999,
  "icon": "test",
  "frName": "Test",
  "website": false,
  "sellSheet": false,
  "email": false,
  "filterable": false,
  "editOrder": 1,
  "deprecated": false,
  "options": "{}"
}
```

Use valid development owner/user IDs. Expect HTTP 201 Created; keep the record until synchronization is complete. The existing CRUD test scripts clean up their own records and are not a substitute for this offline sync demonstration.

## How synchronization works

The implementation is located in `Data/DatabaseSyncService.cs`.

- Records are matched by primary key and compared using SHA-256 hashes of their normalized column values.
- SQLite stores hashes from the last successful sync in `__SyncBaseline` and the associated MySQL target in `__SyncTarget`.
- Initial synchronization merges records present on only one side. Later synchronizations compare both current versions with the saved baseline to determine the direction of changes.
- Inserts, updates and deletions are supported. If both sides changed the same record differently, the sync reports a conflict instead of silently overwriting either version.
- Before committing, the service rereads both databases to verify that the synchronized records match.

### Synchronized tables

| API resource | Database tables |
| --- | --- |
| Amenities | Amenity |
| Inventory | InventoryProduct |
| Suites | Suite |
| Assignments | ActivityBase, ActivityHouseKeeping |
| Properties | Property |
| Cases | ServiceCase |
| Lookups | LookupValue |

Synchronization covers these eight tables, not every table in the database schema.

## Conflict handling and limitations

- Conflicts prevent the entire batch from being applied. Check the reported table and ID, reconcile the records manually, then run apply and check again. Independently created records with the same ID may conflict; IDs are not automatically remapped.
- Provider switching and sync are manual. There is no automatic failover or background synchronization.
- Offline functionality is backend-side: the client must still be able to reach the ASP.NET backend.
- MySQL must use InnoDB for the synchronized tables, and both schemas must have compatible columns and primary keys.
- The service uses separate transactions on MySQL and SQLite, committing MySQL first. It is not a distributed atomic transaction. If a commit fails or its outcome is uncertain, stop other writes and run check before attempting recovery.
- A baseline belongs to a particular MySQL host, port and database. Use a separate SQLite database when switching to another target. Do not reuse a stale baseline after restoring or recreating either database.
- The implementation scans the scoped tables and is intended for a small development/demo database, not concurrent production synchronization.

## Verification

The following were verified on the local development environment with MariaDB:

- SQLite-to-MySQL creation and synchronization.
- MySQL-to-SQLite creation and synchronization.
- Reading and creating records with MariaDB stopped.
- Synchronizing the offline-created record after MariaDB was restarted.
- A final check reporting three matching records, no pending changes and no conflicts.

Update and deletion propagation and conflicting edits are implemented but have not yet been separately verified end-to-end.
