# Security Review — ArenaFit (SportsStore)

## 1. Global Security Controls
- **Anti-Forgery (CSRF):** Global `AutoValidateAntiforgeryTokenAttribute` registered in `Program.cs` enforces anti-forgery token validation on every `POST` action. All state-changing operations use `POST` (never `GET`).
- **Authentication & Cookies:** ASP.NET Core Identity with 8+ char password policy (upper, lower, digit), 5-attempt lockout (15 minutes), `HttpOnly = true`, `SameSite = Lax`, `SecurePolicy = SameAsRequest` (honouring `X-Forwarded-Proto` via `UseForwardedHeaders`).
- **XSS Prevention:** All Razor views use `@` HTML encoding; zero `Html.Raw` calls with user data.
- **SQL Injection Prevention:** EF Core LINQ queries only (parameterised SQL); zero raw concatenated SQL.
- **File Upload Hardening:** `ImageUploadService` restricts extensions to `.jpg/.jpeg/.png/.webp`, caps size at 2 MB, verifies magic bytes, and saves under a random GUID filename in `UploadPath`.
- **Production Headers & Error Handling:** `UseExceptionHandler("/Home/Error")`, `UseStatusCodePagesWithReExecute`, `UseHsts()`, `X-Content-Type-Options: nosniff`, `X-Frame-Options: SAMEORIGIN`, `Referrer-Policy: strict-origin-when-cross-origin` in Production.

---

## 2. Controller Action Authorization & Anti-Forgery Matrix

| Controller | Action | HTTP | Authorization | Anti-Forgery | Ownership / Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `HomeController` | `Index`, `Privacy`, `Error` | GET | `[AllowAnonymous]` | N/A (GET) | Public storefront home & friendly 404/500 |
| `ProductsController` | `Index`, `Details` | GET | `[AllowAnonymous]` | N/A (GET) | Filters `IsActive` products/categories only |
| `AccountController` | `Register`, `Login`, `AccessDenied` | GET | `[AllowAnonymous]` | N/A (GET) | Open-redirect check via `Url.IsLocalUrl` |
| `AccountController` | `Register`, `Login` | POST | `[AllowAnonymous]` | Global Filter | `lockoutOnFailure: true`, checks `IsActive` |
| `AccountController` | `Logout` | POST | `[Authorize]` | Global Filter | POST-only sign-out |
| `ProfileController` | `Index`, `ChangePassword`, `AddAddress`, `EditAddress` | GET | `[Authorize]` | N/A (GET) | Scoped to `CurrentUserId`; IDOR check on address |
| `ProfileController` | `Index`, `ChangePassword`, `AddAddress`, `EditAddress`, `DeleteAddress`, `SetDefaultAddress` | POST | `[Authorize]` | Global Filter | Scoped to `CurrentUserId`; `Address.UserId == CurrentUserId` |
| `CartController` | `Index` | GET | `[Authorize]` | N/A (GET) | Scoped to `CurrentUserId` |
| `CartController` | `Add`, `UpdateQuantity`, `Remove` | POST | `[Authorize]` | Global Filter | Server-side stock check; scoped to `CurrentUserId` |
| `OrdersController` | `Index`, `Details`, `Checkout`, `Confirmation` | GET | `[Authorize]` | N/A (GET) | Scoped to `CurrentUserId`; `Order.UserId == CurrentUserId` |
| `OrdersController` | `Checkout`, `Cancel` | POST | `[Authorize]` | Global Filter | Transactional; server-side price & stock; `Pending` cancel only |
| `ReviewsController` | `Create` | POST | `[Authorize]` | Global Filter | Requires `Delivered` order containing product; 1 per product |
| `Admin/DashboardController` | `Index` | GET | `[Authorize(Roles = "Admin")]` | N/A (GET) | Inherited from `AdminBaseController` |
| `Admin/CategoriesController` | `Index`, `Create`, `Edit` | GET | `[Authorize(Roles = "Admin")]` | N/A (GET) | Admin-only |
| `Admin/CategoriesController` | `Create`, `Edit`, `Delete` | POST | `[Authorize(Roles = "Admin")]` | Global Filter | Delete blocked if products/children exist |
| `Admin/BrandsController` | `Index`, `Create`, `Edit` | GET | `[Authorize(Roles = "Admin")]` | N/A (GET) | Admin-only |
| `Admin/BrandsController` | `Create`, `Edit`, `Delete` | POST | `[Authorize(Roles = "Admin")]` | Global Filter | Delete blocked if products exist |
| `Admin/ProductsController` | `Index`, `Create`, `Edit`, `AddVariant`, `EditVariant` | GET | `[Authorize(Roles = "Admin")]` | N/A (GET) | Admin-only |
| `Admin/ProductsController` | `Create`, `Edit`, `Delete`, `DeleteImage`, `AddVariant`, `EditVariant`, `DeleteVariant` | POST | `[Authorize(Roles = "Admin")]` | Global Filter | Soft-deletes products with order/stock history |
| `Admin/InventoryController` | `Index`, `History` | GET | `[Authorize(Roles = "Admin")]` | N/A (GET) | Admin-only |
| `Admin/InventoryController` | `Adjust` | POST | `[Authorize(Roles = "Admin")]` | Global Filter | Prevents negative stock; writes `StockMovement` |
| `Admin/OrdersController` | `Index`, `Details` | GET | `[Authorize(Roles = "Admin")]` | N/A (GET) | Admin-only |
| `Admin/OrdersController` | `UpdateStatus` | POST | `[Authorize(Roles = "Admin")]` | Global Filter | Enforces `AllowedTransitions` state machine |
| `Admin/ReviewsController` | `Index` | GET | `[Authorize(Roles = "Admin")]` | N/A (GET) | Admin-only |
| `Admin/ReviewsController` | `ToggleApproval`, `Delete` | POST | `[Authorize(Roles = "Admin")]` | Global Filter | Admin-only |
| `Admin/ReportsController` | `Index`, `ExportCsv` | GET | `[Authorize(Roles = "Admin")]` | N/A (GET) | Read-only reports & CSV formula-injection escaping |
