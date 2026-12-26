using MySalon.Application.Abstractions.Messaging;
using MySalon.Application.Abstractions.Persistence;
using MySalon.Application.Common;

namespace MySalon.Application.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerHandler(
    ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateCustomerCommand, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(command.Id, cancellationToken);
        if (customer is null)
        {
            return Result<CustomerDto>.Failure(
                Error.NotFound(
                    "Customer.NotFound",
                    $"Customer with ID '{command.Id}' was not found."));
        }

        customer.Update(
            command.FullName,
            command.Mobile,
            command.Email,
            command.Address,
            command.BirthDay,
            command.Note);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CustomerDto>.Success(CustomerDto.FromEntity(customer));
    }
}
