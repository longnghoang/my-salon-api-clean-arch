using MySalon.Application.Common;
using MySalon.Application.Common.Pagination;
using MySalon.Application.Customers.Commands.CreateCustomer;
using MySalon.Application.Customers.Commands.DeleteCustomer;
using MySalon.Application.Customers.Commands.UpdateCustomer;
using MySalon.Application.Customers.Queries.GetCursorPagingCustomers;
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

    [Fact]
    public async Task GetCursorPagingCustomersHandler_InitialPage_ReturnsDescendingWithHasNext()
    {
        var repository = new FakeCustomerRepository();
        for (var i = 1; i <= 5; i++)
        {
            await repository.AddAsync(Customer.Create($"Customer {i}", $"090000000{i}"));
        }

        var handler = new GetCursorPagingCustomersHandler(repository);

        var result = await handler.HandleAsync(new GetCursorPagingCustomersQuery(PageSize: 2));

        Assert.True(result.IsSuccess);
        Assert.Equal([5L, 4L], result.Value.Items.Select(x => x.Id));
        Assert.Equal(CursorHelper.Encode(5), result.Value.Paging.Before);
        Assert.Equal(CursorHelper.Encode(4), result.Value.Paging.After);
        Assert.True(result.Value.Paging.HasNext);
        Assert.False(result.Value.Paging.HasPrevious);
    }

    [Fact]
    public async Task GetCursorPagingCustomersHandler_WithAfterCursor_ReturnsOlderItems()
    {
        var repository = new FakeCustomerRepository();
        for (var i = 1; i <= 5; i++)
        {
            await repository.AddAsync(Customer.Create($"Customer {i}"));
        }

        var handler = new GetCursorPagingCustomersHandler(repository);

        var result = await handler.HandleAsync(
            new GetCursorPagingCustomersQuery(PageSize: 2, After: CursorHelper.Encode(4)));

        Assert.True(result.IsSuccess);
        Assert.Equal([3L, 2L], result.Value.Items.Select(x => x.Id));
        Assert.True(result.Value.Paging.HasNext);
        Assert.True(result.Value.Paging.HasPrevious);
    }

    [Fact]
    public async Task GetCursorPagingCustomersHandler_WithBeforeCursor_ReturnsNewerItemsDescending()
    {
        var repository = new FakeCustomerRepository();
        for (var i = 1; i <= 5; i++)
        {
            await repository.AddAsync(Customer.Create($"Customer {i}"));
        }

        var handler = new GetCursorPagingCustomersHandler(repository);

        var result = await handler.HandleAsync(
            new GetCursorPagingCustomersQuery(PageSize: 2, Before: CursorHelper.Encode(2)));

        Assert.True(result.IsSuccess);
        Assert.Equal([4L, 3L], result.Value.Items.Select(x => x.Id));
        Assert.True(result.Value.Paging.HasNext);
        Assert.True(result.Value.Paging.HasPrevious);
    }

    [Fact]
    public async Task GetCursorPagingCustomersHandler_WithSearchText_FiltersByNameAndMobile()
    {
        var repository = new FakeCustomerRepository();
        await repository.AddAsync(Customer.Create("Alice Nguyen", "0901111111"));
        await repository.AddAsync(Customer.Create("Bob Tran", "0902222222"));
        await repository.AddAsync(Customer.Create("Charlie Le", "0901119999"));

        var handler = new GetCursorPagingCustomersHandler(repository);

        var byName = await handler.HandleAsync(new GetCursorPagingCustomersQuery(SearchText: "alice"));
        var byMobile = await handler.HandleAsync(new GetCursorPagingCustomersQuery(SearchText: "090111"));

        Assert.True(byName.IsSuccess);
        Assert.Single(byName.Value.Items);
        Assert.Equal("Alice Nguyen", byName.Value.Items[0].FullName);

        Assert.True(byMobile.IsSuccess);
        Assert.Equal([3L, 1L], byMobile.Value.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task GetCursorPagingCustomersHandler_WhenEmpty_ReturnsNullCursors()
    {
        var repository = new FakeCustomerRepository();
        var handler = new GetCursorPagingCustomersHandler(repository);

        var result = await handler.HandleAsync(new GetCursorPagingCustomersQuery());

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Items);
        Assert.Null(result.Value.Paging.Before);
        Assert.Null(result.Value.Paging.After);
        Assert.False(result.Value.Paging.HasNext);
        Assert.False(result.Value.Paging.HasPrevious);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task GetCursorPagingCustomersHandler_WithInvalidPageSize_ReturnsValidationError(int pageSize)
    {
        var handler = new GetCursorPagingCustomersHandler(new FakeCustomerRepository());

        var result = await handler.HandleAsync(new GetCursorPagingCustomersQuery(PageSize: pageSize));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public async Task GetCursorPagingCustomersHandler_WithSearchTextTooLong_ReturnsValidationError()
    {
        var handler = new GetCursorPagingCustomersHandler(new FakeCustomerRepository());

        var result = await handler.HandleAsync(
            new GetCursorPagingCustomersQuery(SearchText: new string('a', 101)));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public async Task GetCursorPagingCustomersHandler_WithBothCursors_ReturnsValidationError()
    {
        var handler = new GetCursorPagingCustomersHandler(new FakeCustomerRepository());

        var result = await handler.HandleAsync(
            new GetCursorPagingCustomersQuery(
                Before: CursorHelper.Encode(1),
                After: CursorHelper.Encode(2)));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public async Task GetCursorPagingCustomersHandler_WithInvalidBeforeOrAfterCursor_ReturnsValidationError()
    {
        var handler = new GetCursorPagingCustomersHandler(new FakeCustomerRepository());

        var invalidBefore = await handler.HandleAsync(new GetCursorPagingCustomersQuery(Before: "invalid!"));
        var invalidAfter = await handler.HandleAsync(new GetCursorPagingCustomersQuery(After: "invalid!"));

        Assert.True(invalidBefore.IsFailure);
        Assert.Equal(ErrorType.Validation, invalidBefore.Error!.Type);
        Assert.True(invalidAfter.IsFailure);
        Assert.Equal(ErrorType.Validation, invalidAfter.Error!.Type);
    }
}
