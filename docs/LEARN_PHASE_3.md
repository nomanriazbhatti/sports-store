# Phase 3 Learning Guide — Admin Catalog, Image Uploads & Inventory

## 1. Plain-English Overview
In Phase 3, we built the **Admin Area** for managing ArenaFit's product catalog and warehouse stock:
- **Admin Area & Base Controller (`AdminBaseController`):** All admin controllers live under `Areas/Admin` and inherit `[Area("Admin")]` + `[Authorize(Roles = "Admin")]` so customers or guests can never access admin pages.
- **Categories & Brands (`CategoriesController`, `BrandsController`):** Admins can create parent and child categories, edit them, and safely delete unused ones (deleting a category that still has products or subcategories is blocked with a friendly error).
- **Products, Variants & Secure Image Uploads (`ProductsController`, `ImageUploadService`):** Admins can create/edit products with a primary image and extra gallery images, add/edit/delete variants (SKU, label, price override), and soft-delete products that have order history (`IsActive = false`). Uploaded images are checked for extension, 2 MB limit, and **magic bytes** (file signature) and saved with random GUID names under `UploadPath` (`/uploads`).
- **Inventory & Stock Audit Log (`InventoryController`, `InventoryService`):** Admins can view stock levels across all variants, filter low-stock items (`<= 5`), apply manual stock adjustments (`+10`, `-2`), and view the complete `StockMovement` audit history per variant.

---

## 2. Files Created or Changed

| File | Purpose |
| :--- | :--- |
| `src/SportsStore.Web/Services/IImageUploadService.cs` & `ImageUploadService.cs` | Validates image extension, 2 MB size, and magic bytes; saves GUID-named files to `UploadPath` |
| `src/SportsStore.Web/Program.cs` | Serves `UploadPath` at `/uploads` via `PhysicalFileProvider` |
| `src/SportsStore.Web/ViewModels/AdminCatalogViewModels.cs` | ViewModels for Categories, Brands, Products, Variants, and Inventory |
| `src/SportsStore.Web/Services/IAdminCatalogService.cs` & `AdminCatalogService.cs` | Business logic for Category, Brand, Product, Image, and Variant CRUD + soft delete |
| `src/SportsStore.Web/Services/IInventoryService.cs` & `InventoryService.cs` | Stock listing, low-stock filter, manual adjustments, and `StockMovement` history |
| `src/SportsStore.Web/Areas/Admin/Controllers/*.cs` | `AdminBaseController`, `DashboardController` (stub), `CategoriesController`, `BrandsController`, `ProductsController`, `InventoryController` |
| `src/SportsStore.Web/Areas/Admin/Views/**/*` | Admin sidebar layout and Razor views for Categories, Brands, Products, Variants, and Inventory |

---

## 3. Key Concepts Explained Simply

- **MVC Areas:** An `Area` (`Areas/Admin`) groups all admin controllers and views into their own folder and URL prefix (`/Admin/Products`), keeping customer and admin code cleanly separated.
- **Magic Bytes Validation:** Checking only `.jpg` in a filename is unsafe because someone could rename `virus.exe` to `virus.jpg`. Reading the first few bytes of the file (`FF D8 FF` for JPEG, `89 50 4E 47` for PNG, `RIFF...WEBP` for WebP) verifies it is a real image.
- **Soft Delete:** Products that have already been ordered cannot be erased from the database without breaking historical order records. Setting `IsActive = false` hides them from the storefront while preserving order history.
- **Audit Trail (`StockMovement`):** Instead of just overwriting `StockQuantity`, every change writes a `StockMovement` row recording who changed it, when, by how much, and why.

---

## 4. 5 Likely Instructor Questions & Model Answers

1. **Q: How do you secure uploaded product images?**
   **A:** `ImageUploadService` allows only `.jpg/.jpeg/.png/.webp`, enforces a 2 MB max, verifies the file's magic bytes, generates a random `Guid` filename (ignoring the user's filename to prevent path traversal), and stores files in `UploadPath` served via `PhysicalFileProvider`.
2. **Q: What happens when an admin deletes a product that has already been ordered?**
   **A:** `AdminCatalogService.DeleteProductAsync` checks `OrderItems` and `StockMovements`. If any exist, it sets `product.IsActive = false` (soft delete) and shows a message explaining that the product was deactivated instead of permanently removed.
3. **Q: Why put `[Authorize(Roles = "Admin")]` on `AdminBaseController`?**
   **A:** Every Admin controller inherits from `AdminBaseController`, so it's impossible to accidentally leave an admin endpoint unprotected.
4. **Q: Why can't you delete a category that has products?**
   **A:** Because `CategoryConfiguration` uses `DeleteBehavior.Restrict`, and `AdminCatalogService.DeleteCategoryAsync` checks for child categories and products first and returns a friendly error message.
5. **Q: How is `StockQuantity` kept accurate when an admin adjusts stock?**
   **A:** `InventoryService.AdjustStockAsync` validates that the new stock is `>= 0`, updates `ProductVariant.StockQuantity`, and inserts a `StockMovement` row with `Reason = ManualAdjustment` and `CreatedByUserId`.

---

## 5. Manual Test Script
1. Log in as Admin (`admin@arenafit.pk` / your configured password) and click **Admin Panel** in the navbar.
2. Go to **Categories** -> **New Category**, create a test category, then edit it and delete it. Try deleting *Cricket* (which has products/children) and confirm it blocks with a friendly error.
3. Go to **Products & Variants** -> **Add Product**, upload a `.jpg`/`.png` image, set initial stock, and save.
4. On the **Edit Product** page, click **Add Variant** to add a second size/weight variant.
5. Go to **Inventory & Stock**, click **Low Stock Only**, apply a `+5` manual adjustment to a variant, and click **Log** to inspect its `StockMovement` history.
