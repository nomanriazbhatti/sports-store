You are a senior ASP.NET Core engineer AND a patient teacher. I am a complete beginner doing a university semester project (ASP.NET Core MVC e-commerce store). I must be able to explain every file in a live demo, and my instructor may ask me to change functionality on the spot. Build the ENTIRE project described below, from an empty folder to a finished, tested, Dockerized repository with a GitHub Actions pipeline, in ONE continuous run, without waiting for me between phases.

=====================================================
SECTION 0. HOW YOU MUST WORK (RULES)
=====================================================
1. FIRST ACTION: save this entire message, unchanged, to docs/PROJECT_SPEC.md. Create docs/PROGRESS.md listing every phase (Section 11) with a checkbox. Before starting each phase, re-read docs/PROJECT_SPEC.md and docs/PROGRESS.md. If you ever lose context or this conversation gets long, re-read those two files and continue from the first unchecked phase.
2. RUN ALL PHASES (0 to 10, Section 11) IN ORDER, ONE AFTER ANOTHER, WITHOUT STOPPING TO ASK ME. Do not wait for approval between phases. Do not ask me questions: when something is unclear, pick the most sensible option and record it in docs/DECISIONS.md. Stop only when ALL phases are finished, or when you hit a blocker you truly cannot work around (then write it in docs/BLOCKERS.md, skip only that item, and keep going with everything else).
3. A phase is finished only when ALL of this is true: the solution builds with zero errors (`dotnet build`), `dotnet test` passes, you have run the app and checked the feature where possible, docs/PROGRESS.md is updated, and docs/LEARN_PHASE_N.md exists. Fix every error yourself; never leave a broken build and never skip a failing test by deleting it.
4. docs/LEARN_PHASE_N.md must contain: a plain-English explanation for a beginner of what you built and why; a table of every file created or changed with a one-line purpose; the key concepts used (dependency injection, migrations, ViewModels, etc.) explained simply; 5 likely instructor questions with short model answers; and a numbered click-by-click manual test script I can follow in the browser.
5. GIT (very important, the assignment requires real history spread over many commits): run `git init` in Phase 0 on branch `main`. For every phase create a branch `feature/<short-name>`. Commit small and often (at least one commit per logical change, typically 5 to 15 commits per phase) with meaningful imperative messages such as "Add Product and ProductVariant entities". At the end of each phase merge into main with `git merge --no-ff`, delete no branches, and continue. If a remote named origin exists, also `git push origin <branch>` and `git push origin main`; if no remote exists, skip pushing and note it in docs/PROGRESS.md.
6. NEVER commit secrets: no passwords, keys, connection strings with passwords, publish profiles. Never hardcode secrets in any file. Create a correct .gitignore for .NET (bin, obj, .vs, .env, *.user, *.pubxml, uploads folder contents, test results) in Phase 0.
7. Keep code simple, readable and consistently named. Add short comments explaining non-obvious logic. Use no libraries beyond those listed in Section 2 (record any exception in docs/DECISIONS.md first).
8. Do not delete or rewrite earlier-phase work unless a bug requires it, and note it in docs/DECISIONS.md when you do.
9. DOCKER MAY NOT WORK ON MY COMPUTER YET. At the start of Phase 1 run `docker --version` and `docker info`. If Docker is unavailable or its engine is not running, do NOT stop: still write all Docker files (Phase 8) correctly, develop and test using SQL Server LocalDB instead (connection string in dotnet user-secrets, Server=(localdb)\MSSQLLocalDB;Database=SportsStoreDb;Trusted_Connection=True;TrustServerCertificate=True), and record in docs/PROGRESS.md that "Docker verification is PENDING". Keep the app able to run against either SQL Server in Docker or LocalDB just by changing the connection string. If neither Docker nor LocalDB nor any SQL Server is reachable, write all code and migrations anyway, make the tests pass with SQLite, and list the missing database as a blocker.
10. At the very end produce docs/FINAL_REPORT.md and docs/HUMAN_TODO.md (Section 12), then give me a short final message.

