# Phase 1 Learning Guide — Data Layer, Migrations & Seeding

## 1. Plain-English Overview
In Phase 1, we built the **database blueprint** for ArenaFit using Entity Framework Core (EF Core) Code-First. Instead of writing `CREATE TABLE` SQL scripts by hand, we wrote C# classes (entities) for every concept in the store—users, customer profiles, delivery addresses, categories, brands, products, variants, carts, orders, payments, reviews, and stock movements—and told EF Core how they relate to each other using Fluent API configuration classes.

We also created:
- `AppDbContext`, which is the C# bridge between our application and SQL Server.
- An **initial EF Core migration** (`InitialCreate`) that translates all our entities into SQL Server tables, foreign keys, unique indexes, and check constraints.
- A **database seeder** (`DbSeeder`) that automatically creates the `Admin` and `Customer` roles, the initial admin account (from environment/secret config), 8 parent categories with child categories, 6 brands, 30 realistic Pakistani sports/fitness products with variants, generated SVG placeholder images, and (in Development) a demo customer with sample orders and reviews.
- A **`/health` endpoint** that verifies both the web app and the database connection are healthy.
- The **`db` service in `docker-compose.yml`** so we can run SQL Server 2022 in a container locally.

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `src/SportsStore.Web/SportsStore.Web.csproj` | Added EF Core 10 SQL Server, Design, Identity, and HealthChecks NuGet packages |
| `tests/SportsStore.Tests/SportsStore.Tests.csproj` | Added EF Core 10 SQLite package for fast in-memory database tests |
| `src/SportsStore.Web/Models/Enums/*.cs` | Created 7 domain enums (`Gender`, `Province`, `GoalTag`, `OrderStatus`, `PaymentMethod`, `PaymentStatus`, `StockMovementReason`) |
| `src/SportsStore.Web/Infrastructure/Options/StoreOptions.cs` | Strongly-typed options class for ArenaFit delivery fee, threshold, phone, WhatsApp, and email |
| `src/SportsStore.Web/Models/Entities/*.cs` | Created all 16 entity classes (`ApplicationUser`, `CustomerProfile`, `Address`, `Category`, `Brand`, `Product`, `ProductImage`, `ProductVariant`, `Cart`, `CartItem`, `Order`, `OrderItem`, `Payment`, `OrderStatusHistory`, `Review`, `StockMovement`) |
| `src/SportsStore.Web/Data/Configurations/*.cs` | Created 16 Fluent API `IEntityTypeConfiguration<T>` classes for keys, lengths, unique indexes, check constraints, and delete behaviours |
| `src/SportsStore.Web/Data/AppDbContext.cs` | EF Core `IdentityDbContext<ApplicationUser>` exposing all `DbSet<T>` tables and applying configurations |
| `src/SportsStore.Web/Data/Migrations/*` | Initial EF Core Code-First migration (`InitialCreate`) and `AppDbContextModelSnapshot` |
| `src/SportsStore.Web/Data/Seed/DbSeeder.cs` | Idempotent seeder for roles, admin user, categories, brands, 30 products, SVG images, and dev demo data |
| `src/SportsStore.Web/Infrastructure/ServiceCollectionExtensions.cs` | Registers `StoreOptions`, `AppDbContext`, Identity rules, and HealthChecks via DI |
| `src/SportsStore.Web/Program.cs` | Wires DI, forwarded headers, `/health` endpoint, optional startup migrations, and `DbSeeder` |
| `docker-compose.yml` | Defines the SQL Server 2022 `db` service with healthcheck and persistent volume |

---

## 3. Key Concepts Explained Simply

- **Code-First & Migrations:** You write C# classes first, and `dotnet ef migrations add` generates a C# migration file describing how to create or alter the database tables. `MigrateAsync()` applies it to SQL Server.
- **Fluent API (`IEntityTypeConfiguration<T>`):** Keeps database rules (like `decimal(18,2)` for money, `unique` indexes on SKUs and slugs, and `CHECK (StockQuantity >= 0)`) in clean, separate configuration files instead of cluttering entity classes.
- **Product vs. ProductVariant:** A product (e.g., *Hex Rubber Dumbbell*) holds shared details (name, description, category), while stock and SKU live **only** on `ProductVariant` (e.g., *5 kg Pair*, *10 kg Pair*). Products without options get a single `"Standard"` variant.
- **Order Address Snapshot:** `Order` copies the delivery address fields (`RecipientName`, `Line1`, `City`, etc.) at checkout so editing your saved address later never alters historical orders.
- **Concurrency Token (`RowVersion`):** Prevents two customers from buying the last unit at the exact same millisecond by letting SQL Server detect if the row changed between read and save.
- **Idempotent Seeding:** `DbSeeder` checks whether data already exists before inserting, so restarting the app never creates duplicate categories or users.

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: Why did you separate `Product` and `ProductVariant`, and why is stock only on `ProductVariant`?**
   **A:** Because in real e-commerce, different sizes or weights of the same product have different SKUs, prices, and stock counts. Keeping stock only on `ProductVariant` avoids conflicting stock numbers and handles single-option products cleanly via a `"Standard"` variant.
2. **Q: Why does `Order` store a copy of the address instead of just a foreign key `AddressId`?**
   **A:** If a customer edits or deletes their saved address next month, past orders and invoices must still show the exact address where the parcel was actually delivered.
3. **Q: Why use `DeleteBehavior.Restrict` on `Category` and `OrderItem`?**
   **A:** So deleting a category that still has products or subcategories is blocked instead of silently wiping out products, and deleting a product/variant can never erase historical `OrderItem` records.
4. **Q: How do you keep database passwords out of Git?**
   **A:** `appsettings.json` has no connection string or password. Locally we use `dotnet user-secrets` or `.env` (both ignored by Git), and in Docker/Azure we pass environment variables like `ConnectionStrings__DefaultConnection`.
5. **Q: What does the `/health` endpoint do?**
   **A:** It runs ASP.NET Core's health check including `AddDbContextCheck<AppDbContext>()`, returning HTTP `200 Healthy` only if both the web server and SQL Server are reachable.

---

## 5. Manual Verification Steps
1. Ensure `.env` exists (copied from `.env.example`) with a strong `MSSQL_SA_PASSWORD`.
2. Start SQL Server in Docker: `docker compose up -d db`.
3. Wait until `docker compose ps` shows `db` as `healthy`.
4. Run `dotnet run --project src/SportsStore.Web` (with `ConnectionStrings__DefaultConnection` and `RUN_MIGRATIONS_ON_STARTUP=true` configured).
5. Open `http://localhost:<port>/health` in your browser and confirm it displays `Healthy`.
