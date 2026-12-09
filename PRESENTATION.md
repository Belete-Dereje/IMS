# Inventory Management System (IMS)
## Phase 2 Project Presentation

---

## 1. Project Overview
- Desktop-based Inventory Management System for small business operations
- Manages products, suppliers, categories, stock movement, and reports
- Built as a client-server system: WinForms Desktop + ASP.NET Core API + SQL Server

---

## 2. Problem
- Manual inventory tracking causes stock errors, poor visibility, and weak record keeping
- Need a simple system to track stock in/out, product details, and low-stock items

## 3. Objective
- Provide a clear, reliable way to manage inventory records
- Support role-based access and accurate stock transaction history

---

## 4. System Architecture

```text
WinForms Desktop (IMS.Desktop)
        |
        |  HTTP/JSON + JWT
        v
ASP.NET Core Web API (IMS.API)
        |
        |  Entity Framework Core
        v
SQL Server Database (IMS.Data / IMSDB)
```

- Desktop handles UI and user actions
- API handles validation, business rules, and authentication
- Database stores persistent data

---

## 5. Technology Stack
- C# / .NET 10
- Windows Forms (Desktop UI)
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server (SSMS)
- JWT Authentication

---

## 6. Implemented Features (Current Phase)
- User registration and login (JWT)
- Role-based access (Admin / Employee)
- Product management (add, edit, view, delete*)
- Category management (add, edit, view, delete*)
- Supplier management (add, edit, view)
- Stock In: select product/supplier, enter quantity and buying price
- Stock Out: issue/sell product, quantity validation
- Transaction history view
- Reports: stock status, low stock, stock in/out, all transactions
- Dashboard summary (totals, today's transactions, low-stock list)
- Logout

`* Admin-only actions`

---

## 7. Roles and Access Control
- **Employee**
  - Register/login
  - Add/view/edit products, categories, suppliers
  - Record stock in and stock out
  - View transactions, reports, dashboard
- **Admin** (inserted manually in database)
  - All Employee permissions
  - Delete products
  - Delete empty categories
  - Change buying/selling prices during product update

---

## 8. Key Business Rules
- New registered users are assigned `Employee` role
- Product code and supplier code must be unique
- Selling price cannot be less than buying price
- Stock In updates quantity and can update buying price
- Selling price is not changed during Stock In
- Stock Out cannot exceed available quantity
- Profit is calculated on Stock Out:
  - `Profit = (Selling Price - Buying Price) x Quantity`

---

## 9. Main Modules / Screens
- Login / Register
- Dashboard
- Products
- Categories
- Suppliers
- Stock In
- Stock Out
- Transactions
- Reports

---

## 10. Database Entities (Core)
- **User**: Username, FullName, PasswordHash, Role, IsActive
- **Category**: Name
- **Supplier**: SupplierCode, SupplierName, Contact details
- **Product**: Code, Name, Category, Supplier, Unit, PurchaseCost, SellingPrice, Quantity, MinimumStock
- **StockTransaction**: Product, Supplier, Type, Quantity, UnitPriceOrCost, Profit, Date, Notes, CreatedByUser

---

## 11. Current Limitations
- No web interface (desktop client only)
- Admin account is created manually in SQL Server
- No password reset / forgot-password feature
- No token refresh (user logs in again after expiry)
- No advanced reporting export (PDF/Excel)
- No audit log UI

---

## 12. Phase 3 Plan (Next Implementation)
- **Web application part will be implemented** (web frontend for IMS)
- Connect web UI to existing IMS.API
- Web-based login and role-based access
- Web pages for products, categories, suppliers, stock, and reports
- Improved admin/user management
- Possible enhancements: password reset, export reports, deployment setup

---

## 13. Conclusion
- Current phase delivers a working desktop inventory system with API and database
- Core inventory operations and business rules are implemented
- Phase 3 will extend the system with a web interface for broader access
