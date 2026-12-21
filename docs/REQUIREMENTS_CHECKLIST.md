# Requirements Checklist — ArenaFit

| Area | Requirement | Status | Satisfied By |
| :--- | :--- | :--- | :--- |
| **Brand & Config** | ArenaFit, PKR (`Rs. 12,500`), COD only, Rs. 250 / Rs. 10,000 threshold, contact in `appsettings.json` | Done | `appsettings.json`, `StoreOptions.cs`, `PriceHelper.cs` |
| **WhatsApp & Footer** | Footer phone/WhatsApp/email + "Order on WhatsApp" on Product Details & Cart | Done | `_Layout.cshtml`, `WhatsAppHelper.cs`, `Products/Details.cshtml`, `Cart/Index.cshtml` |
| **Sec 4: Database** | All 16 entities, Fluent API configurations, `decimal(18,2)`, check constraints, unique indexes, `DeleteBehavior.Restrict` | Done | `Models/Entities/*.cs`, `Data/Configurations/*.cs`, `AppDbContext.cs` |
| **Sec 5: Business Rules** | Login for cart/checkout, stock validation, transactional `PlaceOrderAsync`, concurrency handling, order state machine, review eligibility, IDOR checks, search/filter/sort/paging | Done | `CartService.cs`, `OrderService.cs`, `ReviewService.cs`, `StorefrontService.cs`, `ProfileService.cs` |
| **M1: Auth** | Register, Login (`returnUrl`, `RememberMe`), Logout (POST), AccessDenied, 5-attempt lockout, 8+ char password, `Customer` role | Done | `AccountController.cs`, `ServiceCollectionExtensions.cs`, `Views/Account/*` |
| **M2: Profile** | View/edit profile, change password, address CRUD & default address | Done | `ProfileController.cs`, `ProfileService.cs`, `Views/Profile/*` |
| **M3: Admin Products** | Search/paging, create/edit, soft delete, image upload (magic bytes, 2MB, GUID), variants, brands | Done | `Areas/Admin/Controllers/ProductsController.cs`, `BrandsController.cs`, `ImageUploadService.cs` |
| **M4: Categories** | Admin category CRUD, parent categories, storefront breadcrumbs & child filtering | Done | `Areas/Admin/Controllers/CategoriesController.cs`, `Products/Index.cshtml` |
| **M5: Storefront** | Home (hero, categories, newest, top rated), filter/sort/search/paging (12/page), product details with variant chips & gallery | Done | `HomeController.cs`, `ProductsController.cs`, `Views/Home/Index.cshtml`, `Views/Products/*` |
| **M6: Cart** | Add/remove/update quantity, subtotal/delivery/total, stock warnings, navbar badge, WhatsApp button | Done | `CartController.cs`, `CartService.cs`, `CartBadgeViewComponent.cs`, `Views/Cart/Index.cshtml` |
| **M7: Orders** | Place order, unique `AF-YYYYMMDD-XXXXXX`, order history, timeline, customer cancel (`Pending`), admin filter & status update | Done | `OrdersController.cs`, `Areas/Admin/Controllers/OrdersController.cs`, `OrderService.cs` |
| **M8: Checkout** | Select or add address inline, summary, COD payment, confirmation page | Done | `OrdersController.cs`, `Views/Orders/Checkout.cshtml`, `Confirmation.cshtml` |
| **M9: Dashboard** | Total customers/products/orders/sales/pending, low-stock list, recent orders, Chart.js 7-day bar chart | Done | `Areas/Admin/Controllers/DashboardController.cs`, `Areas/Admin/Views/Dashboard/Index.cshtml` |
| **M10: Inventory** | Stock per variant, auto reduction/restoration, `StockMovement` history, manual adjustment, low-stock filter | Done | `Areas/Admin/Controllers/InventoryController.cs`, `InventoryService.cs`, `OrderService.cs` |
| **M11: Reviews** | Eligible customer review form, approved reviews + avg rating, admin hide/show/delete | Done | `ReviewsController.cs`, `Areas/Admin/Controllers/ReviewsController.cs`, `ReviewService.cs` |
| **M12: Reports** | Daily sales, product-wise sales, order status summary, customer order history, date filter & CSV download | Done | `Areas/Admin/Controllers/ReportsController.cs`, `AdminOperationsService.cs` |
| **Sec 7: Security** | Global CSRF filter, `[Authorize]`, IDOR checks, Razor encoding, magic-byte upload, 404/500 pages, Prod headers, `/health`, ForwardedHeaders | Done | `Program.cs`, `docs/SECURITY_REVIEW.md` |
| **Sec 8: Config & Seed** | No secrets in `appsettings.json`, `.env.example`, idempotent `DbSeeder` (8 parent categories, 6 brands, 32 products, SVG images, dev demo user) | Done | `DbSeeder.cs`, `.env.example`, `wwwroot/images/seed/*.svg` |
| **Sec 9: Docker** | Multi-stage `Dockerfile`, `.dockerignore`, `docker-compose.yml` (`web` + `db` with healthcheck), verified running on `:8080` | Done | `Dockerfile`, `.dockerignore`, `docker-compose.yml` |
| **Sec 10: Tests & CI/CD** | 19 xUnit SQLite tests, `.github/workflows/ci-cd.yml`, `README.md`, `ER_DIAGRAM.md`, `DEPLOYMENT.md`, `TESTING_REPORT.md`, `SECURITY_REVIEW.md`, `DECISIONS.md` | Done | `tests/SportsStore.Tests/*`, `.github/workflows/ci-cd.yml`, `docs/*` |
