using MySalon.Domain.Customers;

namespace MySalon.Application.Customers;

public sealed record CustomerDto(
    long Id,
    string Code,
    string FullName,
    string? Mobile,
    string? Email,
    string? Address,
    DateTime? BirthDay,
    string? Note,
    string CreatedBy,
    DateTime CreatedDateTime,
    string? UpdatedBy,
    DateTime? UpdatedDateTime)
{
    public static CustomerDto FromEntity(Customer customer) => new(
        customer.Id,
        customer.Code,
        customer.FullName,
        customer.Mobile,
        customer.Email,
        customer.Address,
        customer.BirthDay,
        customer.Note,
        customer.CreatedBy,
        customer.CreatedDateTime,
        customer.UpdatedBy,
        customer.UpdatedDateTime);
}
