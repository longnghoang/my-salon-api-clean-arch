using System.Reflection;
using MySalon.Application.Abstractions.Persistence;
using MySalon.Domain.Common;
using MySalon.Domain.Customers;

namespace MySalon.UnitTests.Application.Fakes;

internal sealed class FakeCustomerRepository : ICustomerRepository
{
    private static readonly PropertyInfo IdProperty =
        typeof(Entity).GetProperty(nameof(Entity.Id))!;

    private static readonly PropertyInfo CodeProperty =
        typeof(Customer).GetProperty(nameof(Customer.Code))!;

    private long _nextId;

    public List<Customer> Items { get; } = [];

    public Task<Customer?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Items.FirstOrDefault(c => c.Id == id));
    }

    public Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Customer> result = Items.OrderBy(c => c.FullName).ToList();
        return Task.FromResult(result);
    }

    public Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        // Simulate SQL Server identity Id and computed column CONCAT('KH-', [Id])
        var id = ++_nextId;
        IdProperty.SetValue(customer, id);
        CodeProperty.SetValue(customer, $"KH-{id}");
        Items.Add(customer);
        return Task.CompletedTask;
    }

    public void Remove(Customer customer)
    {
        Items.Remove(customer);
    }
}
