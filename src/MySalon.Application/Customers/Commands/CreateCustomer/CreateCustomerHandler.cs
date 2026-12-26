using MySalon.Application.Abstractions.Messaging;
using MySalon.Application.Abstractions.Persistence;
using MySalon.Application.Common;
using MySalon.Domain.Customers;

namespace MySalon.Application.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerHandler(
    ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateCustomerCommand, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> HandleAsync(
        CreateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        var customer = Customer.Create(
            command.FullName,
            command.Mobile,
            command.Email,
            command.Address,
            command.BirthDay,
            command.Note);

        await customerRepository.AddAsync(customer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CustomerDto>.Success(CustomerDto.FromEntity(customer));
    }
}
