# Inventory Management System (IMS) — Phase 2 Database Schema

This document describes the relational SQL Server database schema for **Phase 2** (`IMS.Data`), defined in [AppDbContext.cs](IMS.Data/Context/AppDbContext.cs) and created by the initial EF Core migration ([20261204172624_InitialCreate.cs](IMS.Data/Migrations/20261204172624_InitialCreate.cs)).

---

## 1. Entity-Relationship Diagram (ERD)

```mermaid
erDiagram
    Categories ||--o{ Products : "categorizes (CategoryId)"
    Suppliers ||--o{ Products : "supplies (SupplierId, optional)"
    Suppliers ||--o{ StockTransactions : "involved in (SupplierId, optional)"
    Products ||--o{ StockTransactions : "tracks movement (ProductId)"
    Users ||--o{ StockTransactions : "recorded by (CreatedByUserId, optional)"

    Categories {
        int Id PK
        nvarchar(100) Name UK
        bit IsActive
    }

    Suppliers {
        int Id PK
        nvarchar(50) SupplierCode UK
        nvarchar(150) SupplierName
        nvarchar(max) Phone
        nvarchar(max) Email
        nvarchar(max) Address
        bit IsActive
    }

    Users {
        int Id PK
        nvarchar(50) Username UK
        nvarchar(100) FullName
        nvarchar(max) PasswordHash
        nvarchar(30) Role
        bit IsActive
    }

    Products {
        int Id PK
        nvarchar(50) ProductCode UK
        nvarchar(150) ProductName
        int CategoryId FK
        int SupplierId FK "NULL"
        nvarchar(30) Unit
        decimal(18,2) PurchaseCost
        decimal(18,2) SellingPrice
        int Quantity
        int MinimumStock
        bit IsActive
    }

    StockTransactions {
        int Id PK
        int ProductId FK
        int SupplierId FK "NULL"
        nvarchar(50) TransactionType
        int Quantity
        decimal(18,2) UnitPriceOrCost
        decimal(18,2) Profit
        nvarchar(max) Notes
        datetime2 TransactionDate
        int CreatedByUserId FK "NULL"
    }
```

---

## 2. Tables & Columns

### 2.1 `Categories`
Stores product categories.

| Column | SQL Type | Nullable | Constraints / Notes |
|---|---|---|---|
| `Id` | `int` | No | **Primary Key** (`IDENTITY(1, 1)`) |
| `Name` | `nvarchar(100)` | No | **Unique Index** (`IX_Categories_Name`) |
| `IsActive` | `bit` | No | Soft-delete flag (default `true`) |

---

### 2.2 `Suppliers`
Stores supplier contact records.

| Column | SQL Type | Nullable | Constraints / Notes |
|---|---|---|---|
| `Id` | `int` | No | **Primary Key** (`IDENTITY(1, 1)`) |
| `SupplierCode` | `nvarchar(50)` | No | **Unique Index** (`IX_Suppliers_SupplierCode`) |
| `SupplierName` | `nvarchar(150)` | No | Required |
| `Phone` | `nvarchar(max)` | No | Contact phone (default `""`) |
| `Email` | `nvarchar(max)` | No | Contact email (default `""`) |
| `Address` | `nvarchar(max)` | No | Physical address (default `""`) |
| `IsActive` | `bit` | No | Soft-delete flag (default `true`) |

---

### 2.3 `Users`
Stores system user accounts for authentication and role-based access (`Admin`, `Employee`).

| Column | SQL Type | Nullable | Constraints / Notes |
|---|---|---|---|
| `Id` | `int` | No | **Primary Key** (`IDENTITY(1, 1)`) |
| `Username` | `nvarchar(50)` | No | **Unique Index** (`IX_Users_Username`) |
| `FullName` | `nvarchar(100)` | No | Display name |
| `PasswordHash` | `nvarchar(max)` | No | Hashed password (never plain text) |
| `Role` | `nvarchar(30)` | No | User role (default `"Employee"`) |
| `IsActive` | `bit` | No | Account active flag (default `true`) |

---

### 2.4 `Products`
Stores inventory items, pricing, stock on hand, and reorder thresholds.

