# Room-compatible backend

The four API resources match the cloud schema in the Android team's creating.sql:
suites, tasks, issues and inventory_items. Both MySQL and SQLite use the same
logical schema (except Android's local-only syncStatus, which is not a cloud field).

## Configuration
From backend/, configure ConnectionStrings:HousekeepingDB through user secrets.
Use the actual host, port, user, password, database=housekeeping and the cloud
provider's required TLS configuration. Do not commit credentials.

Use the fresh default SQLite database housekeeping-room.db, or set
ConnectionStrings:LocalDB to a dedicated SQLite file with Foreign Keys=True.
Do not reuse the previous housekeeping.db. The cloud schema must already exist.
SQLite schema initialization does not seed any demo data; initial sync pulls it.

## API
All four resources support GET list, POST create, GET by primary key, PUT and DELETE.
POST returns 201, PUT/DELETE return 204 on success. IDs must match on PUT.
| Resource | List/create | Single record |
| --- | --- | --- |
| Suites | /api/suites | /api/suites/{id} |
| Tasks | /api/tasks | /api/tasks/{suiteId}/{id} |
| Issues | /api/issues | /api/issues/{suiteId}/{id} |
| Inventory | /api/inventory (alias /api/inventory-items) | /api/inventory/{suiteId}/{name} |

GET tasks/issues/inventory accepts an optional ?suiteId= filter. Keys are
client-supplied strings; URL-encode route segments (avoid slashes in IDs).
Create suites before creating child records. Deleting a suite cascades to children.
Requests and responses use the field names in creating.sql. Booleans are JSON
true/false; dates are YYYY-MM-DD; createdAt, completedAt and updatedAt are Unix
milliseconds. The backend supplies a current updatedAt if omitted on suite writes.
See tests/scripts/ for example JSON payloads. Child GET responses are flat lists;
assemble the aggregate on the Android side. No pre-existing HTTP client was found
in SuiteRepository.kt on the source branch.

## Development only
The existing API is unauthenticated, with permissive CORS; do not expose it
publicly without adding access controls. Use disposable databases for testing.
The manual sync is documented in README-Sync.md.
