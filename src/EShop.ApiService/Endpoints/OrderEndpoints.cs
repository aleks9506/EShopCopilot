using EShop.ApiService.Models;
using EShop.ApiService.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;

namespace EShop.ApiService.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Orders");

        group.MapGet("/", (OrderService service) => TypedResults.Ok(service.GetAll()))
            .WithName("GetOrders");

        group.MapGet("/{id:int}", Results<Ok<Order>, NotFound> (int id, OrderService service) =>
                service.GetById(id) is { } order ? TypedResults.Ok(order) : TypedResults.NotFound())
            .WithName("GetOrderById");

        group.MapPost("/", Results<Created<Order>, ValidationProblem> (Order order, OrderService service) =>
            {
                if (Validate(order) is { } errors)
                {
                    return TypedResults.ValidationProblem(errors);
                }

                var created = service.Create(order);
                return TypedResults.Created($"/api/orders/{created.Id}", created);
            })
            .WithName("CreateOrder");

        group.MapPut("/{id:int}", Results<Ok<Order>, NotFound, ValidationProblem> (int id, Order order, OrderService service) =>
            {
                if (Validate(order) is { } errors)
                {
                    return TypedResults.ValidationProblem(errors);
                }

                return service.Update(id, order) is { } updated ? TypedResults.Ok(updated) : TypedResults.NotFound();
            })
            .WithName("UpdateOrder");

        group.MapDelete("/{id:int}", Results<NoContent, NotFound> (int id, OrderService service) =>
                service.Delete(id) ? TypedResults.NoContent() : TypedResults.NotFound())
            .WithName("DeleteOrder");

        return app;
    }

    private static Dictionary<string, string[]>? Validate(Order order)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(order.CustomerName))
        {
            errors[nameof(Order.CustomerName)] = ["Customer name is required."];
        }

        if (string.IsNullOrWhiteSpace(order.CustomerEmail) || !new EmailAddressAttribute().IsValid(order.CustomerEmail))
        {
            errors[nameof(Order.CustomerEmail)] = ["A valid customer email is required."];
        }

        if (order.OrderDate == default)
        {
            errors[nameof(Order.OrderDate)] = ["Order date is required."];
        }

        if (order.Items is null || order.Items.Count == 0)
        {
            errors[nameof(Order.Items)] = ["At least one order item is required."];
        }
        else
        {
            for (var index = 0; index < order.Items.Count; index++)
            {
                var item = order.Items[index];

                if (item.ProductId <= 0)
                {
                    errors[$"{nameof(Order.Items)}[{index}].{nameof(OrderItem.ProductId)}"] = ["Product ID must be positive."];
                }

                if (string.IsNullOrWhiteSpace(item.ProductName))
                {
                    errors[$"{nameof(Order.Items)}[{index}].{nameof(OrderItem.ProductName)}"] = ["Product name is required."];
                }

                if (item.Quantity <= 0)
                {
                    errors[$"{nameof(Order.Items)}[{index}].{nameof(OrderItem.Quantity)}"] = ["Quantity must be positive."];
                }

                if (item.UnitPrice < 0)
                {
                    errors[$"{nameof(Order.Items)}[{index}].{nameof(OrderItem.UnitPrice)}"] = ["Unit price must not be negative."];
                }
            }
        }

        if (order.TotalAmount < 0)
        {
            errors[nameof(Order.TotalAmount)] = ["Total amount must not be negative."];
        }

        if (string.IsNullOrWhiteSpace(order.Status))
        {
            errors[nameof(Order.Status)] = ["Status is required."];
        }

        if (order.Items is not null && order.TotalAmount != order.Items.Sum(item => item.Quantity * item.UnitPrice))
        {
            errors[nameof(Order.TotalAmount)] = ["Total amount must equal the sum of the order items."];
        }

        return errors.Count > 0 ? errors : null;
    }
}