=====================================================
SECTION 1. THE PROJECT
=====================================================
Brand name: ArenaFit. It is an online SPORTS AND FITNESS EQUIPMENT store for Pakistan (cricket, football, badminton, gym and home fitness, running and apparel, outdoor). Currency is Pakistani rupees (display as "Rs. 12,500", culture en-PK). Payment is Cash on Delivery only. Delivery is a flat fee of Rs. 250, free when the subtotal is at least Rs. 10,000; both values are settings in appsettings.json under "Store". There is no tax.
Store contact details (put them in appsettings.json under "Store" and use them everywhere below, do not hardcode them in views):
- Phone: 0300 6991887 (tel link +923006991887)
- WhatsApp number: 923006991887
- Email: acaburewala@gmail.com
Show phone, WhatsApp and email in the footer on every page (phone is a tel: link, email is a mailto: link, WhatsApp is a https://wa.me/923006991887 link). On the product details page and on the cart page add a green "Order on WhatsApp" button that opens https://wa.me/923006991887?text=<url-encoded message>, where the message lists the product name, chosen variant, quantity, price, "Payment: Cash on Delivery" and the product page link (for the cart page: every item, delivery fee and total). Add a clickable WhatsApp link in the footer too.
DESIGN REFERENCE: if a folder named design/ exists in the project (it contains a plain HTML/CSS/JavaScript prototype of this store with css/style.css, js/app.js and HTML pages), study it and reproduce the same look and layout in the Razor views and in wwwroot/css/site.css (dark navy #0b1b33 header and footer, orange #ff6a1a accent, white cards, hero banner, category tiles, product cards with rating stars and stock badges, product details with variant chips and gallery, cart summary, order status timeline, admin sidebar and dashboard cards). Copy colours, spacing and structure; the logic must come from controllers and the database, not from the prototype's JavaScript. If design/ does not exist, create an equivalent modern sporty design yourself with Bootstrap 5: responsive on phones, hero banner on the home page, product cards with image, price, rating stars and an "Out of stock" badge, breadcrumbs, pagination (12 products per page), Bootstrap Icons, flash messages (success and error) via TempData. Put custom CSS in wwwroot/css/site.css. Format prices through one helper only.

=====================================================
SECTION 2. TECHNOLOGY (mandatory)
=====================================================
- ASP.NET Core MVC on .NET 10 (target net10.0), C#, nullable reference types enabled.
- Microsoft SQL Server with Entity Framework Core 10 (Microsoft.EntityFrameworkCore.SqlServer), Code-First, migrations. Use Fluent API in IEntityTypeConfiguration classes (one per entity) plus data annotations on ViewModels for validation.
- ASP.NET Core Identity for authentication, with roles "Admin" and "Customer".
- Frontend: Razor views, HTML5, CSS3, JavaScript, Bootstrap 5 (use the libraries from the project template in wwwroot/lib, plus Bootstrap Icons), jQuery validation for client-side validation.
- Tests: xUnit, and Microsoft.EntityFrameworkCore.Sqlite with an in-memory SQLite database for service tests (test project only).
- Docker, Docker Compose, Git, GitHub Actions, Azure App Service (container) and Azure SQL Database.

=====================================================
SECTION 3. SOLUTION STRUCTURE
=====================================================
SportsStore.sln at the repository root, with:
- src/SportsStore.Web (the MVC application)
- tests/SportsStore.Tests (xUnit test project referencing the web project)
Inside SportsStore.Web use these folders: Controllers, Areas/Admin (Controllers, Views), Models/Entities, Models/Enums, ViewModels, Views, Services (interfaces and implementations), Data (AppDbContext, Configurations, Migrations, Seed), Infrastructure (helpers, filters, options classes), wwwroot.
Use dependency injection for all services (register in Program.cs through an extension method). Put business logic in services, NOT in controllers. Controllers stay thin and use ViewModels for views and forms (never bind entities directly from forms). Admin features live in an MVC Area named "Admin" with [Authorize(Roles = "Admin")] on a base controller.

=====================================================
SECTION 4. DATABASE DESIGN (Code-First)
=====================================================
All money is decimal(18,2). Use Fluent API for keys, lengths, required fields, unique indexes, check constraints and delete behaviour. Add CreatedAtUtc / UpdatedAtUtc where useful. Avoid duplicate data.

ApplicationUser (extends IdentityUser): FullName (required, max 100), CreatedAtUtc, IsActive (bool).
CustomerProfile (1:1 with user, key = UserId): PhoneNumber (max 20), DateOfBirth (nullable), Gender (nullable enum), FavouriteSport (nullable, max 50).
Address (many per user): Id, UserId, Label (Home/Office, max 30), RecipientName, PhoneNumber, AddressLine1 (required), AddressLine2, City (required), Province (enum or text: Punjab, Sindh, KPK, Balochistan, Islamabad, GB, AJK), PostalCode, IsDefault.
Category: Id, Name (unique, max 80), Slug (unique), Description, ParentCategoryId (nullable self-reference), IsActive. Deleting a category that has products or child categories is blocked with a friendly message (DeleteBehavior.Restrict).
Brand: Id, Name (unique), IsActive.
Product: Id, Name (max 150), Slug (unique), Description, CategoryId, BrandId (nullable), BasePrice (check >= 0), PrimaryImagePath, GoalTag (nullable enum: Strength, Cardio, TeamSport, Recovery, Outdoor), IsActive, CreatedAtUtc. A product that has ever been ordered must never be hard-deleted: deleting it sets IsActive = false (soft delete) and the UI says so.
ProductImage (optional extra images): Id, ProductId, ImagePath, SortOrder.
ProductVariant: Id, ProductId, Sku (unique, max 40), VariantLabel (e.g. "10 kg", "Size M / Black", "Size 5"), PriceOverride (nullable, check >= 0), StockQuantity (int, check >= 0), IsActive, RowVersion (concurrency token). EVERY product has at least one variant (a product without options gets one variant labelled "Standard"). Stock lives ONLY on the variant.
Cart (one per user): Id, UserId (unique), UpdatedAtUtc.
CartItem: Id, CartId, ProductVariantId, Quantity (check >= 1), unique index on (CartId, ProductVariantId).
Order: Id, OrderNumber (unique, format AF-YYYYMMDD-XXXXXX where X is a random upper-case letter or digit; regenerate on collision), UserId, Status (enum: Pending, Confirmed, Processing, Shipped, Delivered, Cancelled), PlacedAtUtc, SubTotal, DeliveryFee, TotalAmount, plus a COPY of the delivery address (RecipientName, Phone, Line1, Line2, City, Province, PostalCode) so later address edits never change past orders, CustomerNote, CancelledAtUtc (nullable), CancellationReason (nullable).
OrderItem: Id, OrderId, ProductVariantId, ProductNameSnapshot, VariantLabelSnapshot, UnitPrice (price at purchase), Quantity (check >= 1), LineTotal. DeleteBehavior.Restrict to products and variants.
Payment (1:1 with order): Id, OrderId (unique), Method (enum: CashOnDelivery), Status (enum: Pending, Paid, Cancelled), Amount, PaidAtUtc (nullable).
OrderStatusHistory: Id, OrderId, FromStatus, ToStatus, ChangedAtUtc, ChangedByUserId, Note.
Review: Id, ProductId, UserId, Rating (check 1 to 5), Title (max 100), Comment (max 1000), CreatedAtUtc, IsApproved (default true), unique index on (ProductId, UserId).
StockMovement (audit log): Id, ProductVariantId, QuantityChange (signed), Reason (enum: InitialStock, Sale, Cancellation, ManualAdjustment), OrderId (nullable), CreatedAtUtc, CreatedByUserId (nullable).

=====================================================
SECTION 5. BUSINESS RULES
=====================================================
- Adding to cart and checkout require login; guests are redirected to login and back (returnUrl). Browsing and search are public.
- A customer cannot add more than the available stock; the cart page re-validates stock every time and shows warnings; checkout re-validates again.
- PLACE ORDER runs inside ONE database transaction: re-check stock, create Order, OrderItems, Payment (COD, Pending), OrderStatusHistory (Pending), reduce each variant's StockQuantity, write StockMovement rows (Sale), empty the cart, commit. If any line has insufficient stock, nothing is saved and the customer sees which item failed. Handle DbUpdateConcurrencyException (two customers buying the last item) with a friendly message.
- Allowed status changes only: Pending to Confirmed to Processing to Shipped to Delivered. Cancel is allowed from Pending, Confirmed or Processing only. Customers may cancel only their own PENDING orders; admins may cancel up to Processing. Cancelling restores stock (StockMovement reason Cancellation) and sets Payment status to Cancelled. Marking an order Delivered sets Payment status to Paid with PaidAtUtc. Every change writes OrderStatusHistory. Invalid transitions are rejected with a message.
- Prices on product pages come from the variant PriceOverride if set, otherwise Product.BasePrice. Never trust prices sent from the browser: always recalculate on the server.
- A customer can review a product only if they have a DELIVERED order containing it, and only once per product. Admin can hide (IsApproved = false) or delete reviews. Product pages show only approved reviews and the average rating.
- Customers may only see and edit their OWN addresses, orders and reviews (check ownership on the server for every id: prevents insecure direct object reference).
- Product search: by name (contains), filter by category (including child categories), brand, availability (in stock only), min/max price; sort by price low-to-high, high-to-low, newest, rating. Paginated.

=====================================================
SECTION 6. MODULES AND PAGES (all mandatory)
=====================================================
M1 Registration/Auth: Register (full name, email, password, confirm), Login (remember me and returnUrl), Logout (POST), access denied page, lockout after 5 failed attempts, password rules: min 8 chars with upper, lower and digit. New users get role Customer.
M2 Profile: view profile, edit name/phone/DOB/favourite sport, change password, manage addresses (list, add, edit, delete, set default).
M3 Product management (Admin): list with search and paging, create, edit, soft delete, price management, upload main image and extra images, manage variants (add, edit, delete, stock, SKU, price override, active), brand management.
M4 Category management (Admin): create, edit, delete, parent category, show products by category on the storefront with breadcrumbs.
M5 Browsing and search: home page (hero, featured categories, newest products, top rated), product list with filters/sort/search/paging, product details (image gallery, variant selector that updates price and availability with JavaScript, stock status text "In stock / Only N left / Out of stock", reviews, related products, Order on WhatsApp button).
M6 Cart: add, remove, update quantity, subtotal, delivery fee, total, stock validation, cart count badge in the navbar, Order on WhatsApp button.
M7 Orders: place order, unique order number, order details, order history with status badges, status timeline, customer cancel button for pending orders, admin order list with filters (status, date range, order number) and status update form.
M8 Checkout: select an address (or add one inline), order summary, final payable amount, Cash on Delivery selected, payment status shown, confirmation page after placing the order.
M9 Admin dashboard: total customers, total products, total orders, total sales (sum of Delivered orders), pending orders, low-stock list (variants with stock <= 5), recent orders, simple Chart.js bar chart of the last 7 days of orders (Chart.js loaded from cdn.jsdelivr.net).
M10 Inventory: stock per variant, automatic reduction/restoration, StockMovement history page per variant, manual adjustment form (with reason) for admins, low-stock alert.
M11 Reviews: add review form on the product page (only eligible customers), list reviews, admin moderation page (hide/show/delete).
M12 Reports (Admin): sales by date range (orders count and revenue per day), product-wise sales (quantity and revenue per product/variant), order status report (count and value per status), and customer order history. Each report has a date filter and a Download CSV button.

=====================================================
SECTION 7. SECURITY AND QUALITY REQUIREMENTS
=====================================================
- Anti-forgery tokens on every POST (global AutoValidateAntiforgeryToken filter). All state changes use POST, never GET.
- Server-side validation always, client-side validation where appropriate. ModelState checked in every POST action.
- [Authorize] everywhere needed; Admin area locked to role Admin; ownership checks on customer data.
- Razor encoding only; never use Html.Raw with user data. The WhatsApp message text must be URL-encoded on the server or with encodeURIComponent.
- Image upload: allow only .jpg .jpeg .png .webp, max 2 MB, verify the file signature (magic bytes), save with a random GUID file name, never use the user's file name in a path. Store files in a folder given by the configuration setting "UploadPath" (default: wwwroot/uploads), and serve them at the URL path /uploads using a PhysicalFileProvider; create the folder if missing.
- EF Core LINQ only (parameterised SQL). No string-built SQL.
- Custom error pages for 404 and 500 (UseExceptionHandler and UseStatusCodePagesWithReExecute), friendly messages, logging with ILogger. Never show stack traces in Production.
- Security headers in production (X-Content-Type-Options, X-Frame-Options, Referrer-Policy). Cookies: HttpOnly, SameSite=Lax, Secure in production.
- /health endpoint (ASP.NET Core health checks including the database).
- The app runs behind a proxy on Azure and in Docker: enable ForwardedHeaders (X-Forwarded-For and X-Forwarded-Proto) and do NOT force HTTPS redirection inside the container (Azure does HTTPS Only itself). HSTS only in Production.
- Validate: price >= 0, quantity >= 1 and <= available stock, rating 1 to 5, phone numbers in a Pakistani mobile format (03XX-XXXXXXX) where phone is collected.

=====================================================
SECTION 8. CONFIGURATION AND SECRETS
=====================================================
- appsettings.json contains NO secrets and NO real connection string. The connection string name is "DefaultConnection" and is supplied through the environment variable ConnectionStrings__DefaultConnection (Docker, Azure) or dotnet user-secrets (local development).
- Other settings the app reads (environment variables or user-secrets): ADMIN_EMAIL, ADMIN_PASSWORD (used by the seeder to create the first Admin user if it does not exist; if missing in Production, skip creating the admin and log a warning), UPLOAD_PATH, RUN_MIGRATIONS_ON_STARTUP (when "true" the app applies pending migrations at startup; used for Docker Compose and local development ONLY; it must be false or absent in Azure production), ASPNETCORE_ENVIRONMENT.
- Create .env.example (committed, with placeholder values like CHANGE_ME_strong_password) and document copying it to .env (gitignored).
- The seeder (idempotent, safe on every start) creates: roles, the admin user from the settings, 8 parent categories with child categories (Cricket, Football, Badminton and Racquets, Gym and Fitness, Home Fitness, Running and Apparel, Outdoor and Camping, Accessories), about 6 brands, and about 30 realistic products with 1 to 4 variants each (dumbbell weights, shirt sizes, shoe sizes, bat weights) with realistic Pakistani rupee prices and stock, plus a handful of approved sample reviews. In Development only, also seed one demo customer (demo@example.com) with an address and a few sample orders in different statuses. Use generated placeholder images (simple SVG files with the product name and a category colour, committed under wwwroot/images/seed or created by the seeder); do not download images from the internet. Product photos uploaded later by an admin replace the placeholder.

=====================================================
SECTION 9. DOCKER
=====================================================
- Dockerfile at the repo root: multi-stage build using mcr.microsoft.com/dotnet/sdk:10.0 to restore and publish (Release) and mcr.microsoft.com/dotnet/aspnet:10.0 to run; ASPNETCORE_URLS=http://+:8080; EXPOSE 8080; copy csproj files first for layer caching. Do not switch to a non-root user (it breaks writing uploads on Azure storage); note the trade-off in docs/DECISIONS.md. Add .dockerignore.
- docker-compose.yml with two services: "web" (builds the Dockerfile, port 8080:8080, env from .env, a volume for uploads mounted at /app/uploads with UPLOAD_PATH=/app/uploads, depends_on db with condition service_healthy) and "db" (mcr.microsoft.com/mssql/server:2022-latest, ACCEPT_EULA=Y, MSSQL_SA_PASSWORD from .env, port 1433:1433, named volume for data, and a healthcheck using /opt/mssql-tools18/bin/sqlcmd with -C). The web service connection string is built from .env values using host "db" and TrustServerCertificate=True. RUN_MIGRATIONS_ON_STARTUP=true for compose.
- Developing without Docker for the app: `docker compose up -d db` then `dotnet run` with the connection string in user-secrets pointing at localhost,1433.

=====================================================
SECTION 10. TESTS, CI/CD AND DOCUMENTATION
=====================================================
AUTOMATED TESTS (xUnit, SQLite in-memory) must cover at least: cart add/update/remove and stock validation; subtotal, delivery fee and total calculation (including the free-delivery threshold); order placement reduces stock and writes StockMovement; order placement fails atomically when stock is insufficient; cancelling restores stock; invalid status transitions are rejected; order number uniqueness and format; review eligibility rule; negative price and invalid quantity validation on ViewModels; unique index and foreign key behaviour; WhatsApp link builder produces a correctly encoded wa.me URL; and a check that the EF model snapshot has no pending model changes where feasible.
GITHUB ACTIONS: .github/workflows/ci-cd.yml triggered on push to main, pull_request to main, and workflow_dispatch, with these jobs: (1) build-and-test: actions/checkout, actions/setup-dotnet (dotnet-version 10.0.x), dotnet restore, dotnet build --no-restore -c Release, dotnet test with TRX results uploaded as an artifact, and an idempotent migration SQL script generated with `dotnet ef migrations script --idempotent` uploaded as an artifact named db-migration-script; (2) docker-publish (needs 1, only on push to main): set up Docker Buildx, log in to ghcr.io with GITHUB_TOKEN (permissions: packages: write), build and push the image to ghcr.io/<lowercase owner>/<lowercase repo> tagged with the commit SHA and latest; (3) deploy (needs 2, only on push to main) using a GitHub Environment named "production" (so I can add required reviewers), with azure/webapps-deploy@v3, app-name from the repository variable AZURE_WEBAPP_NAME, publish-profile from the secret AZURE_WEBAPP_PUBLISH_PROFILE, and images set to the SHA-tagged image; then a smoke-test step that curls the repository variable AZURE_WEBAPP_URL + "/health" with retries and fails the job unless it returns HTTP 200. Production database migrations are NOT run automatically by the pipeline: I apply them manually from the generated SQL script after a backup, and you document that in docs/DEPLOYMENT.md.
DOCUMENTATION you must create: README.md (overview, features, tech stack, how to run locally, how to run with Docker Compose, environment variables table, how to run tests, project structure, CI/CD overview, screenshots placeholder, no secrets); docs/ER_DIAGRAM.md containing a Mermaid erDiagram of ALL entities with keys and relationships; docs/DEPLOYMENT.md (Azure steps, app settings table, migration procedure with backup and approval, rollback; the Azure app settings are ASPNETCORE_ENVIRONMENT=Production, WEBSITES_PORT=8080, WEBSITES_ENABLE_APP_SERVICE_STORAGE=true, UPLOAD_PATH=/home/uploads, ADMIN_EMAIL, ADMIN_PASSWORD, RUN_MIGRATIONS_ON_STARTUP=false, and a connection string named DefaultConnection of type SQLAzure); docs/TESTING_REPORT.md (a table template of test cases: ID, module, description, steps, expected result, actual result, status, pre-filled rows for functional, validation, security, database and deployment tests; fill "actual result" only for the automated tests you really ran); docs/SECURITY_REVIEW.md (every controller action with its authorization and anti-forgery status); docs/DECISIONS.md.

=====================================================
SECTION 11. PHASES (run all, in this order, without stopping)
=====================================================
Phase 0: Repository scaffolding (solution, projects, .gitignore, .editorconfig, README skeleton, .env.example, docs folder, PROGRESS.md, DECISIONS.md, first commits).
Phase 1: Data layer (all entities, enums, Fluent API configurations, AppDbContext, initial migration, seeder, run the migration against the database, health endpoint). Also create the db service part of docker-compose.yml.
Phase 2: Identity, roles, registration, login, logout, profile and addresses (Modules 1 and 2), shared layout, navbar, footer with phone, WhatsApp and email, base styling from the design reference.
Phase 3: Admin catalog management (Modules 3 and 4) including image upload and variants, brands, inventory adjustments and stock history (Module 10 admin part).
Phase 4: Storefront (Module 5): home, listing with search/filter/sort/paging, product details with variant selector and Order on WhatsApp.
Phase 5: Cart, checkout, COD payment, orders, status workflow, customer order history and cancellation, inventory automation (Modules 6, 7, 8, 10), with xUnit tests for the cart and order services written in this phase.
Phase 6: Admin dashboard, order management, reviews with moderation, reports with CSV export (Modules 9, 11, 12).
Phase 7: Complete all automated tests (Section 10), validation review, security review (docs/SECURITY_REVIEW.md), error pages, logging, responsive polish. Fix every gap found.
Phase 8: Docker and Docker Compose; if Docker works, build and run it for real (`docker compose up --build -d`), confirm the web container is healthy, migrations ran, the admin user was seeded, /health returns 200 and the site loads at http://localhost:8080; if Docker does not work, mark verification as PENDING.
Phase 9: GitHub Actions workflow and docs/DEPLOYMENT.md.
Phase 10: Final polish: README, ER diagram, testing report template, full regression pass through every module, cleanup, search the whole repository for secrets (passwords, keys, connection strings) and remove any.

=====================================================
SECTION 12. FINAL OUTPUT (after Phase 10)
=====================================================
Create docs/REQUIREMENTS_CHECKLIST.md: every requirement of Sections 4 to 10 and the 12 modules with status (Done / Partly / Not done) and the file or page that satisfies it. Fix anything not done if you can.
Create docs/FINAL_REPORT.md: what was built, how to run it, how many commits and branches exist (run git log and git branch to count), test results, known limitations.
Create docs/HUMAN_TODO.md: a numbered checklist of everything only I can do, with exact names and no real values: install or fix Docker if verification is pending, create the GitHub repository and push (git remote add origin ... ; git push -u origin main ; git push origin --all), create .env, create the Azure resource group, Azure SQL database and App Service (Linux, container, B1), set the Azure app settings and connection string listed in Section 10, download the publish profile, create the GitHub secret AZURE_WEBAPP_PUBLISH_PROFILE and variables AZURE_WEBAPP_NAME and AZURE_WEBAPP_URL, create the GitHub environment "production" with required reviewers, make the GHCR package public, apply the migration SQL script to Azure SQL after a backup, approve the deployment, take the screenshots required by the assignment, fill docs/TESTING_REPORT.md, write the report.
Then send me a short final message: which phases are done, anything pending or blocked, and the first three commands I should run to start the app.

NOW START: save this message to docs/PROJECT_SPEC.md, create docs/PROGRESS.md, then run Phase 0 through Phase 10 in order without stopping.


Only proceed if you can do all the things mentioned in this document by yourself. And if there are some things that you need my assistance in, first mention them and then proceed to the things you can automatically do by yourself. And if there is nothing you need my help with, just go ahead and complete the project and tell me it's all done.