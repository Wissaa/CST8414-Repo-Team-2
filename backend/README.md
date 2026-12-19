# CST8414 backend (Room schema)
Run from this directory. Configure the MySQL connection string in user secrets:
```
export USER=<your db user>
export PASSWORD=<your db password>
export SERVER=<db remote url>
dotnet user-secrets set "ConnectionStrings:HousekeepingDB"   "Server=$SERVER;Port=3306;Database=housekeeping;User ID=$USER;Password=$PASSWORD;SslMode=Required;"
```
Then:
- `dotnet run -- --DatabaseProvider=MySQL`
- `dotnet run -- --DatabaseProvider=SQLite`
- `dotnet run -- --SyncMode=check`
- `dotnet run -- --SyncMode=apply`

See README-DETAILS.md and README-Sync.md for endpoint and synchronization details.
