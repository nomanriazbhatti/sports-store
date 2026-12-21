# Architecture & Design Decisions

This file records technical decisions made during development so they are easy to explain during the live demo.

## Phase 0 Decisions

1. **Classic `.sln` format (`SportsStore.sln`) on .NET 10 SDK**
   - **Context:** .NET 10's `dotnet new sln` defaults to the newer XML `.slnx` format.
   - **Decision:** Used `dotnet new sln -n SportsStore -f sln` so the repository has `SportsStore.sln` as specified in Section 3 and remains compatible with all Visual Studio and CLI tooling.

2. **`.gitkeep` files in empty architecture folders**
   - **Context:** Git does not track empty directories, and Phase 0 requires establishing the full `SportsStore.Web` folder structure (`Areas/Admin`, `Models/Entities`, `Services`, `Data`, `Infrastructure`, `wwwroot/uploads`, etc.).
   - **Decision:** Added `.gitkeep` placeholder files in currently empty folders (including `wwwroot/uploads/.gitkeep` with an exception in `.gitignore`) so the directory structure is preserved in Git. These can be left or removed once `.cs` files are added to each folder in later phases.

3. **Non-secret `Store` settings in `appsettings.json`**
   - **Context:** Delivery fee (Rs. 250), free delivery threshold (Rs. 10,000), and `UploadPath` (`wwwroot/uploads`) are non-sensitive application defaults.
   - **Decision:** Placed them in `appsettings.json` while keeping `ConnectionStrings` and admin credentials completely out of `appsettings.json` (supplied via `user-secrets` or `.env` environment variables).

## Phase 1 Decisions

4. **`ProductVariant.RowVersion` concurrency token across SQL Server and SQLite**
   - **Context:** SQL Server uses a native `rowversion` (`timestamp`) column that auto-updates on every row modification, whereas SQLite in-memory tests do not auto-generate `rowversion` values and would fail `NOT NULL` constraints on insert.
   - **Decision:** Configured `RowVersion` with `.IsRowVersion()` in `ProductVariantConfiguration` for SQL Server, and added a `Database.IsSqlite()` check in `AppDbContext.OnModelCreating` to configure `RowVersion` as `.ValueGeneratedNever().IsConcurrencyToken()` with an initial `new byte[8]` value.

5. **EF Core SQL Server retry-on-failure**
   - **Context:** Both Docker SQL Server startup and Azure SQL Database can experience brief transient connection faults.
   - **Decision:** Enabled `EnableRetryOnFailure(maxRetryCount: 5, ...)` in `ServiceCollectionExtensions`. Note: explicit user-initiated transactions in Phase 5 will use `Database.CreateExecutionStrategy()` so they compose cleanly with retries.

6. **Generated SVG placeholder images for seeded products**
   - **Context:** Section 8 specifies not downloading images from the internet and using generated SVG files for seeded products.
   - **Decision:** `DbSeeder` generates clean category-colored SVG cards under `wwwroot/images/seed/<slug>.svg` so every product renders an image immediately offline and in Docker.

## Phase 8 Decisions

7. **Container user (`root`) in `Dockerfile`**
   - **Context:** Normally, running a container as a non-root user improves defense-in-depth. However, Azure App Service for Linux mounts `/home/uploads` with root ownership (`WEBSITES_ENABLE_APP_SERVICE_STORAGE=true`).
   - **Decision:** Kept the default container user (`root`) as required by Section 9 so the web app can write uploaded product images to `/home/uploads` on Azure and `/app/uploads` in Docker Compose without permission errors.
