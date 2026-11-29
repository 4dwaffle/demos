using Microsoft.EntityFrameworkCore;

namespace EfNextValue.Tests;

public sealed class ExampleDbContext(DbContextOptions<ExampleDbContext> options)
    : DbContext(options)
{
    public DbSet<ExampleEntity> Examples => Set<ExampleEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExampleEntity>(entity =>
        {
            entity.ToTable("Examples");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.Name).HasMaxLength(200);
        });
    }
}
