using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySalon.Domain.Customers;

namespace MySalon.Infrastructure.Persistence.Configurations;

internal sealed class CustomerConfiguration : AuditBaseConfiguration<Customer>
{
    public override void Configure(EntityTypeBuilder<Customer> builder)
    {
        base.Configure(builder);

        builder.ToTable("Customer");

        builder.Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(Customer.MaxCodeLength)
            .HasComputedColumnSql("CONCAT('KH-', [Id])")
            .ValueGeneratedOnAddOrUpdate();

        builder.Property(c => c.FullName)
            .IsRequired()
            .HasMaxLength(Customer.MaxFullNameLength);

        builder.Property(c => c.Mobile)
            .IsRequired(false)
            .HasMaxLength(Customer.MaxMobileLength);

        builder.Property(c => c.Email)
            .HasMaxLength(Customer.MaxEmailLength);

        builder.Property(c => c.Address)
            .HasMaxLength(Customer.MaxAddressLength);

        builder.Property(c => c.BirthDay)
            .HasColumnType("datetime2");

        builder.Property(c => c.Note)
            .HasMaxLength(Customer.MaxNoteLength);
    }
}
