# Development CRUD integration tests
Run the API against a disposable database, then:
- Bash: `bash tests/scripts/test-crud.sh --dev` (requires curl and jq)
- PowerShell: `./tests/scripts/test-crud.ps1 -Dev`
Set BASE_URL (Bash) or -BaseUrl (PowerShell) to override http://localhost:5209/api.
The tests create a unique suite and child rows, verify updates and delete the fixtures.
