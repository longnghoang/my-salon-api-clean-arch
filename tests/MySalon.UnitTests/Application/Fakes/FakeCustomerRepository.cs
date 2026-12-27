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

    public Task<(IReadOnlyList<Customer> Items, bool HasNext, bool HasPrevious)> GetCursorPagingCustomersAsync(
        string? searchText,
        int pageSize,
        long? beforeId,
        long? afterId,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<Customer> query = Items;

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var trimmedSearch = searchText.Trim();
            query = query.Where(x =>
                x.FullName.Contains(trimmedSearch, StringComparison.OrdinalIgnoreCase)
                || (x.Mobile is not null && x.Mobile.Contains(trimmedSearch, StringComparison.Ordinal)));
        }

        bool hasNext = false;
        bool hasPrevious = false;
        IReadOnlyList<Customer> items;

        if (beforeId.HasValue)
        {
            var rawItems = query
                .Where(x => x.Id > beforeId.Value)
                .OrderBy(x => x.Id)
                .Take(pageSize + 1)
                .ToList();

            if (rawItems.Count > pageSize)
            {
                hasPrevious = true;
                rawItems = rawItems.Take(pageSize).ToList();
            }

            rawItems.Reverse();
            items = rawItems;
            hasNext = true;
        }
        else if (afterId.HasValue)
        {
            var rawItems = query
                .Where(x => x.Id < afterId.Value)
                .OrderByDescending(x => x.Id)
                .Take(pageSize + 1)
                .ToList();

            if (rawItems.Count > pageSize)
            {
                hasNext = true;
                rawItems = rawItems.Take(pageSize).ToList();
            }

            items = rawItems;
            hasPrevious = true;
        }
        else
        {
            var rawItems = query
                .OrderByDescending(x => x.Id)
                .Take(pageSize + 1)
                .ToList();

            if (rawItems.Count > pageSize)
            {
                hasNext = true;
                rawItems = rawItems.Take(pageSize).ToList();
            }

            items = rawItems;
            hasPrevious = false;
        }

        return Task.FromResult((items, hasNext, hasPrevious));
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
