# Testing Report — ArenaFit

> **Automated Test Run:** `dotnet test SportsStore.sln` — **19 Passed, 0 Failed, 0 Skipped** (in-memory SQLite relational DB).
> Manual UI/browser and Azure deployment rows are pre-filled templates for your live verification.

| ID | Module | Description | Steps | Expected Result | Actual Result | Status |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| TC-01 | M1 Auth | Register & Login | Submit Register form with valid password -> Login | Account created with `Customer` role; signed in | *(Manual UI test)* | Pending |
| TC-02 | M1 Auth | Lockout after 5 failures | Enter wrong password 5 times | Account locked for 15 minutes | *(Manual UI test)* | Pending |
| TC-03 | M2 Profile | Address CRUD & Pakistani Phone | Add address with invalid phone -> fix to `0300-1234567` | Invalid rejected; valid saved; regex tested (`ValidationAndHelperTests`) | Regex test passed in xUnit | Passed (Unit) |
| TC-04 | M3 Catalog | Image upload magic bytes | Upload `.jpg`/`.png` <= 2MB vs renamed `.txt` | Valid saved with GUID name; invalid rejected | *(Manual UI test)* | Pending |
| TC-05 | M3 Catalog | Soft delete ordered product | Delete product that has existing `OrderItem`s | `IsActive = false`, friendly message shown | *(Manual UI test)* | Pending |
| TC-06 | M4 Category | Block delete if products exist | Delete category with products/children | Blocked by `DeleteBehavior.Restrict` | `ForeignKey_Restrict_PreventsDeletingCategoryWithProducts` passed | Passed (Auto) |
| TC-07 | M5 Storefront | Search, filter, sort, paging | Filter by category, price, in-stock, sort | Matching active products paginated (12/page) | HTTP 200 verified on `/`, `/Products`, `/Products/Details/...` | Passed (Smoke) |
| TC-08 | M5/M6 WhatsApp | Order on WhatsApp URL | Build product and cart `wa.me` links | URL-encoded message with `Cash on Delivery` | `WhatsAppHelper_BuildsEncodedProductAndCartUrls` passed | Passed (Auto) |
| TC-09 | M6 Cart | Add/update/remove & stock cap | Add quantity > stock; update; remove | Exceeding stock rejected; valid updates succeed | `AddUpdateRemove_EnforcesStockValidation` passed | Passed (Auto) |
| TC-10 | M6 Cart | Delivery fee & free threshold | Subtotal 8,000 vs 10,000 | Rs. 250 below 10,000; Rs. 0 at >= 10,000 | `CalculateTotals_*` tests passed | Passed (Auto) |
| TC-11 | M7/M8 Orders | Atomic order placement | Place order in transaction | Order `AF-YYYYMMDD-XXXXXX`, stock reduced, `StockMovement` written, cart emptied | `PlaceOrder_ReducesStock_WritesStockMovement_AndEmptiesCart` passed | Passed (Auto) |
| TC-12 | M7/M8 Orders | Insufficient stock rollback | Checkout when 1 line lacks stock | Transaction rolls back; zero orders/movements saved | `PlaceOrder_FailsAtomically_WhenStockInsufficient` passed | Passed (Auto) |
| TC-13 | M7 Orders | Customer cancel Pending order | Cancel `Pending` order | Status `Cancelled`, payment `Cancelled`, stock restored | `CancelOrder_RestoresStock_AndUpdatesPayment` passed | Passed (Auto) |
| TC-14 | M7 Orders | Invalid status transition | Attempt `Pending -> Delivered` or `Delivered -> Cancelled` | Rejected with friendly message | `UpdateOrderStatus_RejectsInvalidTransitions` passed | Passed (Auto) |
| TC-15 | M11 Reviews | Review eligibility | Attempt review before `Delivered`, then after, then twice | Allowed only once after `Delivered` order | `AddReview_RequiresDeliveredOrder_AndAllowsOnlyOncePerProduct` passed | Passed (Auto) |
| TC-16 | Validation | Negative price & invalid rating | Validate `ProductFormViewModel`, `VariantFormViewModel`, `CreateReviewViewModel` | DataAnnotations catch negative prices/stock and out-of-range ratings | `ValidationAndHelperTests` passed | Passed (Auto) |
| TC-17 | Database | Unique indexes & EF snapshot | Duplicate slug/SKU; `HasPendingModelChanges()` | `DbUpdateException` thrown; zero pending changes | `DatabaseConstraintTests` passed | Passed (Auto) |
| TC-18 | Docker | Compose build & `/health` | `docker compose up --build -d` -> `GET /health` | Containers healthy; `/health` returns `200 Healthy` | `DOCKER HEALTH: 200 Healthy \| HOME: 200` | Passed (Auto) |
| TC-19 | Azure | Production deploy & smoke test | Push to `main` -> approve `production` -> curl `/health` | App Service responds HTTP 200 | *(Pending Azure setup)* | Pending |
