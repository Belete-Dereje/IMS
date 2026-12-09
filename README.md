# Inventory Management System (IMS)

A Windows desktop inventory management system built with C# WinForms and an ASP.NET Core Web API backend.

## What it does

- User registration and login (JWT-based authentication)
- Product management (code, name, category, unit, supplier, buying/selling price, quantity, minimum stock)
- Category and supplier management
- Stock In (receive stock, select supplier, update buying price)
- Stock Out (issue/sell stock, records profit)
- Transaction history and reports (stock status, low stock, stock in/out history)
- Dashboard summary (totals, today''s transactions, low-stock items)

## Architecture

The solution has 3 projects:

- `IMS.Desktop` - WinForms client (`net10.0-windows`). Calls the API via `HttpClient`.
- `IMS.API` - ASP.NET Core Web API (`net10.0`). Handles business rules, auth, and data access.
- `IMS.Data` - EF Core data layer (`net10.0`) with entities, `AppDbContext`, and migrations.

Data is stored in SQL Server through Entity Framework Core (not in-memory).

## Tech Stack

- C# / .NET 10
- Windows Forms (desktop UI)
- ASP.NET Core Web API + JWT Bearer authentication
- Entity Framework Core + SQL Server
- Swagger/OpenAPI (development)

## Project Structure

```text
IMS.sln
IMS.API/        API controllers, DTOs, services, auth, Program.cs
IMS.Data/       Entities, DbContext, migrations
IMS.Desktop/    WinForms screens, ApiClient, DTO models, appsettings.json
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server (local instance, e.g. `localhost\SQLEXPRESS`)

### 1. Configure the API

Create `IMS.API/appsettings.Local.json` (this file is ignored by git). You can copy from `IMS.API/appsettings.Local.example.json` and set your values:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=IMSDB;Integrated Security=True;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "REPLACE_WITH_A_LONG_SECRET_KEY_AT_LEAST_32_CHARS",
    "Issuer": "IMS.API",
    "Audience": "IMS.Clients",
    "ExpireMinutes": 120
  }
}
```

### 2. Apply database migrations

```powershell
dotnet ef database update --project IMS.Data --startup-project IMS.API
```

### 3. Run the API

```powershell
dotnet run --project IMS.API
```

### 4. Run the desktop app

Set the API URL in `IMS.Desktop/appsettings.json` if needed (default: `https://localhost:7072/`), then run:

```powershell
dotnet run --project IMS.Desktop
```

## Roles / Access

- Users can register and log in from the desktop app.
- Newly registered accounts are created as `Employee`.
- `Admin` users must be inserted manually into the database.
- Admin-only actions: delete products, delete categories, and change buying/selling prices when updating a product.
- Employees can add products (including initial prices), but cannot change buying/selling prices later.
- Stock In allows entering/updating buying price; selling price is managed on the Product screen.

## Notes

- `appsettings.Local.json` and local build outputs (`bin/`, `obj/`) are ignored by git.
- For technical details, see [SYSTEM_DOCUMENTATION.md](SYSTEM_DOCUMENTATION.md).
