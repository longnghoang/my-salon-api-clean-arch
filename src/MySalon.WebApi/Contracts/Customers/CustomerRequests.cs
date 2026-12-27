namespace MySalon.WebApi.Contracts.Customers;

public sealed record CreateCustomerRequest(
    string FullName,
    string? Mobile,
    string? Email,
    string? Address,
    DateTime? BirthDay,
    string? Note);

public sealed record UpdateCustomerRequest(
    string FullName,
    string? Mobile,
    string? Email,
    string? Address,
    DateTime? BirthDay,
    string? Note);

public sealed class GetCursorCustomersRequest
{
    public string? SearchText { get; init; }
    public int PageSize { get; init; } = 10;
    public string? Before { get; init; }
    public string? After { get; init; }
}
