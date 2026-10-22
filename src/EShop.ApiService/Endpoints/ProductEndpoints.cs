using EShop.ApiService.Models;
using EShop.ApiService.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EShop.ApiService.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", (ProductService service) => TypedResults.Ok(service.GetAll()))
            .WithName("GetProducts");

        group.MapGet("/{id:int}", Results<Ok<Product>, NotFound> (int id, ProductService service) =>
                service.GetById(id) is { } product ? TypedResults.Ok(product) : TypedResults.NotFound())
            .WithName("GetProductById");

        group.MapPost("/", Results<Created<Product>, ValidationProblem> (Product product, ProductService service) =>
            {
                if (Validate(product) is { } errors)
                {
                    return TypedResults.ValidationProblem(errors);
                }

                var created = service.Create(product);
                return TypedResults.Created($"/api/products/{created.Id}", created);
            })
            .WithName("CreateProduct");

        group.MapPut("/{id:int}", Results<Ok<Product>, NotFound, ValidationProblem> (int id, Product product, ProductService service) =>
            {
                if (Validate(product) is { } errors)
                {
                    return TypedResults.ValidationProblem(errors);
                }

                return service.Update(id, product) is { } updated ? TypedResults.Ok(updated) : TypedResults.NotFound();
            })
            .WithName("UpdateProduct");

        group.MapDelete("/{id:int}", Results<NoContent, NotFound> (int id, ProductService service) =>
                service.Delete(id) ? TypedResults.NoContent() : TypedResults.NotFound())
            .WithName("DeleteProduct");

        return app;
    }

    private static Dictionary<string, string[]>? Validate(Product product)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            errors[nameof(Product.Name)] = ["Name is required."];
        }

        if (product.Price < 0)
        {
            errors[nameof(Product.Price)] = ["Price must not be negative."];
        }

        return errors.Count > 0 ? errors : null;
    }
}
