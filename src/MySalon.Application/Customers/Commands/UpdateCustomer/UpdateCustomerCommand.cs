namespace MySalon.Application.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerCommand(
    long Id,
    string FullName,
    string? Mobile,
    string? Email,
    string? Address,
    DateTime? BirthDay,
    string? Note);
