
using MarketPulse.Domain.Entities;
using MarketPulse.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace MarketPulse.Infrastructure.Persistence;

public class MarketPulseDbContext : DbContext
{
    public MarketPulseDbContext(
        DbContextOptions<MarketPulseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Instrument> Instruments => Set<Instrument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new InstrumentConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
