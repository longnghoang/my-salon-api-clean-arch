using Microsoft.EntityFrameworkCore;
using MySalon.Application.Abstractions.Persistence;
using MySalon.Domain.Customers;

namespace MySalon.Infrastructure.Persistence.Repositories;

internal sealed class CustomerRepository(MySalonDbContext dbContext) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return dbContext.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Customer> Items, bool HasNext, bool HasPrevious)> GetCursorPagingCustomersAsync(
        string? searchText,
        int pageSize,
        long? beforeId,
        long? afterId,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var trimmedSearch = searchText.Trim();
            query = query.Where(x =>
                EF.Functions.Collate(x.FullName, "SQL_Latin1_General_CP1_CI_AI")
                    .Contains(EF.Functions.Collate(trimmedSearch, "SQL_Latin1_General_CP1_CI_AI"))
                || (x.Mobile != null && x.Mobile.Contains(trimmedSearch)));
        }

        bool hasNext = false;
        bool hasPrevious = false;
        IReadOnlyList<Customer> items;

        if (beforeId.HasValue)
        {
            var rawItems = await query
                .Where(x => x.Id > beforeId.Value)
                .OrderBy(x => x.Id)
                .Take(pageSize + 1)
                .ToListAsync(cancellationToken);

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
            var rawItems = await query
                .Where(x => x.Id < afterId.Value)
                .OrderByDescending(x => x.Id)
                .Take(pageSize + 1)
                .ToListAsync(cancellationToken);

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
            var rawItems = await query
                .OrderByDescending(x => x.Id)
                .Take(pageSize + 1)
                .ToListAsync(cancellationToken);

            if (rawItems.Count > pageSize)
            {
                hasNext = true;
                rawItems = rawItems.Take(pageSize).ToList();
            }

            items = rawItems;
            hasPrevious = false;
        }

        return (items, hasNext, hasPrevious);
    }

    public Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        return dbContext.Customers.AddAsync(customer, cancellationToken).AsTask();
    }

    public void Remove(Customer customer)
    {
        dbContext.Customers.Remove(customer);
    }
}
