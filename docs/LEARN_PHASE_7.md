# Phase 7 Learning Guide — Automated Testing, Validation & Security Review

## 1. Plain-English Overview
In Phase 7, we hardened ArenaFit for production and completed our automated xUnit test suite:
- **Custom 404 & 500 Error Pages (`Program.cs` & `Error.cshtml`):** Added `UseStatusCodePagesWithReExecute` and `UseExceptionHandler` so users see friendly ArenaFit error pages instead of raw stack traces.
- **Production Security Headers:** Added `X-Content-Type-Options: nosniff`, `X-Frame-Options: SAMEORIGIN`, and `Referrer-Policy` in Production.
- **Full Automated Test Suite:** Added `ReviewServiceTests`, `ValidationAndHelperTests`, and `DatabaseConstraintTests` covering review eligibility, ViewModel validation (negative prices, invalid ratings, Pakistani phone regex), WhatsApp URL encoding, PKR formatting, unique indexes, `DeleteBehavior.Restrict`, and an EF Core snapshot check (`HasPendingModelChanges() == false`).
- **Security Audit (`docs/SECURITY_REVIEW.md`):** Documented every controller action, its authorization policy, anti-forgery protection, and IDOR/ownership checks.

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `src/SportsStore.Web/Program.cs` | Added `UseStatusCodePagesWithReExecute` and Production security headers |
| `src/SportsStore.Web/Views/Shared/Error.cshtml` | Friendly 404 and 500 error page without stack traces |
| `tests/SportsStore.Tests/ReviewServiceTests.cs` | Tests review eligibility (Delivered order required, 1 review per product) |
| `tests/SportsStore.Tests/ValidationAndHelperTests.cs` | Tests ViewModel validation attributes, `WhatsAppHelper`, and `PriceHelper` |
| `tests/SportsStore.Tests/DatabaseConstraintTests.cs` | Tests unique indexes, `Restrict` foreign key, and EF Core pending model changes |
| `docs/SECURITY_REVIEW.md` | Complete controller action authorization and anti-forgery audit |

---

## 3. Key Concepts Explained Simply

- **`UseStatusCodePagesWithReExecute`:** When a user visits a non-existent URL (like `/Products/Details/does-not-exist`), ASP.NET Core re-executes `/Home/Error?statusCode=404` internally so the user gets a clean 404 page while keeping the HTTP 404 status code.
- **In-Memory SQLite Testing:** Gives each test a fast, isolated relational database that still enforces `UNIQUE` indexes, `CHECK` constraints, and `FOREIGN KEY` delete rules—unlike EF Core's `InMemory` provider which ignores relational constraints.
- **`HasPendingModelChanges()`:** Checks that `AppDbContext` matches `AppDbContextModelSnapshot` so we never forget to generate an EF Core migration after changing an entity.

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: Why did you use SQLite in-memory instead of EF Core's `UseInMemoryDatabase` for tests?**
   **A:** Because `UseInMemoryDatabase` is not a relational database and ignores unique indexes, foreign keys (`DeleteBehavior.Restrict`), and transactions. SQLite enforces real relational constraints.
2. **Q: How are CSRF attacks prevented across the site?**
   **A:** `AutoValidateAntiforgeryTokenAttribute` is registered globally in `Program.cs`, and all state-changing actions use `POST`.
3. **Q: What happens if an unhandled exception occurs in Production?**
   **A:** `UseExceptionHandler("/Home/Error")` logs the error with `ILogger` and shows `Error.cshtml` with a request reference ID, hiding stack traces.
4. **Q: How do you test ViewModel validation in unit tests?**
   **A:** Using `System.ComponentModel.DataAnnotations.Validator.TryValidateObject` with `validateAllProperties: true`.
5. **Q: Which security headers did you add for Production?**
   **A:** `X-Content-Type-Options: nosniff`, `X-Frame-Options: SAMEORIGIN`, and `Referrer-Policy: strict-origin-when-cross-origin`, plus HSTS.

---

## 5. Manual Test Script
1. Run `dotnet test` and confirm all 18 tests pass.
2. Navigate to a non-existent URL (e.g., `/Products/Details/missing-item`) and confirm a friendly 404 page appears.
3. Try opening `/Admin/Dashboard` while logged out or logged in as a `Customer` -> confirm redirect to Login or Access Denied.
4. Review `docs/SECURITY_REVIEW.md` and verify every `POST` action uses a `<form method="post">` with anti-forgery token.
