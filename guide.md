# IMS Phase 2 — Team Collaboration Guide

I put together this guide so the three of us can build **Phase 2 (REST API + SQL Server + Desktop integration)** smoothly without losing our Phase 1 work or running into merge conflicts. I also set up our GitHub Project board (**`IMS – Phase 2`**) and arranged our solution folders to follow the clean, simple **`BookRegistrationSystem`** style.

---

## ⚠️ Important Rule: Work Only on Your Own Feature

Please **do NOT modify, rename, or delete files outside your assigned feature and issues**.

- Only touch the controllers, DTOs, interfaces, services, and forms that belong to **your own tasks**.
- Do **not** edit someone else's form, service, or `IMS.Data` entities/configurations unless we agree on it in the group first.
- For the only two shared files (**`IMS.API/Program.cs`** and **`IMS.Desktop/Services/ApiClient.cs`**):
  - Only **add** your own `builder.Services.AddScoped<...>()` line in `Program.cs` or your own methods in `ApiClient.cs`.
  - Do **not** change or remove lines written by someone else.
- If you notice a bug in another feature or need a database change, **message me first** or leave a comment on the issue instead of changing someone else's code directly.

Following this rule keeps our Pull Requests clean and saves all of us from painful merge conflicts.

---

## 1. Setup Order (How We Start)

Before we all code in parallel, I am landing two base setup PRs into `main` first:

1. **Folder structure PR (`folder-structure`)** — organizes `IMS.Data`, `IMS.API`, and `IMS.Desktop` cleanly.
2. **Foundation PR (Issues `#8` & `#9`)** — sets up our `Entities/`, `AppDbContext.cs`, SQL Server connection, EF Core migrations, and Swagger in `IMS.API`.

Once I merge those into `main` and let you know, pull `main` and you can both build your features in parallel right away!

---

## 2. Project Structure & Style (`BookRegistrationSystem` Pattern)

We are keeping our architecture simple and consistent across all three projects:

```text
IMS.sln
├── IMS.Data/
│   ├── Entities/          # Database tables (Category, Supplier, Product, StockTransaction, User)
│   ├── Migrations/        # EF Core migrations
│   └── AppDbContext.cs
├── IMS.API/
│   ├── Controllers/       # Thin API controllers (Ok, NotFound, CreatedAtAction, NoContent)
│   ├── DTOs/              # Request & Response DTO classes
│   ├── Interfaces/        # Service interfaces (IProductService, etc.)
│   ├── Services/          # Services injecting AppDbContext directly (no extra Repository layer)
│   ├── appsettings.json
│   └── Program.cs
└── IMS.Desktop/
    ├── Forms/             # WinForms screens
    ├── Models/            # Desktop DTO models for API calls
    └── Services/          # ApiClient.cs (async HttpClient calls)
```

---

## 3. Task & File Ownership

Here is what each of us owns for Phase 2 on our **`IMS – Phase 2`** board:

### Belete (`@Belete-Dereje`) — `#8`, `#9`, `#10`, `#11`

- **Foundation (`#8`, `#9`):** `IMS.Data/Entities/*`, `IMS.Data/AppDbContext.cs`, `IMS.API/Program.cs`, `appsettings.json`, Swagger setup.
- **Auth & Client (`#10`, `#11`):** `AuthController`, `IAuthService`, `AuthService`, Auth DTOs, base `IMS.Desktop/Services/ApiClient.cs`, `Forms/MainForm.cs` (`LoginForm`), `Forms/RegisterForm.cs`, and role visibility in `DashboardForm.cs`.

### Henok (`@Nicohena`) — `#12`, `#13`, `#14`

- **Catalog API (`#12`, `#13`):**
  - `CategoriesController`, `SuppliersController`, `ProductsController`
  - Their DTOs, Interfaces, and Services (`ICategoryService`, `CategoryService`, `ISupplierService`, `SupplierService`, `IProductService`, `ProductService`)
- **Desktop Catalog Forms (`#14`):**
  - `Forms/CatagoriesForm.cs`, `Forms/SuppliersForm.cs`, `Forms/ProductsForm.cs` (plus their helper methods/models in `ApiClient.cs` & `Models/`)

### Mahlet (`@mahi29-agymn`) — `#15`, `#17`, `#18`

