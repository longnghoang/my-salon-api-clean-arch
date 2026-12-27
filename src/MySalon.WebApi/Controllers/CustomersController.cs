using Microsoft.AspNetCore.Mvc;
using MySalon.Application.Abstractions.Messaging;
using MySalon.Application.Common;
using MySalon.Application.Common.Pagination;
using MySalon.Application.Customers;
using MySalon.Application.Customers.Commands.CreateCustomer;
using MySalon.Application.Customers.Commands.DeleteCustomer;
using MySalon.Application.Customers.Commands.UpdateCustomer;
using MySalon.Application.Customers.Queries.GetCursorPagingCustomers;
using MySalon.Application.Customers.Queries.GetCustomerById;
using MySalon.Application.Customers.Queries.GetCustomers;
using MySalon.WebApi.Contracts.Customers;

namespace MySalon.WebApi.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController(
    IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>> getCustomersHandler,
    IQueryHandler<GetCustomerByIdQuery, Result<CustomerDto>> getCustomerByIdHandler,
    IQueryHandler<GetCursorPagingCustomersQuery, Result<CursorPaginatedResult<CustomerDto>>> getCursorPagingCustomersHandler,
    ICommandHandler<CreateCustomerCommand, Result<CustomerDto>> createCustomerHandler,
    ICommandHandler<UpdateCustomerCommand, Result<CustomerDto>> updateCustomerHandler,
    ICommandHandler<DeleteCustomerCommand, Result> deleteCustomerHandler)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var customers = await getCustomersHandler.HandleAsync(new GetCustomersQuery(), cancellationToken);
        return Ok(customers);
    }

    [HttpGet("cursor")]
    public async Task<ActionResult<CursorPaginatedResult<CustomerDto>>> GetCursorPaging(
        [FromQuery] GetCursorCustomersRequest request,
        CancellationToken cancellationToken)
    {
        var query = new GetCursorPagingCustomersQuery(
            request.SearchText,
            request.PageSize,
            request.Before,
            request.After);

        var result = await getCursorPagingCustomersHandler.HandleAsync(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : ToProblemResult(result.Error!);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CustomerDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var result = await getCustomerByIdHandler.HandleAsync(new GetCustomerByIdQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : ToProblemResult(result.Error!);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCustomerCommand(
            request.FullName,
            request.Mobile,
            request.Email,
            request.Address,
            request.BirthDay,
            request.Note);

        var result = await createCustomerHandler.HandleAsync(command, cancellationToken);
        if (result.IsFailure)
        {
            return ToProblemResult(result.Error!);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<CustomerDto>> Update(
        long id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCustomerCommand(
            id,
            request.FullName,
            request.Mobile,
            request.Email,
            request.Address,
            request.BirthDay,
            request.Note);

        var result = await updateCustomerHandler.HandleAsync(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : ToProblemResult(result.Error!);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var result = await deleteCustomerHandler.HandleAsync(new DeleteCustomerCommand(id), cancellationToken);
        return result.IsSuccess ? NoContent() : ToProblemResult(result.Error!);
    }

    private ObjectResult ToProblemResult(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            title: error.Code,
            detail: error.Message,
            statusCode: statusCode);
    }
}
