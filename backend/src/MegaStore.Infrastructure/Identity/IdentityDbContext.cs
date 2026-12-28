using MegaStore.Domain.Identity.Entities;
using MegaStore.Infrastructure.Identity.Configurations;
using Microsoft.EntityFrameworkCore;

namespace MegaStore.Infrastructure.Identity;

public sealed class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
    {
        
    }
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }
}