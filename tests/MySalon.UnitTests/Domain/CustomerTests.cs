using MySalon.Domain.Common;
using MySalon.Domain.Customers;

namespace MySalon.UnitTests.Domain;

public sealed class CustomerTests
{
    [Fact]
    public void Create_WithValidData_TrimsFieldsAndSetsAuditMetadata()
    {
        var birthDay = new DateTime(1995, 4, 12);

        var customer = Customer.Create(
            "  Jane Doe  ",
            "  0901234567  ",
            "   ",
            "  123 Main St  ",
            birthDay,
            "  VIP  ");

        Assert.Equal("Jane Doe", customer.FullName);
        Assert.Equal("0901234567", customer.Mobile);
        Assert.Null(customer.Email);
        Assert.Equal("123 Main St", customer.Address);
        Assert.Equal(birthDay, customer.BirthDay);
        Assert.Equal("VIP", customer.Note);
        Assert.Equal(Customer.DefaultActor, customer.CreatedBy);
        Assert.NotEqual(default, customer.CreatedDateTime);
        Assert.Null(customer.UpdatedBy);
        Assert.Null(customer.UpdatedDateTime);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyFullName_ThrowsDomainException(string invalidFullName)
    {
        Assert.Throws<DomainException>(() => Customer.Create(invalidFullName));
    }

    [Fact]
    public void Create_WithFullNameExceedingMaxLength_ThrowsDomainException()
    {
        var tooLongName = new string('A', Customer.MaxFullNameLength + 1);

        Assert.Throws<DomainException>(() => Customer.Create(tooLongName));
    }

    [Fact]
    public void Create_WithMobileExceedingMaxLength_ThrowsDomainException()
    {
        var tooLongMobile = new string('1', Customer.MaxMobileLength + 1);

        Assert.Throws<DomainException>(() => Customer.Create("Jane Doe", mobile: tooLongMobile));
    }

    [Fact]
    public void Update_WithValidData_UpdatesFieldsAndSetsUpdatedAudit()
    {
        var customer = Customer.Create("Jane Doe");
        var birthDay = new DateTime(1995, 4, 12);

        customer.Update(
            "  Jane Smith  ",
            "0909999999",
            "jane@example.com",
            "456 Oak Ave",
            birthDay,
            "Regular",
            "Manager");

        Assert.Equal("Jane Smith", customer.FullName);
        Assert.Equal("0909999999", customer.Mobile);
        Assert.Equal("jane@example.com", customer.Email);
        Assert.Equal("456 Oak Ave", customer.Address);
        Assert.Equal(birthDay, customer.BirthDay);
        Assert.Equal("Regular", customer.Note);
        Assert.Equal("Manager", customer.UpdatedBy);
        Assert.NotNull(customer.UpdatedDateTime);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Update_WithEmptyFullName_ThrowsDomainException(string invalidFullName)
    {
        var customer = Customer.Create("Jane Doe");

        Assert.Throws<DomainException>(() => customer.Update(invalidFullName));
    }
}
