using Domain.Model.Afspraken;
using Domain.Model.Kinds;
using Domain.Model.Ouders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Contexts;

public class OuderConnectContext : DbContext
{
    public DbSet<Ouder> Ouders => Set<Ouder>();

    public DbSet<Kind> Kinds => Set<Kind>();

    public DbSet<Afspraak> Afspraken => Set<Afspraak>();

    public OuderConnectContext(DbContextOptions<OuderConnectContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OuderConnectContext).Assembly);
    }
}
