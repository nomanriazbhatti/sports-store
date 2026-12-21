# Phase 6 Learning Guide — Admin Dashboard, Orders, Reviews & CSV Reports

## 1. Plain-English Overview
In Phase 6, we built the **business operations & analytics suite** for ArenaFit:
- **Admin Dashboard (`DashboardController`):** Shows 5 KPI cards (Total Sales from Delivered orders, Total Orders, Pending Orders, Active Products, Total Customers), a **Chart.js** bar chart of orders over the last 7 days, a Low-Stock alert list (`<= 5`), and Recent Orders.
- **Admin Order Management (`Admin/OrdersController`):** Admins can filter orders by status, date range, or order number, inspect items and delivery address, and advance orders through valid transitions (`Pending -> Confirmed -> Processing -> Shipped -> Delivered`, or `Cancelled` up to `Processing`).
- **Verified Customer Reviews & Moderation (`ReviewsController`, `Admin/ReviewsController`):** Only customers who have a `Delivered` order containing the product can submit a review (once per product). Admins can hide/show (`IsApproved`) or delete reviews.
- **Sales & Order Reports with CSV Export (`Admin/ReportsController`):** 4 filterable reports (Daily Sales, Product-Wise Sales, Order Status Summary, Customer Order History), each with a **Download CSV** button.

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `src/SportsStore.Web/ViewModels/AdminOpsViewModels.cs` | ViewModels for Dashboard KPIs, Admin Order filters, Review submission, and Reports |
| `src/SportsStore.Web/Services/IReviewService.cs` & `ReviewService.cs` | Review eligibility check (Delivered order + 1 per product) and admin moderation |
| `src/SportsStore.Web/Services/IAdminOperationsService.cs` & `AdminOperationsService.cs` | Dashboard metrics, Admin order queries, 4 reports, and safe CSV builder |
| `src/SportsStore.Web/Controllers/ReviewsController.cs` | `[Authorize]` POST endpoint for eligible customers to submit a review |
| `src/SportsStore.Web/Areas/Admin/Controllers/*.cs` | `DashboardController`, `OrdersController`, `ReviewsController`, `ReportsController` |
| `src/SportsStore.Web/Areas/Admin/Views/**/*` | Dashboard (Chart.js), Orders filter/details, Reviews moderation, and Reports + CSV views |

---

## 3. Key Concepts Explained Simply

- **Verified Purchase Reviews:** Before saving a review, `ReviewService.IsEligibleToReviewAsync` checks that the user has a `Delivered` order with that product and hasn't reviewed it yet (backed by a unique index on `(ProductId, UserId)`).
- **CSV Formula Injection Prevention:** `EscapeCsv` prefixes values starting with `=`, `+`, `-`, or `@` with a single quote `'` and quotes fields containing commas/newlines so Excel never executes user-entered text as a formula.
- **Chart.js Integration:** The server passes the last 7 days' labels and order counts via `data-*` attributes, and Chart.js (loaded from `cdn.jsdelivr.net`) renders a clean bar chart.

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: How do you ensure only real buyers can review a product?**
   **A:** `ReviewService.IsEligibleToReviewAsync` queries `Orders` where `UserId == currentUserId && Status == Delivered` and checks if any `OrderItem` belongs to that product.
2. **Q: What happens to Payment status when an admin marks an order as Delivered?**
   **A:** `OrderService.UpdateOrderStatusAsync` automatically sets `Payment.Status = Paid` and records `PaidAtUtc = DateTime.UtcNow`.
3. **Q: Can an admin cancel an order that has already been Shipped or Delivered?**
   **A:** No. `AllowedTransitions` only permits `Cancelled` from `Pending`, `Confirmed`, or `Processing`.
4. **Q: How does Total Sales on the Dashboard avoid counting cancelled or uncollected orders?**
   **A:** It sums `TotalAmount` only for orders where `Status == OrderStatus.Delivered`.
5. **Q: How does CSV export work without a third-party Excel library?**
   **A:** `AdminOperationsService.BuildCsv` formats standard RFC-4180 CSV with proper escaping and returns it via `File(Encoding.UTF8.GetBytes(csv), "text/csv", fileName)`.

---

## 5. Manual Test Script
1. Log in as Admin and open `/Admin/Dashboard` -> verify the 5 KPI cards, Chart.js bar chart, Low-Stock list, and Recent Orders.
2. Open **Orders**, filter by status or order number, click **Manage** on a `Pending` order, and advance it to `Confirmed` -> `Processing` -> `Shipped` -> `Delivered` (confirm Payment becomes `Paid`).
3. Log in as `demo@example.com` (who has a `Delivered` order), open a product from that order, and submit a review; then log in as Admin -> **Reviews** and test **Hide** / **Show**.
4. Open **Reports & CSV**, set a date range, and click **Download CSV** on Daily Sales and Product-Wise Sales to verify valid `.csv` files download.
