using EShop.ApiService.Models;
using EShop.ApiService.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;

namespace EShop.ApiService.Endpoints;

public static class ShoppingCartEndpoints
{
    public static IEndpointRouteBuilder MapShoppingCartEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/carts").WithTags("Shopping Carts");

        group.MapGet("/{cartId:guid}", Results<Ok<ShoppingCart>, NotFound> (Guid cartId, ShoppingCartService service) =>
                service.GetById(cartId) is { } cart ? TypedResults.Ok(cart) : TypedResults.NotFound())
            .WithName("GetShoppingCart");

        group.MapPost("/{cartId:guid}/items", Results<Ok<ShoppingCart>, NotFound, ValidationProblem> (Guid cartId, AddCartItemRequest request, ShoppingCartService service) =>
            {
                if (Validate(request) is { } errors)
                {
                    return TypedResults.ValidationProblem(errors);
                }

                var result = service.AddItem(cartId, request.ProductId, request.Quantity);
                return result.Status switch
                {
                    CartOperationStatus.Success => TypedResults.Ok(result.Cart!),
                    CartOperationStatus.QuantityExceeded => TypedResults.ValidationProblem(new Dictionary<string, string[]>
                    {
                        [nameof(request.Quantity)] = [$"A cart line cannot exceed {ShoppingCartService.MaxItemQuantity} units."]
                    }),
                    _ => TypedResults.NotFound()
                };
            })
            .WithName("AddShoppingCartItem");

        group.MapDelete("/{cartId:guid}/items/{productId:int}", Results<Ok<ShoppingCart>, NotFound> (Guid cartId, int productId, ShoppingCartService service) =>
            {
                var result = service.RemoveItem(cartId, productId);
                return result.Status == CartOperationStatus.Success
                    ? TypedResults.Ok(result.Cart!)
                    : TypedResults.NotFound();
            })
            .WithName("RemoveShoppingCartItem");

        group.MapPost("/{cartId:guid}/checkout", Results<Created<Order>, NotFound, ValidationProblem> (Guid cartId, CheckoutCartRequest request, ShoppingCartService service) =>
            {
                if (Validate(request) is { } errors)
                {
                    return TypedResults.ValidationProblem(errors);
                }

                var result = service.Checkout(cartId, request);
                return result.Status switch
                {
                    CheckoutStatus.Success => TypedResults.Created($"/api/orders/{result.Order!.Id}", result.Order),
                    CheckoutStatus.CartNotFound => TypedResults.NotFound(),
                    CheckoutStatus.EmptyCart => TypedResults.ValidationProblem(new Dictionary<string, string[]>
                    {
                        [nameof(ShoppingCart.Items)] = ["The shopping cart is empty."]
                    }),
                    CheckoutStatus.ProductNotFound => TypedResults.ValidationProblem(new Dictionary<string, string[]>
                    {
                        [nameof(ShoppingCart.Items)] = ["A product in the shopping cart is no longer available."]
                    }),
                    _ => TypedResults.NotFound()
                };
            })
            .WithName("CheckoutShoppingCart");

        return app;
    }

    private static Dictionary<string, string[]>? Validate(AddCartItemRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (request.ProductId <= 0)
        {
            errors[nameof(request.ProductId)] = ["Product ID must be positive."];
        }

        if (request.Quantity <= 0)
        {
            errors[nameof(request.Quantity)] = ["Quantity must be positive."];
        }
        else if (request.Quantity > ShoppingCartService.MaxItemQuantity)
        {
            errors[nameof(request.Quantity)] = [$"A cart line cannot exceed {ShoppingCartService.MaxItemQuantity} units."];
        }

        return errors.Count > 0 ? errors : null;
    }

    private static Dictionary<string, string[]>? Validate(CheckoutCartRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            errors[nameof(request.CustomerName)] = ["Customer name is required."];
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail) || !new EmailAddressAttribute().IsValid(request.CustomerEmail))
        {
            errors[nameof(request.CustomerEmail)] = ["A valid customer email is required."];
        }

        return errors.Count > 0 ? errors : null;
    }
}
