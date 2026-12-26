using MySalon.Application.Abstractions.Messaging;
using MySalon.Application.Abstractions.Persistence;
using MySalon.Application.Common;

namespace MySalon.Application.Customers.Queries.GetCustomerById;

public sealed class GetCustomerByIdHandler(ICustomerRepository customerRepository)
    : IQueryHandler<GetCustomerByIdQuery, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> HandleAsync(
        GetCustomerByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(query.Id, cancellationToken);
        if (customer is null)
        {
            return Result<CustomerDto>.Failure(
                Error.NotFound(
                    "Customer.NotFound",
                    $"Customer with ID '{query.Id}' was not found."));
        }

        return Result<CustomerDto>.Success(CustomerDto.FromEntity(customer));
    }
}
