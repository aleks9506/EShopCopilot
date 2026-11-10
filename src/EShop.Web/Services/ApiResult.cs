namespace EShop.Web.Services;

public record ApiResult<T>(T? Value, string? Error)
{
    public bool IsSuccess => Error is null;
}
