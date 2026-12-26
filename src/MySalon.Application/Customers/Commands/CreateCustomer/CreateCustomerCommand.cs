namespace MySalon.Application.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(
    string FullName,
    string? Mobile,
    string? Email,
    string? Address,
    DateTime? BirthDay,
    string? Note);
