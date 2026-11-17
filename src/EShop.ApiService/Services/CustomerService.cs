using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public class CustomerService
{
    private readonly List<Customer> _customers;
    private readonly Lock _lock = new();

    public CustomerService()
    {
        _customers =
        [
            new() { Id = new("5e5e2a72-0b20-4b88-a53c-f7a1b43d8458"), Name = "Avery Johnson", Email = "avery.johnson@example.com" },
            new() { Id = new("71518e8f-d48d-493d-9e97-5062a9498212"), Name = "Morgan Lee", Email = "morgan.lee@example.com" },
            new() { Id = new("daeee8df-0d68-437f-a285-0b93de21402f"), Name = "Jordan Smith", Email = "jordan.smith@example.com" },
            new() { Id = new("30beb241-6f7a-42fd-9ca4-bff16e886d79"), Name = "Taylor Morgan", Email = "taylor.morgan@example.com" },
            new() { Id = new("c7a6dd8d-4c69-4b1f-bf11-2dee6ed2d3ff"), Name = "Casey Williams", Email = "casey.williams@example.com" }
        ];
    }

    public IReadOnlyList<Customer> GetAll()
    {
        lock (_lock)
        {
            return [.. _customers];
        }
    }

    public Customer? GetById(Guid id)
    {
        lock (_lock)
        {
            return _customers.FirstOrDefault(customer => customer.Id == id);
        }
    }

    public Customer Create(Customer customer)
    {
        lock (_lock)
        {
            customer.Id = Guid.NewGuid();
            _customers.Add(customer);
            return customer;
        }
    }

    public Customer? Update(Guid id, Customer updated)
    {
        lock (_lock)
        {
            var existing = _customers.FirstOrDefault(customer => customer.Id == id);
            if (existing is null)
            {
                return null;
            }

            existing.Name = updated.Name;
            existing.Email = updated.Email;
            return existing;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            var existing = _customers.FirstOrDefault(customer => customer.Id == id);
            return existing is not null && _customers.Remove(existing);
        }
    }
}
