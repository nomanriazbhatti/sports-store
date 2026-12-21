# Phase 4 Learning Guide — Storefront, Search, Filters & Product Details

## 1. Plain-English Overview
In Phase 4, we built the **public customer storefront** for ArenaFit:
- **Home Page (`HomeController.Index`):** Displays the ArenaFit hero banner (highlighting Cash on Delivery and free delivery at Rs. 10,000+), the 8 featured parent categories, newest arrivals, and top-rated gear.
- **Product Listing & Search (`ProductsController.Index`):** Supports searching by keyword, filtering by category (including all child subcategories), brand, goal tag, price range, and "in stock only", plus sorting (newest, price low-to-high, price high-to-low, top rated) and 12-per-page pagination with breadcrumbs.
- **Product Details (`ProductsController.Details`):** Displays an interactive image gallery, clickable variant chips that dynamically update price, SKU, stock status (`In stock` / `Only N left` / `Out of stock`), and the green **Order on WhatsApp** button with a URL-encoded pre-filled order message, plus approved customer reviews and related products.

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `src/SportsStore.Web/ViewModels/StorefrontViewModels.cs` | ViewModels for product cards, home page, filterable product list, and product details |
| `src/SportsStore.Web/Services/IStorefrontService.cs` & `StorefrontService.cs` | Queries active products, category trees, effective prices, ratings, and WhatsApp URLs |
| `src/SportsStore.Web/Infrastructure/ServiceCollectionExtensions.cs` | Registers `IStorefrontService` in DI |
| `src/SportsStore.Web/Controllers/HomeController.cs` | Public home page and error action |
| `src/SportsStore.Web/Controllers/ProductsController.cs` | Public product listing and slug-based product details (`/Products/Details/{slug}`) |
| `src/SportsStore.Web/Views/Shared/_ProductCard.cshtml` | Reusable product card partial with image, rating stars, PKR price, and Out of Stock badge |
| `src/SportsStore.Web/Views/Home/Index.cshtml` | Hero banner, category tiles, newest arrivals, and top-rated sections |
| `src/SportsStore.Web/Views/Products/Index.cshtml` | Breadcrumbs, sidebar filter form, sort dropdown, product grid, and pagination |
| `src/SportsStore.Web/Views/Products/Details.cshtml` | Gallery, variant chips JS, Add to Cart form, Order on WhatsApp button, reviews, related products |

---

## 3. Key Concepts Explained Simply

- **Slug-Based URLs:** Instead of `/Products/Details/1`, we use `/Products/Details/ca-plus-15000-bat`, which is cleaner, readable, and SEO-friendly.
- **Parent + Child Category Filtering:** When a customer clicks a parent category like *Cricket*, `StorefrontService` collects both *Cricket*'s ID and all its child category IDs (*Cricket Bats*, *Cricket Balls*, *Protective Gear*) so every relevant product appears.
- **Partial Views (`_ProductCard.cshtml`):** Lets us reuse the exact same product card design on the Home page, Shop All page, and Related Products section without duplicating HTML.
- **Safe `data-*` Attributes for JS:** Passing product metadata via `data-*` attributes and `encodeURIComponent` avoids `Html.Raw` and prevents XSS injection.

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: Why do you filter by `PriceOverride ?? BasePrice` instead of only `BasePrice`?**
   **A:** A variant (e.g., *20 kg Dumbbell Pair*) can override the product's base price, so the storefront always calculates the effective variant price.
2. **Q: How does clicking a variant chip update the WhatsApp button without a page reload?**
   **A:** Each variant button stores `data-price`, `data-stock`, `data-sku`, and `data-variant-label` attributes. JavaScript listens for clicks and updates the DOM and `encodeURIComponent` WhatsApp URL immediately.
3. **Q: Why is pagination set to 12 products per page?**
   **A:** 12 divides evenly into 2, 3, and 4-column Bootstrap grids, and keeps page queries fast.
4. **Q: How do you prevent inactive or soft-deleted products from showing up in search?**
   **A:** `StorefrontService` filters `.Where(p => p.IsActive && p.Category.IsActive)` on every storefront query.
5. **Q: How does the "Order on WhatsApp" button work?**
   **A:** It opens `https://wa.me/923006991887?text=...` with a URL-encoded message containing the product name, selected variant, quantity, price, `Payment: Cash on Delivery`, and the product link.

---

## 5. Manual Test Script
1. Open `/` and confirm the Hero banner, 8 category tiles, Newest Arrivals, and Top Rated Gear render with `Rs.` prices and SVG images.
2. Click **Cricket** to open `/Products?category=cricket`; verify breadcrumbs show `Home > Shop All > Cricket`.
3. Test filters: check **In stock only**, set a Min/Max price, change Sort to **Price: Low to High**, and click **Apply Filters**.
4. Open a multi-variant product (e.g., *ArenaFit Hex Rubber Dumbbell (Pair)*).
5. Click different weight chips (`5 kg Pair`, `10 kg Pair`, `20 kg Pair`) and verify the price, SKU, stock badge (`Only 4 left`), and the **Order on WhatsApp** link URL update dynamically.
