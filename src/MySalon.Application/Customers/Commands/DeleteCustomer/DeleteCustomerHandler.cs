using MySalon.Application.Abstractions.Messaging;
using MySalon.Application.Abstractions.Persistence;
using MySalon.Application.Common;

namespace MySalon.Application.Customers.Commands.DeleteCustomer;

public sealed class DeleteCustomerHandler(
    ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteCustomerCommand, Result>
{
    public async Task<Result> HandleAsync(
        DeleteCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(command.Id, cancellationToken);
        if (customer is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "Customer.NotFound",
                    $"Customer with ID '{command.Id}' was not found."));
        }

        customerRepository.Remove(customer);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
