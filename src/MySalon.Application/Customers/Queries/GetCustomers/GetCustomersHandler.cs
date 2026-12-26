using MySalon.Application.Abstractions.Messaging;
using MySalon.Application.Abstractions.Persistence;

namespace MySalon.Application.Customers.Queries.GetCustomers;

public sealed class GetCustomersHandler(ICustomerRepository customerRepository)
    : IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>>
{
    public async Task<IReadOnlyList<CustomerDto>> HandleAsync(
        GetCustomersQuery query,
        CancellationToken cancellationToken = default)
    {
        var customers = await customerRepository.GetAllAsync(cancellationToken);
        return customers.Select(CustomerDto.FromEntity).ToList();
    }
}
