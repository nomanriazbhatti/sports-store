# ArenaFit — Online Sports & Fitness Equipment Store (Pakistan)

**ArenaFit** is a full-stack **ASP.NET Core MVC (.NET 10)** e-commerce store built for Pakistan with **Cash on Delivery (COD)** checkout, Pakistani Rupee (**PKR**, `Rs. 12,500`) formatting, variant-level inventory management, and direct **Order on WhatsApp** integration.

---

## Features

- **Storefront (Public):** Hero banner, 8 parent + 24 child categories, keyword search, multi-facet filtering (category, brand, goal, price range, in-stock), sorting, 12-per-page pagination, breadcrumbs, and interactive product details with variant chips & image gallery.
- **Order on WhatsApp:** Pre-filled, URL-encoded `wa.me` order links on both Product Details and Cart pages, plus phone, WhatsApp, and email in the footer.
- **Customer Accounts & Profile:** ASP.NET Core Identity (`Admin` / `Customer` roles), 5-attempt lockout, profile editing, password change, and multi-address management (with Pakistani mobile validation `03XX-XXXXXXX`).
- **Cart, Checkout & COD Orders:** Real-time stock validation, Rs. 250 flat delivery (free at Rs. 10,000+), atomic transactional order placement (`AF-YYYYMMDD-XXXXXX`), concurrency conflict handling, order timeline, and customer cancellation for `Pending` orders.
- **Verified Customer Reviews:** Only customers with a `Delivered` order containing the product can review it (once per product), with Admin hide/show/delete moderation.
- **Admin Area (`/Admin`):** Dashboard with KPIs & Chart.js 7-day bar chart, Category/Brand/Product/Variant CRUD, secure image upload (`.jpg/.png/.webp`, max 2 MB, magic-byte check), Inventory & `StockMovement` audit log, Order status workflow, and 4 CSV-exportable Reports.

---

## Tech Stack

- **Backend:** ASP.NET Core MVC (.NET 10, C#, nullable reference types enabled)
- **Database:** Microsoft SQL Server 2022 + Entity Framework Core 10 (Code-First, Fluent API)
- **Auth:** ASP.NET Core Identity (`Admin`, `Customer` roles)
- **Frontend:** Razor Views, Bootstrap 5, Bootstrap Icons, jQuery Validation, Chart.js
- **Testing:** xUnit + EF Core SQLite (in-memory)
- **DevOps:** Docker, Docker Compose, GitHub Actions, GHCR, Azure App Service & Azure SQL

---

## How to Run Locally (Development)

### Option A: Docker Compose (Recommended — App + SQL Server)
1. Copy the example environment file and set your own strong local passwords:
   ```bash
   cp .env.example .env
   ```
2. Build and start the containers:
   ```bash
   docker compose up --build -d
   ```
3. Open **http://localhost:8080** (and **http://localhost:8080/health**).

### Option B: `dotnet run` + SQL Server in Docker
1. Start only the SQL Server container:
   ```bash
   docker compose up -d db
   ```
2. Configure local `user-secrets` (no secrets in `appsettings.json`):
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=SportsStoreDb;User Id=sa;Password=YOUR_LOCAL_DB_PASSWORD;TrustServerCertificate=True;" --project src/SportsStore.Web
   dotnet user-secrets set "ADMIN_EMAIL" "admin@arenafit.pk" --project src/SportsStore.Web
   dotnet user-secrets set "ADMIN_PASSWORD" "YOUR_ADMIN_PASSWORD" --project src/SportsStore.Web
   dotnet user-secrets set "RUN_MIGRATIONS_ON_STARTUP" "true" --project src/SportsStore.Web
   ```
3. Run the web app:
   ```bash
   dotnet run --project src/SportsStore.Web
   ```

---

## Environment Variables

| Variable | Purpose | Example / Default |
| :--- | :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Development` / `Production` |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string | Supplied via `user-secrets`, `.env`, or Azure |
| `ADMIN_EMAIL` | Initial Admin email seeded at startup | `admin@arenafit.pk` |
| `ADMIN_PASSWORD` | Initial Admin password (never committed) | Set in `.env` / `user-secrets` / Azure |
| `UPLOAD_PATH` | Directory for uploaded product images | `wwwroot/uploads` (local) / `/app/uploads` (Docker) / `/home/uploads` (Azure) |
| `RUN_MIGRATIONS_ON_STARTUP` | Apply pending EF migrations on boot | `true` (local/Compose), `false` (Azure Production) |

---

## Running Automated Tests

```bash
dotnet test SportsStore.sln
```

All 19 xUnit tests run against an in-memory SQLite relational database with zero external dependencies.

---

## Project Structure

```text
SportsStore.sln
├── .github/workflows/ci-cd.yml   # Build, test, EF migration script, GHCR push, Azure deploy
├── Dockerfile & docker-compose.yml
├── docs/                         # Spec, progress, decisions, ER diagram, security & deployment docs
├── src/SportsStore.Web/
│   ├── Areas/Admin/              # Admin Area controllers & views ([Authorize(Roles = "Admin")])
│   ├── Controllers/              # Storefront, Account, Profile, Cart, Orders, Reviews
│   ├── Data/                     # AppDbContext, Fluent API Configurations, Migrations, DbSeeder
│   ├── Infrastructure/           # Options, Helpers (PriceHelper, WhatsAppHelper), ViewComponents
│   ├── Models/                   # 16 Entities & 7 Enums
│   ├── Services/                 # Business logic interfaces & implementations
│   ├── ViewModels/               # Strongly-typed ViewModels with DataAnnotations
│   └── Views/                    # Razor views & shared layout
└── tests/SportsStore.Tests/      # xUnit test suite (EF Core SQLite in-memory)
```

---

## CI/CD Overview

See [`.github/workflows/ci-cd.yml`](.github/workflows/ci-cd.yml) and [`docs/DEPLOYMENT.md`](docs/DEPLOYMENT.md):
1. **`build-and-test`** restores, builds (`Release`), runs `dotnet test` (uploads `.trx`), and generates an idempotent `migrations.sql` artifact (`db-migration-script`).
2. **`docker-publish`** (on `main`) builds and pushes the Docker image to `ghcr.io` tagged with the commit SHA and `latest`.
3. **`deploy`** (on `main`, `production` environment) deploys the SHA-tagged container to Azure App Service and smoke-tests `/health`.

---

## Screenshots

- *Placeholder: Home Page & Product Listing*
- *Placeholder: Product Details with Variant Chips & Order on WhatsApp*
- *Placeholder: Cart, Checkout (COD) & Order Timeline*
- *Placeholder: Admin Dashboard & Reports*
