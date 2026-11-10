using EShop.Web.Models;

namespace EShop.Web.Services;

public class CartStateService
{
    public Guid CartId { get; } = Guid.NewGuid();
    public int ItemCount { get; private set; }

    public event Action? Changed;

    public void Update(ShoppingCart? cart)
    {
        ItemCount = cart?.ItemCount ?? 0;
        Changed?.Invoke();
    }
}
