using EShop.ApiService.Models;
using EShop.ApiService.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;

namespace EShop.ApiService.Endpoints;

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers").WithTags("Customers");

        group.MapGet("/", (CustomerService service) => TypedResults.Ok(service.GetAll()))
            .WithName("GetCustomers");

        group.MapGet("/{id:guid}", Results<Ok<Customer>, NotFound> (Guid id, CustomerService service) =>
                service.GetById(id) is { } customer ? TypedResults.Ok(customer) : TypedResults.NotFound())
            .WithName("GetCustomerById");

        group.MapPost("/", Results<Created<Customer>, ValidationProblem> (Customer customer, CustomerService service) =>
            {
                if (Validate(customer) is { } errors)
                {
                    return TypedResults.ValidationProblem(errors);
                }

                var created = service.Create(customer);
                return TypedResults.Created($"/api/customers/{created.Id}", created);
            })
            .WithName("CreateCustomer");

        group.MapPut("/{id:guid}", Results<Ok<Customer>, NotFound, ValidationProblem> (Guid id, Customer customer, CustomerService service) =>
            {
                if (Validate(customer) is { } errors)
                {
                    return TypedResults.ValidationProblem(errors);
                }

                return service.Update(id, customer) is { } updated ? TypedResults.Ok(updated) : TypedResults.NotFound();
            })
            .WithName("UpdateCustomer");

        group.MapDelete("/{id:guid}", Results<NoContent, NotFound> (Guid id, CustomerService service) =>
                service.Delete(id) ? TypedResults.NoContent() : TypedResults.NotFound())
            .WithName("DeleteCustomer");

        return app;
    }

    private static Dictionary<string, string[]>? Validate(Customer customer)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(customer.Name))
        {
            errors[nameof(Customer.Name)] = ["Name is required."];
        }

        if (string.IsNullOrWhiteSpace(customer.Email) || !new EmailAddressAttribute().IsValid(customer.Email))
        {
            errors[nameof(Customer.Email)] = ["A valid email is required."];
        }

        return errors.Count > 0 ? errors : null;
    }
}
