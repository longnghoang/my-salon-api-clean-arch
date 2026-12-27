using Microsoft.EntityFrameworkCore;
using MySalon.Application.Abstractions.Persistence;
using MySalon.Domain.Customers;

namespace MySalon.Infrastructure.Persistence;

public sealed class MySalonDbContext(DbContextOptions<MySalonDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Customer> Customers => Set<Customer>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return base.SaveChangesAsync(cancellationToken);
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MySalonDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
