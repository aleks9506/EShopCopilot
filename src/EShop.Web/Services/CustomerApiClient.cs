using EShop.Web.Models;

namespace EShop.Web.Services;

public class CustomerApiClient(HttpClient httpClient)
{
    public async Task<ApiResult<IReadOnlyList<Customer>>> GetCustomersAsync()
    {
        var response = await httpClient.GetAsync("api/customers");
        if (!response.IsSuccessStatusCode)
        {
            return new(null, await ApiErrorReader.ReadAsync(response));
        }

        var customers = await response.Content.ReadFromJsonAsync<List<Customer>>();
        return new(customers ?? [], null);
    }

    public async Task<ApiResult<Customer>> GetCustomerAsync(Guid id)
    {
        var response = await httpClient.GetAsync($"api/customers/{id}");
        return await ReadAsync<Customer>(response);
    }

    public async Task<ApiResult<Customer>> CreateCustomerAsync(Customer customer)
    {
        var response = await httpClient.PostAsJsonAsync("api/customers", customer);
        return await ReadAsync<Customer>(response);
    }

    public async Task<ApiResult<Customer>> UpdateCustomerAsync(Guid id, Customer customer)
    {
        var response = await httpClient.PutAsJsonAsync($"api/customers/{id}", customer);
        return await ReadAsync<Customer>(response);
    }

    public async Task<ApiResult<bool>> DeleteCustomerAsync(Guid id)
    {
        var response = await httpClient.DeleteAsync($"api/customers/{id}");
        return response.IsSuccessStatusCode
            ? new(true, null)
            : new(false, await ApiErrorReader.ReadAsync(response));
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
