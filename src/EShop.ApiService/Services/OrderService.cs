using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public class OrderService
{
    private readonly List<Order> _orders;
    private readonly Lock _lock = new();
    private int _nextId;

    public OrderService()
    {
        _orders =
        [
            new()
            {
                Id = 1,
                CustomerName = "Avery Johnson",
                CustomerEmail = "avery.johnson@example.com",
                OrderDate = new DateTime(2026, 10, 20, 14, 30, 0, DateTimeKind.Utc),
                Items =
                [
                    new() { ProductId = 1, ProductName = "Wireless Noise-Cancelling Headphones", Quantity = 1, UnitPrice = 199.99m },
                    new() { ProductId = 5, ProductName = "Portable SSD 1TB", Quantity = 1, UnitPrice = 89.90m }
                ],
                TotalAmount = 289.89m,
                Status = "Processing"
            },
            new()
            {
                Id = 2,
                CustomerName = "Morgan Lee",
                CustomerEmail = "morgan.lee@example.com",
                OrderDate = new DateTime(2026, 10, 22, 9, 15, 0, DateTimeKind.Utc),
                Items = [new() { ProductId = 3, ProductName = "4K Webcam", Quantity = 1, UnitPrice = 129.00m }],
                TotalAmount = 129.00m,
                Status = "Shipped"
            }
        ];
        _nextId = _orders.Max(o => o.Id) + 1;
    }

    public IReadOnlyList<Order> GetAll()
    {
        lock (_lock)
        {
            return [.. _orders];
        }
    }

    public Order? GetById(int id)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }
    }

    public Order Create(Order order)
    {
        lock (_lock)
        {
            order.Id = _nextId++;
            _orders.Add(order);
            return order;
        }
    }

    public Order? Update(int id, Order updated)
    {
        lock (_lock)
        {
            var existing = _orders.FirstOrDefault(o => o.Id == id);
            if (existing is null)
            {
                return null;
            }

            existing.CustomerName = updated.CustomerName;
            existing.CustomerEmail = updated.CustomerEmail;
            existing.OrderDate = updated.OrderDate;
            existing.Items = updated.Items;
            existing.TotalAmount = updated.TotalAmount;
            existing.Status = updated.Status;
            return existing;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var existing = _orders.FirstOrDefault(o => o.Id == id);
            return existing is not null && _orders.Remove(existing);
        }
    }
}
