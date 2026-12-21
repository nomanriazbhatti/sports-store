# Phase 5 Learning Guide — Cart, Checkout, COD Orders & Inventory Automation

## 1. Plain-English Overview
In Phase 5, we built the complete **shopping cart, checkout, Cash on Delivery ordering, and automatic inventory management** flow:
- **Shopping Cart (`CartController`, `CartService`, `CartBadgeViewComponent`):** Logged-in customers can add items, update quantities, and remove items. Every cart load re-checks live stock and warns if stock dropped, calculates subtotal + Rs. 250 delivery (free at Rs. 10,000+), updates the navbar badge, and builds a green **Order on WhatsApp** button listing all cart items, delivery fee, and total.
- **Checkout & Atomic Order Placement (`OrdersController`, `OrderService`):** Customers select a saved address or enter a new Pakistani address, confirm Cash on Delivery, and place their order inside **one database transaction**. Stock is re-checked, `Order` + `OrderItem`s + `Payment` (`Pending`) + `OrderStatusHistory` are created, `ProductVariant.StockQuantity` is reduced, `StockMovement` (`Sale`) rows are written, and the cart is cleared.
- **Order History & Cancellation:** Customers can view their orders, inspect the status timeline, and cancel their own `Pending` orders (which restores stock and marks payment `Cancelled`).
- **Automated xUnit Tests (`CartServiceTests`, `OrderServiceTests`):** Tested cart stock validation, delivery threshold math, atomic order placement, insufficient-stock rollback, cancellation stock restoration, and invalid status transition rejection against an in-memory SQLite database.

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `src/SportsStore.Web/ViewModels/CartOrderViewModels.cs` | ViewModels for cart items, cart totals/WhatsApp URL, and checkout address selection |
| `src/SportsStore.Web/Services/ICartService.cs` & `CartService.cs` | Cart CRUD, live stock re-validation, delivery fee calculation, and WhatsApp cart URL |
| `src/SportsStore.Web/Services/IOrderService.cs` & `OrderService.cs` | Transactional `PlaceOrderAsync`, unique `AF-YYYYMMDD-XXXXXX` generator, status state machine, and cancellation |
| `src/SportsStore.Web/Controllers/CartController.cs` | `[Authorize]` endpoints for viewing cart, adding, updating quantity, and removing items |
| `src/SportsStore.Web/Controllers/OrdersController.cs` | `[Authorize]` endpoints for Checkout, Confirmation, My Orders, Details, and Cancel |
| `src/SportsStore.Web/Infrastructure/ViewComponents/CartBadgeViewComponent.cs` | Live cart item count badge in the navbar |
| `src/SportsStore.Web/Views/Cart/Index.cshtml` & `Views/Orders/*.cshtml` | Razor views for Cart, Checkout, Confirmation, Order History, and Order Details timeline |
| `tests/SportsStore.Tests/TestDatabase.cs`, `CartServiceTests.cs`, `OrderServiceTests.cs` | In-memory SQLite xUnit tests for CartService and OrderService |

---

## 3. Key Concepts Explained Simply

- **Database Transaction (`BeginTransactionAsync`):** Ensures placing an order is "all-or-nothing". If the 3rd item in your cart runs out of stock, the whole transaction rolls back so no partial order or missing stock ever occurs.
- **Execution Strategy (`CreateExecutionStrategy`):** Required by EF Core when `EnableRetryOnFailure` is enabled so user-managed transactions work safely with transient retries.
- **Optimistic Concurrency (`DbUpdateConcurrencyException`):** If two shoppers buy the last item simultaneously, `RowVersion` detects the conflict and rolls back the second order with a friendly message.
- **State Machine (`AllowedTransitions`):** Enforces that orders only move `Pending -> Confirmed -> Processing -> Shipped -> Delivered` (or `Cancelled` from `Pending/Confirmed/Processing`).

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: How do you guarantee prices aren't tampered with in the browser during checkout?**
   **A:** The checkout form does not send prices at all. `OrderService.PlaceOrderAsync` reads `PriceOverride ?? BasePrice` directly from the database on the server.
2. **Q: What happens if stock runs out between adding to cart and clicking "Place Order"?**
   **A:** `PlaceOrderAsync` re-checks `v.StockQuantity < item.Quantity` inside the database transaction, rolls back, and tells the customer exactly which item has insufficient stock.
3. **Q: Why do you copy the delivery address fields onto `Order`?**
   **A:** So editing or deleting a saved address in Profile later never alters historical orders.
4. **Q: What happens when a customer cancels a `Pending` order?**
   **A:** `CancelCustomerOrderAsync` verifies ownership and `Status == Pending`, changes status to `Cancelled`, sets `Payment.Status = Cancelled`, restores `StockQuantity` on every variant, and logs a `StockMovement` (`Cancellation`).
5. **Q: How does delivery fee calculation work?**
   **A:** `CartService.CalculateTotals` reads `DeliveryFee` (Rs. 250) and `FreeDeliveryThreshold` (Rs. 10,000) from `StoreOptions`. Orders >= Rs. 10,000 get Rs. 0 delivery.

---

## 5. Manual Test Script
1. Log out (if logged in) and click **Add to Cart** on a product -> verify you are redirected to `/Account/Login` and back.
2. Add a product under Rs. 10,000 to your cart; verify delivery fee shows **Rs. 250** and the green **Order on WhatsApp** button is present.
3. Increase quantity until subtotal >= Rs. 10,000; verify delivery fee changes to **FREE**.
4. Click **Proceed to Checkout**, select or enter a delivery address, and click **Place Order (Cash on Delivery)**.
5. Verify the Confirmation page shows an `AF-YYYYMMDD-XXXXXX` order number and **Payment Status: Pending**.
6. Open **My Orders** -> **View**, and click **Cancel Order**; verify status becomes **Cancelled** and stock is restored.
