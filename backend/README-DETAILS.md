# Backend

This is the C# ASP.NET Core REST API backend for the CST8414 Team 2 project. It provides access to the housekeeping database and serves as the data layer for the frontend application.

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- MySQL
- MySqlConnector
- OpenAPI

## Prerequisites

- .NET 10 SDK
- Access to the project's MySQL database

## Database Configuration

The backend requires a connection string named `HousekeepingDB`.

Configure the connection string using .NET User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:HousekeepingDB" "Server=HOST;Port=3306;Database=DATABASE;User ID=USERNAME;Password=PASSWORD;"
```

Replace the placeholders with the appropriate database credentials.

Do not commit database credentials to the repository.

## Building and Running

Run the following commands from the backend directory.

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Run the backend:

```bash
dotnet run
```

By default, the backend is available at:

- HTTP: `http://localhost:5209`
- HTTPS: `https://localhost:7029` (using the HTTPS launch profile)

## API Endpoints

All business endpoints currently support GET requests and return JSON responses.

| Endpoint | Description |
|---|---|
| `/` | Backend availability check |
| `/api/health` | Database connectivity check |
| `/api/properties` | Retrieve all properties |
| `/api/properties/{id}` | Retrieve a specific property |
| `/api/properties/{id}/suites` | Retrieve suites belonging to a property |
| `/api/suites` | Retrieve all suites |
| `/api/assignments` | Retrieve housekeeping assignments |
| `/api/assignments/{id}` | Retrieve a specific assignment |
| `/api/cases` | Retrieve service cases |
| `/api/cases/{id}` | Retrieve a specific service case |
| `/api/inventory` | Retrieve inventory products |
| `/api/inventory/{id}` | Retrieve a specific inventory product |
| `/api/amenities` | Retrieve all amenities |
| `/api/amenities/{id}` | Retrieve a specific amenity |
| `/api/lookups` | Retrieve lookup values |
| `/api/lookups/{id}` | Retrieve a specific lookup value |

## Filtering

Some endpoints support optional query parameters.

| Endpoint | Supported parameters |
|---|---|
| `/api/assignments` | `housekeeperId`, `suiteId` |
| `/api/cases` | `propertyId`, `suiteId`, `caseStatusId` |
| `/api/inventory` | `propertyId`, `suiteId` |
| `/api/lookups` | `type` |

Example requests:

```http
GET /api/assignments?housekeeperId=1
GET /api/cases?propertyId=2
GET /api/inventory?suiteId=3
GET /api/properties/1/suites
```

Multiple filters can be combined using `&`.

## Frontend Integration

The frontend can communicate with the backend using standard HTTP requests.

Example using JavaScript:

```javascript
const API_URL = "http://localhost:5209";

async function getProperties() {
    const response = await fetch(`${API_URL}/api/properties`);

    if (!response.ok) {
        throw new Error("Failed to retrieve properties");
    }

    return await response.json();
}
```

CORS is enabled for cross-origin frontend development.

Collection endpoints return JSON arrays, while individual record endpoints return JSON objects. If an individual record does not exist, the API returns HTTP 404.

## API Documentation

OpenAPI documentation is available when running in development mode:

`http://localhost:5209/openapi/v1.json`

## Project Structure

```text
Backend/
├── Controllers/
├── Data/
│   └── DatabaseService.cs
├── Properties/
├── Program.cs
├── appsettings.json
└── CST8414.Backend.csproj
```

- **Controllers:** Define API endpoints and database queries.
- **Data:** Handles database connectivity.
- **Program.cs:** Configures the application and HTTP middleware.
- **appsettings.json:** Contains application configuration.

## Current Limitations

- Business endpoints are currently read-only.
- Authentication and authorization are not yet implemented.
- Database access requires valid connection credentials.

## Author

Backend developed using ASP.NET Core by Michael Abourjeili (041114833).