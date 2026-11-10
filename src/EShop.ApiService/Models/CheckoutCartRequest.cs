namespace EShop.ApiService.Models;

public class CheckoutCartRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
}
