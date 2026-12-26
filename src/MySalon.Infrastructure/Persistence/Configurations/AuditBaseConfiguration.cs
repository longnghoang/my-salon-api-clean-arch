using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySalon.Domain.Common;

namespace MySalon.Infrastructure.Persistence.Configurations;

internal abstract class AuditBaseConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : Entity
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn();
        builder.Property(x => x.CreatedBy).IsRequired().HasDefaultValue("Admin").HasMaxLength(100);
        builder.Property(x => x.CreatedDateTime).IsRequired().HasDefaultValueSql("getUtcDate()");
        builder.Property(x => x.UpdatedBy).IsRequired(false).HasMaxLength(100);
        builder.Property(x => x.UpdatedDateTime).IsRequired(false);
    }
}
