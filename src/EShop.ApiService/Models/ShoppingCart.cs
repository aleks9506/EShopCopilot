namespace EShop.ApiService.Models;

public class ShoppingCart
{
    public Guid CartId { get; set; }
    public List<CartItem> Items { get; set; } = [];
    public int ItemCount => Items.Sum(item => item.Quantity);
    public decimal TotalAmount => Items.Sum(item => item.Quantity * item.UnitPrice);
}
