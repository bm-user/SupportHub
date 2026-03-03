# Azure Deployment Guide

## Overview

The SupportHub API is configured for Azure deployment with:
- **Automatic migrations** – Schema is applied/updated on app startup
- **Configurable seeding** – Disabled in Production by default (enable via config if needed)
- **Connection string** – Override via Azure App Service configuration

---

## 1. Azure SQL Database

Create an Azure SQL Database and note the connection string. Format:

```
Server=tcp:YOUR-SERVER.database.windows.net,1433;Initial Catalog=SupportHubDb;Persist Security Info=False;User ID=YOUR-USER;Password=YOUR-PASSWORD;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

---

## 2. Azure App Service Configuration

In your App Service → **Configuration** → **Application settings**, add:

| Name | Value |
|------|-------|
| `DatabaseOptions__ConnectionString` | Your Azure SQL connection string |
| `SeedData__Enabled` | `false` (Production) or `true` (to seed demo data) |

> **Note:** Use double underscore `__` for nested JSON keys in Azure.

---

## 3. Connection String (Alternative)

You can also use **Connection strings** in App Service:

1. Go to **Configuration** → **Connection strings**
2. Add a connection string named `DefaultConnection` (or match your config key)
3. Update `PersistenceServiceRegistration` to read from `ConnectionStrings:DefaultConnection` if you prefer this approach

---

## 4. Environment Behavior

| Environment | Migrations | Seed Data |
|-------------|------------|-----------|
| **Development** | Applied on startup | Enabled (if `SeedData:Enabled` = true) |
| **Production** | Applied on startup | Disabled by default |

---

## 5. Enable Seeding in Production (Optional)

To seed demo data on first deploy, set in Azure App Service:

```
SeedData__Enabled = true
```

The seeder is idempotent: it only runs when no customers exist.

---

## 6. Deployment Checklist

- [ ] Create Azure SQL Database
- [ ] Create App Service (or Azure Container Apps)
- [ ] Set `DatabaseOptions__ConnectionString` in App Service configuration
- [ ] Deploy the application
- [ ] Verify migrations run (check logs for any errors)
- [ ] Optionally enable `SeedData__Enabled` for initial demo data
