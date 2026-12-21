# Phase 2 Learning Guide — Identity, Auth, Profile, Addresses & Layout

## 1. Plain-English Overview
In Phase 2, we built **user accounts, security, and the shared ArenaFit look-and-feel**:
- **Registration & Login (`AccountController`):** Customers can register (getting the `Customer` role and a `CustomerProfile` automatically), log in with "Remember me" and `returnUrl` support, lock out after 5 failed password attempts, and log out safely via `POST`.
- **Profile & Addresses (`ProfileController` + `ProfileService`):** Logged-in users can update their personal details, change their password, and manage multiple Pakistani delivery addresses (add, edit, delete, set default). Every address query filters by `UserId == CurrentUserId` so no user can ever access or modify another user's address (IDOR protection).
- **ArenaFit Layout & Styling (`_Layout.cshtml` & `site.css`):** Dark navy (`#0b1b33`) header and footer, orange (`#ff6a1a`) accent buttons, Bootstrap 5 + Bootstrap Icons, `TempData` flash messages, and footer contact details (phone `tel:`, WhatsApp `wa.me`, email `mailto:`) loaded dynamically from `appsettings.json` via `IOptions<StoreOptions>`.
- **Shared Helpers:** `PriceHelper.FormatPkr` formats all PKR prices consistently (`Rs. 12,500`), and `WhatsAppHelper` builds URL-encoded `wa.me` links.

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `src/SportsStore.Web/Infrastructure/Helpers/PriceHelper.cs` | Single helper formatting PKR amounts as `Rs. 12,500` |
| `src/SportsStore.Web/Infrastructure/Helpers/WhatsAppHelper.cs` | Builds URL-encoded `https://wa.me/...` order messages |
| `src/SportsStore.Web/ViewModels/AccountViewModels.cs` | `RegisterViewModel` and `LoginViewModel` with validation attributes |
| `src/SportsStore.Web/ViewModels/ProfileViewModels.cs` | `ProfileViewModel`, `ChangePasswordViewModel`, and `AddressFormViewModel` (with Pakistani phone regex) |
| `src/SportsStore.Web/Services/IProfileService.cs` & `ProfileService.cs` | Business logic for profile updates and user-owned delivery addresses |
| `src/SportsStore.Web/Controllers/AccountController.cs` | Register, Login, Logout (POST), and AccessDenied actions |
| `src/SportsStore.Web/Controllers/ProfileController.cs` | `[Authorize]` controller for profile, password change, and address CRUD |
| `src/SportsStore.Web/Infrastructure/ServiceCollectionExtensions.cs` | Configures Identity cookie security and registers `IProfileService` |
| `src/SportsStore.Web/Program.cs` | Adds global `AutoValidateAntiforgeryTokenAttribute` filter |
| `src/SportsStore.Web/wwwroot/css/site.css` | ArenaFit custom theme (`#0b1b33` navy, `#ff6a1a` orange, cards, chips, timeline) |
| `src/SportsStore.Web/Views/Shared/_Layout.cshtml` | Shared navbar, flash alerts, and dynamic contact footer |
| `src/SportsStore.Web/Views/_ViewImports.cshtml` | Imports ViewModels, Enums, and Helpers for all Razor views |
| `src/SportsStore.Web/Views/Account/*.cshtml` | Register, Login, and AccessDenied views |
| `src/SportsStore.Web/Views/Profile/*.cshtml` | Profile + Addresses dashboard, ChangePassword, and AddressForm views |

---

## 3. Key Concepts Explained Simply

- **ViewModels vs. Entities:** Forms bind to ViewModels (`RegisterViewModel`, `AddressFormViewModel`) instead of database entities (`ApplicationUser`, `Address`). This prevents **over-posting** (an attacker adding `IsActive=true` or `UserId=...` to a form).
- **IDOR Prevention:** Every `ProfileService` address method checks `a.Id == addressId && a.UserId == userId` on the server so changing `?id=5` in the URL cannot expose another customer's address.
- **Global Anti-Forgery (`AutoValidateAntiforgeryTokenAttribute`):** Automatically verifies a hidden CSRF token on every `POST` request, protecting against Cross-Site Request Forgery without repeating `[ValidateAntiForgeryToken]` on every action.
- **`IOptions<StoreOptions>`:** Injects `Store` settings from `appsettings.json` cleanly into views and services instead of hardcoding phone numbers or fees.

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: Why is Logout a `POST` form instead of an `<a>` `GET` link?**
   **A:** State-changing actions must never use `GET` because an external `<img src="/Account/Logout">` could force a user out (CSRF). A `POST` form with an anti-forgery token prevents that.
2. **Q: How do you prevent a user from editing someone else's address by changing the ID in the URL?**
   **A:** `ProfileController` gets `CurrentUserId` from the authenticated `ClaimsPrincipal` (never from the form), and `ProfileService` queries `Where(a => a.Id == id && a.UserId == userId)`.
3. **Q: What happens if someone enters the wrong password 5 times?**
   **A:** Identity's lockout (`MaxFailedAccessAttempts = 5`, `lockoutOnFailure: true`) locks the account for 15 minutes and shows a lockout message.
4. **Q: Why use `Url.IsLocalUrl(returnUrl)` after login?**
   **A:** To prevent **Open Redirect** attacks where a malicious link sends `?returnUrl=https://evil.com`.
5. **Q: Where are the footer phone, WhatsApp, and email stored?**
   **A:** In `appsettings.json` under `"Store"`, bound to `StoreOptions` and injected into `_Layout.cshtml` via `IOptions<StoreOptions>`.

---

## 5. Manual Test Script
1. Run the app and open the home page; verify the dark navy header, orange buttons, and footer with Phone (`0300 6991887`), WhatsApp link, and Email (`acaburewala@gmail.com`).
2. Click **Register**, create a new customer account (try a weak password first to see validation, then a valid 8+ char password with upper/lower/digit).
3. Click your email in the top-right navbar -> **My Profile & Addresses**.
4. Update your phone number (e.g. `0300-1234567`) and favourite sport, and click **Save Profile**.
5. Click **Add Address**, fill in a Lahore/Karachi address, save it, then test **Edit**, **Set Default**, and **Delete**.
6. Click **Logout**, then **Login** with `demo@example.com` / `Demo@1234` (in Development) or your new account.
