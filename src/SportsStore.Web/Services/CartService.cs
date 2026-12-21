using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SportsStore.Web.Data;
using SportsStore.Web.Infrastructure.Helpers;
using SportsStore.Web.Infrastructure.Options;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _db;
    private readonly StoreOptions _store;

    public CartService(AppDbContext db, IOptions<StoreOptions> storeOptions)
    {
        _db = db;
        _store = storeOptions.Value;
    }

    public async Task<CartViewModel> GetCartAsync(string userId)
    {
        var cart = await _db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.ProductVariant)
            .ThenInclude(v => v.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        var vm = new CartViewModel
        {
            FreeDeliveryThreshold = _store.FreeDeliveryThreshold
        };

        if (cart is null || !cart.Items.Any())
        {
            return vm;
        }

        foreach (var item in cart.Items.OrderBy(i => i.Id))
        {
            var variant = item.ProductVariant;
            var product = variant.Product;
            var unitPrice = variant.PriceOverride ?? product.BasePrice;
            var isAvailable = variant.IsActive && product.IsActive && variant.StockQuantity > 0;

            string? warning = null;
            if (!variant.IsActive || !product.IsActive)
            {
                warning = "This item is no longer available.";
            }
            else if (variant.StockQuantity <= 0)
            {
                warning = "Out of stock.";
            }
            else if (item.Quantity > variant.StockQuantity)
            {
                warning = $"Only {variant.StockQuantity} unit(s) left in stock. Please reduce quantity.";
            }

            vm.Items.Add(new CartItemViewModel
            {
                CartItemId = item.Id,
                ProductVariantId = variant.Id,
                ProductName = product.Name,
                ProductSlug = product.Slug,
                VariantLabel = variant.VariantLabel,
                ImagePath = product.PrimaryImagePath,
                UnitPrice = unitPrice,
                Quantity = item.Quantity,
                AvailableStock = variant.StockQuantity,
                IsAvailable = isAvailable,
                StockWarning = warning
            });
        }

        var totals = CalculateTotals(vm.Items.Select(i => (i.UnitPrice, i.Quantity)));
        vm.SubTotal = totals.SubTotal;
        vm.DeliveryFee = totals.DeliveryFee;
        vm.TotalAmount = totals.TotalAmount;

        vm.WhatsAppOrderUrl = WhatsAppHelper.BuildCartOrderUrl(
            _store.WhatsAppNumber,
            vm.Items.Select(i => (i.ProductName, i.VariantLabel, i.Quantity, i.LineTotal)),
            vm.DeliveryFee,
            vm.TotalAmount);

        return vm;
    }

    public async Task<int> GetCartItemCountAsync(string userId)
    {
        return await _db.CartItems
            .Where(ci => ci.Cart.UserId == userId)
            .SumAsync(ci => (int?)ci.Quantity) ?? 0;
    }

    public async Task<(bool Success, string Message)> AddItemAsync(string userId, int productVariantId, int quantity)
    {
        if (quantity < 1)
            return (false, "Quantity must be at least 1.");

        var variant = await _db.ProductVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == productVariantId);

        if (variant is null || !variant.IsActive || !variant.Product.IsActive)
            return (false, "Selected product option is unavailable.");

        if (variant.StockQuantity <= 0)
            return (false, $"{variant.Product.Name} ({variant.VariantLabel}) is out of stock.");

        var cart = await _db.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart is null)
        {
            cart = new Cart { UserId = userId, UpdatedAtUtc = DateTime.UtcNow };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync();
        }

        var existing = cart.Items.FirstOrDefault(i => i.ProductVariantId == productVariantId);
        var targetQty = (existing?.Quantity ?? 0) + quantity;

        if (targetQty > variant.StockQuantity)
        {
            return (false, $"Only {variant.StockQuantity} unit(s) available for {variant.Product.Name} ({variant.VariantLabel}).");
        }

        if (existing is not null)
        {
            existing.Quantity = targetQty;
        }
        else
        {
            _db.CartItems.Add(new CartItem
            {
                CartId = cart.Id,
                ProductVariantId = productVariantId,
                Quantity = quantity
            });
        }

        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, $"Added {variant.Product.Name} ({variant.VariantLabel}) to cart.");
    }

    public async Task<(bool Success, string Message)> UpdateQuantityAsync(string userId, int cartItemId, int quantity)
    {
        if (quantity < 1)
            return (false, "Quantity must be at least 1.");

        var item = await _db.CartItems
            .Include(ci => ci.Cart)
            .Include(ci => ci.ProductVariant)
            .ThenInclude(v => v.Product)
            .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

        if (item is null)
            return (false, "Cart item not found.");

        if (quantity > item.ProductVariant.StockQuantity)
            return (false, $"Only {item.ProductVariant.StockQuantity} unit(s) available in stock.");

        item.Quantity = quantity;
        item.Cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, "Cart updated.");
    }

    public async Task<bool> RemoveItemAsync(string userId, int cartItemId)
    {
        var item = await _db.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

        if (item is null) return false;

        _db.CartItems.Remove(item);
        item.Cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public (decimal SubTotal, decimal DeliveryFee, decimal TotalAmount) CalculateTotals(IEnumerable<(decimal UnitPrice, int Quantity)> lines)
    {
        decimal subTotal = lines.Sum(l => l.UnitPrice * l.Quantity);
        if (subTotal <= 0)
            return (0m, 0m, 0m);

        decimal deliveryFee = subTotal >= _store.FreeDeliveryThreshold ? 0m : _store.DeliveryFee;
        return (subTotal, deliveryFee, subTotal + deliveryFee);
    }
}
