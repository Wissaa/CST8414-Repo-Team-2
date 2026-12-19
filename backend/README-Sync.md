# Room schema SQLite–MySQL synchronization

Supports the four cloud tables: suites (id), tasks (suiteId,id), issues
(suiteId,id) and inventory_items (suiteId,name). The backend uses a dedicated
housekeeping-room.db SQLite file by default. Never point it at the old schema.

With the API stopped and both databases accessible, from backend/ (Linux or Windows):

```bash
dotnet run -- --SyncMode=check
dotnet run -- --SyncMode=apply
dotnet run -- --SyncMode=check
```

Check mode previews changes. Apply mode makes changes and records the common
baseline. A successful final check reports IdenticalBeforeSync=true, no pending
pushes/pulls/deletions and no conflicts. The initial sync pulls existing cloud
records into an empty local database. Use a disposable target first; shared data
should only be synchronized with the team's agreement. Stop other writers.

## Offline demo
1. Run check/apply/check to seed SQLite.
2. Stop the server and disconnect the backend from MySQL.
3. Run `dotnet run -- --DatabaseProvider=SQLite`. Read /api/suites.
4. Create a unique synthetic suite (see tests/scripts for a sample payload).
5. Stop the backend, restore MySQL connectivity, run check/apply/check.
6. Start with `dotnet run -- --DatabaseProvider=MySQL` and read the new suite.

## Comparison rules
All rows are normalized and hashed. Keys are serialized arrays, allowing strings
and composite primary keys without delimiter collisions. The __RoomSyncBaseline
table records the previous common hashes and __RoomSyncTarget binds the baseline
to the MySQL host/port/database. Changes on one side propagate, including deletes.
Conflicting changes block the entire batch. Conflicts identify a table and
a JSON-serialized primary key. A parent deletion conflicting with a child
creation is blocked by checking the merged relationships. Resolve manually.
Insert/update parents before children and delete children before parents.

Both databases use transactions and are reread for consistency before commit.
MySQL commits first; this is not an atomic distributed transaction. If commit
outcome is unclear, stop writes and check again before recovery.
MySQL must use InnoDB. Use consistent case and spelling in IDs and inventory
names (the MySQL server may use case-insensitive collation). Key collisions may
cause a database error and require manual resolution.

Provider switching and synchronization are manual, not automatic. This is
backend-side offline support; it does not itself sync the Android Room database.
Use a separate local SQLite database per MySQL target. This scans all four tables
and is intended for development/demo, not production concurrent workloads.

The earlier integer-key schema was verified live; this replacement requires a
fresh .NET build and live sync/CRUD tests against the new schema.
