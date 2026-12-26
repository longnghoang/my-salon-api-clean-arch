using MySalon.Domain.Common;

namespace MySalon.Domain.Customers;

public sealed class Customer : Entity
{
    public const int MaxCodeLength = 10;
    public const int MaxFullNameLength = 100;
    public const int MaxMobileLength = 30;
    public const int MaxEmailLength = 50;
    public const int MaxAddressLength = 500;
    public const int MaxNoteLength = 3000;
    public const string DefaultActor = "Admin";

    public string Code { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string? Mobile { get; private set; }
    public string? Email { get; private set; }
    public string? Address { get; private set; }
    public DateTime? BirthDay { get; private set; }
    public string? Note { get; private set; }

    private Customer()
    {
    }

    public static Customer Create(
        string fullName,
        string? mobile = null,
        string? email = null,
        string? address = null,
        DateTime? birthDay = null,
        string? note = null,
        string? createdBy = null)
    {
        return new Customer
        {
            FullName = ValidateRequired(fullName, MaxFullNameLength, "Customer full name"),
            Mobile = ValidateOptional(mobile, MaxMobileLength, "Mobile"),
            Email = ValidateOptional(email, MaxEmailLength, "Email"),
            Address = ValidateOptional(address, MaxAddressLength, "Address"),
            BirthDay = birthDay,
            Note = ValidateOptional(note, MaxNoteLength, "Note"),
            CreatedBy = string.IsNullOrWhiteSpace(createdBy) ? DefaultActor : createdBy.Trim(),
            CreatedDateTime = DateTime.UtcNow
        };
    }

    public void Update(
        string fullName,
        string? mobile = null,
        string? email = null,
        string? address = null,
        DateTime? birthDay = null,
        string? note = null,
        string? updatedBy = null)
    {
        FullName = ValidateRequired(fullName, MaxFullNameLength, "Customer full name");
        Mobile = ValidateOptional(mobile, MaxMobileLength, "Mobile");
        Email = ValidateOptional(email, MaxEmailLength, "Email");
        Address = ValidateOptional(address, MaxAddressLength, "Address");
        BirthDay = birthDay;
        Note = ValidateOptional(note, MaxNoteLength, "Note");
        UpdatedBy = string.IsNullOrWhiteSpace(updatedBy) ? DefaultActor : updatedBy.Trim();
        UpdatedDateTime = DateTime.UtcNow;
    }

    private static string ValidateRequired(string value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{fieldName} is required.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"{fieldName} cannot exceed {maxLength} characters.");
        }

        return trimmed;
    }

    private static string? ValidateOptional(string? value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"{fieldName} cannot exceed {maxLength} characters.");
        }

        return trimmed;
    }
}
