using EShop.Web.Models;

namespace EShop.Web.Services;

public class ShoppingCartApiClient(HttpClient httpClient)
{
    public async Task<ApiResult<ShoppingCart>> GetCartAsync(Guid cartId)
    {
        var response = await httpClient.GetAsync($"api/carts/{cartId}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return new(new ShoppingCart { CartId = cartId }, null);
        }

        return await ReadAsync<ShoppingCart>(response);
    }

    public async Task<ApiResult<ShoppingCart>> AddItemAsync(Guid cartId, int productId, int quantity)
    {
        var response = await httpClient.PostAsJsonAsync(
            $"api/carts/{cartId}/items",
            new AddCartItemRequest { ProductId = productId, Quantity = quantity });
        return await ReadAsync<ShoppingCart>(response);
    }

    public async Task<ApiResult<ShoppingCart>> RemoveItemAsync(Guid cartId, int productId)
    {
        var response = await httpClient.DeleteAsync($"api/carts/{cartId}/items/{productId}");
        return await ReadAsync<ShoppingCart>(response);
    }

    public async Task<ApiResult<Order>> CheckoutAsync(Guid cartId, CheckoutCartRequest request)
    {
        var response = await httpClient.PostAsJsonAsync($"api/carts/{cartId}/checkout", request);
        return await ReadAsync<Order>(response);
    }

    private static async Task<ApiResult<T>> ReadAsync<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            return new(default, await ApiErrorReader.ReadAsync(response));
        }

        var value = await response.Content.ReadFromJsonAsync<T>();
        return value is null
            ? new(default, "The service returned an empty response.")
            : new(value, null);
    }
}
