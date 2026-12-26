using MySalon.Application.Common;
using MySalon.Application.Customers.Commands.CreateCustomer;
using MySalon.Application.Customers.Commands.DeleteCustomer;
using MySalon.Application.Customers.Commands.UpdateCustomer;
using MySalon.Application.Customers.Queries.GetCustomerById;
using MySalon.Application.Customers.Queries.GetCustomers;
using MySalon.Domain.Customers;
using MySalon.UnitTests.Application.Fakes;

namespace MySalon.UnitTests.Application.Customers;

public sealed class CustomerHandlersTests
{
    [Fact]
    public async Task CreateCustomerHandler_CreatesCustomerWithGeneratedIdAndCode()
    {
        var repository = new FakeCustomerRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateCustomerHandler(repository, unitOfWork);

        var command = new CreateCustomerCommand("Jane Doe", "0901234567", "jane@example.com", "123 Main St", null, "VIP");

        var result = await handler.HandleAsync(command);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.Id);
        Assert.Equal("KH-1", result.Value.Code);
        Assert.Equal("Jane Doe", result.Value.FullName);
        Assert.Single(repository.Items);
        Assert.Equal(1, unitOfWork.SaveChangesCount);
    }

    [Fact]
    public async Task GetCustomerByIdHandler_WhenFound_ReturnsCustomerDto()
    {
        var repository = new FakeCustomerRepository();
        var customer = Customer.Create("Jane Doe");
        await repository.AddAsync(customer);
        var handler = new GetCustomerByIdHandler(repository);

        var result = await handler.HandleAsync(new GetCustomerByIdQuery(customer.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(customer.Id, result.Value.Id);
        Assert.Equal("KH-1", result.Value.Code);
        Assert.Equal("Jane Doe", result.Value.FullName);
    }

    [Fact]
    public async Task GetCustomerByIdHandler_WhenMissing_ReturnsNotFound()
    {
        var repository = new FakeCustomerRepository();
        var handler = new GetCustomerByIdHandler(repository);

        var result = await handler.HandleAsync(new GetCustomerByIdQuery(999));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task GetCustomersHandler_ReturnsAllCustomers()
    {
        var repository = new FakeCustomerRepository();
        await repository.AddAsync(Customer.Create("Zoe"));
        await repository.AddAsync(Customer.Create("Alice"));
        var handler = new GetCustomersHandler(repository);

        var customers = await handler.HandleAsync(new GetCustomersQuery());

        Assert.Equal(2, customers.Count);
        Assert.Equal("Alice", customers[0].FullName);
        Assert.Equal("Zoe", customers[1].FullName);
    }

    [Fact]
    public async Task UpdateCustomerHandler_WhenFound_UpdatesAndSaves()
    {
        var repository = new FakeCustomerRepository();
        var customer = Customer.Create("Jane Doe");
        await repository.AddAsync(customer);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new UpdateCustomerHandler(repository, unitOfWork);

        var result = await handler.HandleAsync(
            new UpdateCustomerCommand(customer.Id, "Jane Updated", "0909999999", null, "456 Oak Ave", null, "Notes"));

        Assert.True(result.IsSuccess);
        Assert.Equal("Jane Updated", result.Value.FullName);
        Assert.Equal("456 Oak Ave", result.Value.Address);
        Assert.NotNull(result.Value.UpdatedDateTime);
        Assert.Equal(1, unitOfWork.SaveChangesCount);
    }

    [Fact]
    public async Task UpdateCustomerHandler_WhenMissing_ReturnsNotFound()
    {
        var repository = new FakeCustomerRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new UpdateCustomerHandler(repository, unitOfWork);

        var result = await handler.HandleAsync(
            new UpdateCustomerCommand(999, "Jane Updated", null, null, null, null, null));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
        Assert.Equal(0, unitOfWork.SaveChangesCount);
    }

    [Fact]
    public async Task DeleteCustomerHandler_WhenFound_RemovesAndSaves()
    {
        var repository = new FakeCustomerRepository();
        var customer = Customer.Create("Jane Doe");
        await repository.AddAsync(customer);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DeleteCustomerHandler(repository, unitOfWork);

        var result = await handler.HandleAsync(new DeleteCustomerCommand(customer.Id));

        Assert.True(result.IsSuccess);
        Assert.Empty(repository.Items);
        Assert.Equal(1, unitOfWork.SaveChangesCount);
    }

    [Fact]
    public async Task DeleteCustomerHandler_WhenMissing_ReturnsNotFound()
    {
        var repository = new FakeCustomerRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DeleteCustomerHandler(repository, unitOfWork);

        var result = await handler.HandleAsync(new DeleteCustomerCommand(999));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
        Assert.Equal(0, unitOfWork.SaveChangesCount);
    }
}