| Column | SQL Type | Nullable | Constraints / Notes |
|---|---|---|---|
| `Id` | `int` | No | **Primary Key** (`IDENTITY(1, 1)`) |
| `ProductCode` | `nvarchar(50)` | No | **Unique Index** (`IX_Products_ProductCode`) |
| `ProductName` | `nvarchar(150)` | No | Required |
| `CategoryId` | `int` | No | **Foreign Key** → `Categories(Id)` (`ON DELETE RESTRICT`) |
| `SupplierId` | `int` | Yes | **Foreign Key** → `Suppliers(Id)` (`ON DELETE RESTRICT`, optional default supplier) |
| `Unit` | `nvarchar(30)` | No | Unit of measure (e.g., `pcs`, `kg`, `box`) |
| `PurchaseCost` | `decimal(18,2)` | No | Check constraint: `[PurchaseCost] >= 0` |
| `SellingPrice` | `decimal(18,2)` | No | Check constraint: `[SellingPrice] >= 0` |
| `Quantity` | `int` | No | Check constraint: `[Quantity] >= 0` |
| `MinimumStock` | `int` | No | Check constraint: `[MinimumStock] >= 0` |
| `IsActive` | `bit` | No | Soft-delete flag (default `true`) |

---

### 2.5 `StockTransactions`
Stores every stock movement (`Opening Balance`, `Stock In`, `Stock Out`, `Adjustment`).

| Column | SQL Type | Nullable | Constraints / Notes |
|---|---|---|---|
| `Id` | `int` | No | **Primary Key** (`IDENTITY(1, 1)`) |
| `ProductId` | `int` | No | **Foreign Key** → `Products(Id)` (`ON DELETE RESTRICT`) |
| `SupplierId` | `int` | Yes | **Foreign Key** → `Suppliers(Id)` (`ON DELETE RESTRICT`, used on Stock In) |
| `TransactionType` | `nvarchar(50)` | No | Movement type (`"Stock In"`, `"Stock Out"`, `"Adjustment"`, etc.) |
| `Quantity` | `int` | No | Units moved |
| `UnitPriceOrCost` | `decimal(18,2)` | No | Unit purchase cost or selling price at transaction time |
| `Profit` | `decimal(18,2)` | No | Profit captured on Stock Out |
| `Notes` | `nvarchar(max)` | No | Notes or adjustment reason (default `""`) |
| `TransactionDate` | `datetime2` | No | UTC timestamp of transaction |
| `CreatedByUserId` | `int` | Yes | **Foreign Key** → `Users(Id)` (`ON DELETE RESTRICT`, optional user reference) |

---

## 3. Foreign Keys & Relationship Summary

| Foreign Key Constraint | Child Table (`Column`) | Parent Table (`Column`) | Cardinality | Delete Behavior |
|---|---|---|---|---|
| `FK_Products_Categories_CategoryId` | `Products (CategoryId)` | `Categories (Id)` | Many-to-One (required) | `Restrict` |
| `FK_Products_Suppliers_SupplierId` | `Products (SupplierId)` | `Suppliers (Id)` | Many-to-One (optional) | `Restrict` |
| `FK_StockTransactions_Products_ProductId` | `StockTransactions (ProductId)` | `Products (Id)` | Many-to-One (required) | `Restrict` |
| `FK_StockTransactions_Suppliers_SupplierId` | `StockTransactions (SupplierId)` | `Suppliers (Id)` | Many-to-One (optional) | `Restrict` |
| `FK_StockTransactions_Users_CreatedByUserId` | `StockTransactions (CreatedByUserId)` | `Users (Id)` | Many-to-One (optional) | `Restrict` |

### Why `DeleteBehavior.Restrict` Everywhere?
- Prevents accidentally deleting a **Category** that has products, a **Product** with transaction history, or a **Supplier**/**User** referenced by existing records.
- Uses `IsActive = false` (soft delete) instead of physical deletion when records have history.
- Avoids SQL Server multiple-cascade-path errors (`1785`) when running `Update-Database`.

---

## 4. Database Constraints & Indexes Summary

### Unique Indexes
- `IX_Categories_Name` on `Categories(Name)`
- `IX_Suppliers_SupplierCode` on `Suppliers(SupplierCode)`
- `IX_Products_ProductCode` on `Products(ProductCode)`
- `IX_Users_Username` on `Users(Username)`

### Check Constraints (on `Products`)
- `CK_Product_Quantity_NonNegative`: `[Quantity] >= 0`
- `CK_Product_PurchaseCost_NonNegative`: `[PurchaseCost] >= 0`
- `CK_Product_SellingPrice_NonNegative`: `[SellingPrice] >= 0`
- `CK_Product_MinimumStock_NonNegative`: `[MinimumStock] >= 0`
