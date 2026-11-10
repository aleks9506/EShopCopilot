using EShop.Web.Models;

namespace EShop.Web.Services;

public class ProductApiClient(HttpClient httpClient)
{
    public async Task<ApiResult<IReadOnlyList<Product>>> GetProductsAsync()
    {
        var response = await httpClient.GetAsync("api/products");
        if (!response.IsSuccessStatusCode)
        {
            return new(null, await ApiErrorReader.ReadAsync(response));
        }

        var products = await response.Content.ReadFromJsonAsync<List<Product>>();
        return new(products ?? [], null);
    }
}
