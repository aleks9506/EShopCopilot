using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public class ShoppingCartService(ProductService productService, OrderService orderService)
{
    public const int MaxItemQuantity = 1000;
    public const string QuantityExceededMessage = "A cart line cannot exceed 1000 units.";

    private readonly Dictionary<Guid, ShoppingCart> _carts = [];
    private readonly Lock _lock = new();

    public ShoppingCart? GetById(Guid cartId)
    {
        lock (_lock)
        {
            return _carts.TryGetValue(cartId, out var cart) ? Clone(cart) : null;
        }
    }

    public CartOperationResult AddItem(Guid cartId, int productId, int quantity)
    {
        if (quantity > MaxItemQuantity)
        {
            return new(CartOperationStatus.QuantityExceeded);
        }

        var product = productService.GetById(productId);
        if (product is null)
        {
            return new(CartOperationStatus.ProductNotFound);
        }

        lock (_lock)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
            {
                cart = new ShoppingCart { CartId = cartId };
                _carts.Add(cartId, cart);
            }

            var existingItem = cart.Items.FirstOrDefault(item => item.ProductId == productId);
            if (existingItem is not null && existingItem.Quantity + quantity > MaxItemQuantity)
            {
                return new(CartOperationStatus.QuantityExceeded);
            }

            if (existingItem is null)
            {
                cart.Items.Add(new()
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }
            else
            {
                existingItem.Quantity += quantity;
                existingItem.ProductName = product.Name;
                existingItem.UnitPrice = product.Price;
                existingItem.ImageUrl = product.ImageUrl;
            }

            return new(CartOperationStatus.Success, Clone(cart));
        }
    }

    public CartOperationResult RemoveItem(Guid cartId, int productId)
    {
        lock (_lock)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
            {
                return new(CartOperationStatus.CartNotFound);
            }

            var item = cart.Items.FirstOrDefault(item => item.ProductId == productId);
            if (item is null)
            {
                return new(CartOperationStatus.ItemNotFound);
            }

            cart.Items.Remove(item);
            return new(CartOperationStatus.Success, Clone(cart));
        }
    }

    public CheckoutResult Checkout(Guid cartId, CheckoutCartRequest request)
    {
        lock (_lock)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
            {
                return new(CheckoutStatus.CartNotFound);
            }

            if (cart.Items.Count == 0)
            {
                return new(CheckoutStatus.EmptyCart);
            }

            if (cart.Items.Any(item => productService.GetById(item.ProductId) is null))
            {
                return new(CheckoutStatus.ProductNotFound);
            }

            var order = orderService.Create(new()
            {
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail,
                OrderDate = DateTime.UtcNow,
                Items = cart.Items.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList(),
                TotalAmount = cart.TotalAmount,
                Status = "Pending"
            });

            _carts.Remove(cartId);
            return new(CheckoutStatus.Success, order);
        }
    }

    private static ShoppingCart Clone(ShoppingCart cart) =>
        new()
        {
            CartId = cart.CartId,
            Items = cart.Items.Select(item => new CartItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                ImageUrl = item.ImageUrl
            }).ToList()
        };
}

public enum CartOperationStatus
{
    Success,
    CartNotFound,
    ItemNotFound,
    ProductNotFound,
    QuantityExceeded
}

public record CartOperationResult(CartOperationStatus Status, ShoppingCart? Cart = null);

public enum CheckoutStatus
{
    Success,
    CartNotFound,
    EmptyCart,
    ProductNotFound
}

public record CheckoutResult(CheckoutStatus Status, Order? Order = null);
