using MySalon.Domain.Customers;

namespace MySalon.Application.Abstractions.Persistence;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Customer> Items, bool HasNext, bool HasPrevious)> GetCursorPagingCustomersAsync(
        string? searchText,
        int pageSize,
        long? beforeId,
        long? afterId,
        CancellationToken cancellationToken = default);
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
    void Remove(Customer customer);
}
