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

    public Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        return dbContext.Customers.AddAsync(customer, cancellationToken).AsTask();
    }

    public void Remove(Customer customer)
    {
        dbContext.Customers.Remove(customer);
    }
}
