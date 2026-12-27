using Microsoft.Extensions.DependencyInjection;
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

namespace MySalon.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<CreateCustomerCommand, Result<CustomerDto>>, CreateCustomerHandler>();
        services.AddScoped<ICommandHandler<UpdateCustomerCommand, Result<CustomerDto>>, UpdateCustomerHandler>();
        services.AddScoped<ICommandHandler<DeleteCustomerCommand, Result>, DeleteCustomerHandler>();
        services.AddScoped<IQueryHandler<GetCustomerByIdQuery, Result<CustomerDto>>, GetCustomerByIdHandler>();
        services.AddScoped<IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>>, GetCustomersHandler>();
        services.AddScoped<IQueryHandler<GetCursorPagingCustomersQuery, Result<CursorPaginatedResult<CustomerDto>>>, GetCursorPagingCustomersHandler>();

        return services;
    }
}
