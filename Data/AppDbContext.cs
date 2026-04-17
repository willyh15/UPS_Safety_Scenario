using Microsoft.EntityFrameworkCore;

namespace SafetyScenarioBlazor.Data;

public class AppDbContext : DbContext
{
    public DbSet<ScenarioEntity> Scenarios => Set<ScenarioEntity>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ScenarioEntity>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.ImagePath).HasMaxLength(500);
            entity.Property(x => x.RouteContext).HasMaxLength(1000);
            entity.Property(x => x.SituationContext).HasMaxLength(1000);
        });
    }
}