# Inventory Management System (IMS) - System Documentation

## 1. Overview

IMS is a desktop inventory management system with a WinForms client and an ASP.NET Core Web API backend.

It manages:
- Users (register/login, role-based access)
- Products (code, name, category, unit, supplier, buying/selling price, quantity, minimum stock)
- Categories
- Suppliers
- Stock movements (Stock In / Stock Out)
- Transaction history and reports

Data is stored in SQL Server using Entity Framework Core.

## 2. Solution Architecture

| Project | Type | Responsibility |
|---|---|---|
| `IMS.Desktop` | WinForms (`net10.0-windows`) | UI, user interaction, API calls |
| `IMS.API` | ASP.NET Core Web API (`net10.0`) | Auth, validation, business rules, endpoints |
| `IMS.Data` | Class library (`net10.0`) | EF Core entities, `AppDbContext`, migrations |

### Runtime flow

```text
IMS.Desktop (WinForms)
    -> ApiClient (HTTP + JWT)
        -> IMS.API (Controllers/Services)
            -> IMS.Data (EF Core / SQL Server)
```

## 3. Main Components

### 3.1 Desktop (`IMS.Desktop`)

- `Program.cs` - starts `LoginForm`.
- `Forms/MainForm.cs` - contains `LoginForm` (file name is a legacy quirk).
- `Forms/RegisterForm.cs` - registers a user via API.
- `Forms/DashboardForm.cs` - shell window; loads dashboard summary and hosts module pages.
- `Forms/ProductsForm.cs` - product CRUD (API-backed).
- `Forms/CatagoriesForm.cs` - category CRUD (API-backed; file name spelling is legacy).
- `Forms/SuppliersForm.cs` - supplier CRUD (API-backed).
- `Forms/StockInForm.cs` - records stock-in via API (supplier + buying price).
- `Forms/StockOutForm.cs` - records stock-out via API.
- `Forms/TransactionsForm.cs` - transaction history via API.
- `Forms/ReportsForm.cs` - report views built from API data.
- `Services/ApiClient.cs` - HTTP calls, JWT token attachment, API error handling.
- `Services/ApiErrorDialog.cs` - common API error messages.
- `Models/*Dto.cs` - desktop DTOs matching API contracts.

The desktop app no longer uses local in-memory storage.

### 3.2 API (`IMS.API`)

- `Controllers/AuthController.cs` - register/login/current user.
- `Controllers/ProductsController.cs` - product CRUD.
- `Controllers/CategoriesController.cs` - category CRUD.
- `Controllers/SuppliersController.cs` - supplier CRUD.
- `Controllers/TransactionsController.cs` - stock-in, stock-out, transaction history.
- `Services/AuthService.cs` - password hashing, JWT creation, login/register logic.
- `Services/StockTransactionService.cs` - stock movement business rules.
- `DTOs/` - request/response contracts.

### 3.3 Data (`IMS.Data`)

- `Entities/` - `User`, `Category`, `Supplier`, `Product`, `StockTransaction`
- `Context/AppDbContext.cs` - EF Core model/configuration
- `Migrations/` - database schema migrations

## 4. Data Model (summary)

### User
- `Id`, `Username`, `FullName`, `PasswordHash`, `Role`, `IsActive`

### Category
- `Id`, `Name`, `IsActive`

### Supplier
- `Id`, `SupplierCode`, `SupplierName`, `Phone`, `Email`, `Address`, `IsActive`

### Product
- `Id`, `ProductCode`, `ProductName`, `CategoryId`, `SupplierId?`
- `Unit`, `PurchaseCost`, `SellingPrice`, `Quantity`, `MinimumStock`, `IsActive`

### StockTransaction
- `Id`, `ProductId`, `SupplierId?`, `TransactionType`
- `Quantity`, `UnitPriceOrCost`, `Profit`, `Notes`
- `TransactionDate`, `CreatedByUserId?`

Relationships:
- Category 1 -> many Products
- Supplier 1 -> many Products (optional)
- Product 1 -> many StockTransactions
- User 1 -> many StockTransactions (optional creator link)

## 5. Key Business Rules

### Authentication / Roles
- Public registration is allowed.
- Newly registered users are assigned the `Employee` role.
- Admin users are inserted manually into the database.
- Admin-only API actions:
  - delete product
  - delete category
  - change buying/selling price when updating a product

### Products
- Product code is required and unique.
- Category, unit, supplier, and product name are required.
- Quantity/minimum stock/prices cannot be negative.
- Employees can add products with initial buying/selling prices.
- Employees cannot change buying/selling prices on update (UI + API enforced).

### Categories / Suppliers
- Category name is required and unique.
- Category cannot be deleted if assigned to a product.
- Supplier code is required and unique.
- Supplier cannot be deleted if assigned to a product.

### Stock Movements
- Stock In:
  - requires product and supplier
  - quantity must be > 0
  - buying price can be entered; if provided, product `PurchaseCost` is updated
  - no selling price input on Stock In
- Stock Out:
  - requires product
  - quantity must be > 0 and cannot exceed available stock
  - profit is calculated as `(selling price - purchase cost) * quantity`

## 6. API Endpoints (main)

### Auth
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/me`

### Categories
- `GET /api/categories`
- `POST /api/categories`
- `PUT /api/categories/{id}`
- `DELETE /api/categories/{id}` (Admin)

### Suppliers
- `GET /api/suppliers`
- `POST /api/suppliers`
- `PUT /api/suppliers/{id}`
- `DELETE /api/suppliers/{id}`

### Products
- `GET /api/products`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}` (Admin)

### Transactions
- `POST /api/transactions/stock-in`
- `POST /api/transactions/stock-out`
- `GET /api/transactions`

## 7. Configuration

### API (`IMS.API/appsettings.Local.json`, not committed)
- `ConnectionStrings:DefaultConnection`
- `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpireMinutes`

### Desktop (`IMS.Desktop/appsettings.json`)
- `ApiSettings:BaseUrl` (default `https://localhost:7072/`)

## 8. Build and Run

```powershell
dotnet build IMS.sln
dotnet run --project IMS.API
dotnet run --project IMS.Desktop
```

Apply migrations before first run:

```powershell
dotnet ef database update --project IMS.Data --startup-project IMS.API
```

## 9. Notes / Current Limitations

- Admin account is not auto-created; insert admin manually in the database.
- No token refresh/expiry handling in the desktop client (re-login required when token expires).
- Some legacy file names remain (`MainForm.cs` contains `LoginForm`, `CatagoriesForm` spelling).
- `bin/`, `obj/`, and `appsettings.Local.json` are local/dev artifacts and should not be committed.
