using System.ComponentModel.DataAnnotations;

namespace EShop.Web.Models;

public class CheckoutCartRequest
{
    [Required]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string CustomerEmail { get; set; } = string.Empty;
}
