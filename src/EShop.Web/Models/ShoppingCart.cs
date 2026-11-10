namespace EShop.Web.Models;

public class ShoppingCart
{
    public Guid CartId { get; set; }
    public List<CartItem> Items { get; set; } = [];
    public int ItemCount { get; set; }
    public decimal TotalAmount { get; set; }
}
