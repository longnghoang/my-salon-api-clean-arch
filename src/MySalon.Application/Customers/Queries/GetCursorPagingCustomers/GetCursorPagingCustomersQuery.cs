namespace MySalon.Application.Customers.Queries.GetCursorPagingCustomers;

public sealed record GetCursorPagingCustomersQuery(
    string? SearchText = null,
    int PageSize = 10,
    string? Before = null,
    string? After = null);
