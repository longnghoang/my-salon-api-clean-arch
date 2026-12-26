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
