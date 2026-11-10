using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EShop.Web.Services;

internal static class ApiErrorReader
{
    public static async Task<string> ReadAsync(HttpResponseMessage response)
    {
        var fallback = $"The request failed with status {(int)response.StatusCode}.";
        var content = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(content))
        {
            return fallback;
        }

        try
        {
            var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            var validationProblem = JsonSerializer.Deserialize<ValidationProblemDetails>(content, options);
            if (validationProblem?.Errors.Count > 0)
            {
                return string.Join(" ", validationProblem.Errors.Values.SelectMany(errors => errors));
            }

            var problem = JsonSerializer.Deserialize<ProblemDetails>(content, options);
            return !string.IsNullOrWhiteSpace(problem?.Detail) ? problem.Detail : problem?.Title ?? fallback;
        }
        catch (JsonException)
        {
            return fallback;
        }
    }
}
