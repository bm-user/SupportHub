# SupportHub API

Support ticket management API for customers, agents, tickets, and comments.

## Local Testing - Connection String Setup

To run and test the solution locally, update the database connection string:

### 1. Open the configuration file

Navigate to: **`SupportHub.Api/appsettings.json`**

### 2. Locate the DatabaseOptions section

```json
"DatabaseOptions": {
  "ConnectionString": "YOUR_CONNECTION_STRING_HERE",
  "MaxRetryCount": 3
}
```

### 3. Replace the ConnectionString with your SQL Server connection string

**Option A - LocalDB (default):**
```
Server=(localdb)\MSSQLLocalDB;Database=SupportHubDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

**Option B - SQL Server with credentials:**
```
Server=localhost;Database=SupportHubDb;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true
```

**Option C - Named instance:**
```
Server=localhost\SQLEXPRESS;Database=SupportHubDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

### 4. Apply migrations and run the API

```bash
# Apply database migrations
dotnet ef database update --project SupportHub.Infrastructure.Persistence --startup-project SupportHub.Api

# Run the API
dotnet run --project SupportHub.Api
```

### 5. Base URL for Postman

After starting the API, check the console output for the listening URL. Typically:
- **HTTPS:** `https://localhost:7XXXX`
- **HTTP:** `http://localhost:5XXXX`

Use this as the base URL in your Postman collection (e.g., `https://localhost:7XXX/api/v1`).

---

## API Response Codes

| Scenario | Status Code |
|---------|-------------|
| Created (POST) | 201 Created + Location header |
| Not found | 404 Not Found |
| Validation error | 400 Bad Request |
| Unique constraint (e.g., duplicate email) | 409 Conflict |
| Delete success | 204 No Content |

---

## Project Structure

- **SupportHub.Domain** - Entities and enums
- **SupportHub.Application** - Services, DTOs, repository interfaces
- **SupportHub.Infrastructure.Persistence** - EF Core, repositories
- **SupportHub.Api** - Web API controllers
