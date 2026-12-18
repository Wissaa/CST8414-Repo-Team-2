# CST8414 backend (Room schema)
Run from this directory. Configure the MySQL connection string in user secrets, then:
- `dotnet run -- --DatabaseProvider=MySQL`
- `dotnet run -- --DatabaseProvider=SQLite`
- `dotnet run -- --SyncMode=check`
- `dotnet run -- --SyncMode=apply`
See README-DETAILS.md and README-Sync.md for endpoint and synchronization details.