- **Stock & Reports API (`#15`, `#17`):**
  - `TransactionsController`, `ReportsController`
  - Their DTOs, Interfaces, and Services (`IStockTransactionService`, `StockTransactionService`, `IReportService`, `ReportService`)
- **Desktop Stock & Report Forms (`#18`):**
  - `Forms/DashboardForm.cs`, `Forms/StockInForm.cs`, `Forms/StockOutForm.cs`, `Forms/TransactionsForm.cs`, `Forms/ReportsForm.cs` (plus their helper methods/models in `ApiClient.cs` & `Models/`)

---

## 4. First-Time Visual Studio & SQL Server Setup

After pulling the latest `main` onto your laptop:

1. **Set Multiple Startup Projects in Visual Studio:**
   - Right-click **`Solution 'IMS'`** in Solution Explorer → **Properties** → **Startup Project** → choose **Multiple startup projects**.
   - Set **`IMS.API`** = **Start**, **`IMS.Desktop`** = **Start**, and **`IMS.Data`** = **None**.
2. **Keep your own database configuration in a `.gitignore`d local file (IMPORTANT!):**
   - Since each of us has a different SQL Server instance on our laptop, **never edit `IMS.API/appsettings.json` or `IMS.API/appsettings.Development.json` with your personal connection string** — otherwise we will overwrite each other's settings on every pull!
   - Instead, copy **`IMS.API/appsettings.Local.example.json`** to **`IMS.API/appsettings.Local.json`** (which is already ignored in `.gitignore`), and put your own SQL Server connection string inside **`appsettings.Local.json`**, for example:
     ```json
     {
       "ConnectionStrings": {
         "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=IMSDB;Integrated Security=True;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;"
       }
     }
     ```
   - Our `.gitignore` already includes `**/appsettings.Local.json` and `**/appsettings.*.local.json`. If you ever create any other local database config file, **add it to `.gitignore`** and verify with `git status` that Git ignores it before committing.
   - `Program.cs` loads `appsettings.Local.json` automatically, and Git will never track or overwrite it.
3. **Update your local database after pulling migrations:**
   - Open **Tools → NuGet Package Manager → Package Manager Console**.
   - Set **Default project** to `IMS.Data` (and Startup project to `IMS.API`), then run:
     ```powershell
     Update-Database
     ```

---

## 5. Our Daily Git & GitHub Workflow

I protected the `main` branch so nobody can push directly to `main` by mistake. Our Phase 1 history is safely tagged (`phase-1-complete`). For every Phase 2 task, follow these steps:

1. **Check your Git author name & email once** (so GitHub credits your commits to your profile):
   ```powershell
   git config --global user.name "Your Name"
   git config --global user.email "your-github-email@example.com"
   ```
2. **Start every new issue from an up-to-date `main` branch:**
   ```powershell
   git checkout main
   git pull origin main
   git checkout -b feature/issue-12-categories-suppliers
   ```
   _(Name your branch after your issue, e.g. `feature/issue-13-products-api` or `feature/issue-15-transactions`.)_
3. **Update the Project Board:** Move your issue card from **`Todo`** to **`In Progress`**.
4. **Commit & push your branch when your feature works:**
   ```powershell
   git status
   git add -A
   git commit -m "Add Categories and Suppliers API endpoints"
   git push -u origin feature/issue-12-categories-suppliers
   ```
   _(Double-check `git status` before committing so you never commit files outside your feature, secrets, or `bin/`/`obj/` folders.)_
5. **Open a Pull Request (PR) on GitHub:**
   - Target branch: **`main`**.
   - In the PR description, write **`Closes #<issue-number>`** (for example, `Closes #12`) so GitHub automatically closes the issue and updates the board when merged.
   - Move your card to **`In Review`** and let the group know so one of us can review and approve it.
6. **After your PR is merged:**
   ```powershell
   git checkout main
   git pull origin main
   ```

---

## 6. Quick Checklist Before Opening Any PR

- [ ] Solution builds with **0 errors** (`IMS.Data`, `IMS.API`, `IMS.Desktop`).
- [ ] I tested my API endpoints in **Swagger** and/or tested my Desktop forms with the API running.
- [ ] I only modified files belonging to **my own feature** (check `git diff --stat` or `git status`).
- [ ] No passwords, personal database settings (`appsettings.Local.json`), or `bin/`/`obj/` files were committed (`appsettings.json` must stay unchanged).

Let's keep our code simple, clean, and well-tested—message in our group whenever you finish a PR or need a review!
