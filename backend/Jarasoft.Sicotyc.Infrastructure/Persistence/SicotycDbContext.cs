using Jarasoft.Sicotyc.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Jarasoft.Sicotyc.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Jarasoft.Sicotyc.Infrastructure.Persistence;

public class SicotycDbContext 
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public SicotycDbContext(
        DbContextOptions<SicotycDbContext> options)
        : base(options)
    {
    }

    // Add DbSet properties for your entities here
    public DbSet<Ubigeo> Ubigeos => Set<Ubigeo>();
    public DbSet<Company> Companies => Set<Company>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        RecordAuditTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        RecordAuditTimestamps();
        return base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(SicotycDbContext).Assembly);
    }

    private void RecordAuditTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.RecordCreationTime(now);
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.RecordUpdateTime(now);
                entry.Property(entity => entity.CreatedAt).IsModified = false;
            }
        }
    }
}