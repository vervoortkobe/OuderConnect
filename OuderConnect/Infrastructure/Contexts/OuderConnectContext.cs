using Domain.Model.Afspraken;
using Domain.Model.Kinderen;
using Domain.Model.Leerkrachten;
using Domain.Model.Ouders;
using Domain.Model.Resultaten;
using Domain.Model.Vakken;
using Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Contexts;

public class OuderConnectContext : DbContext
{
    public DbSet<Ouder> Ouders => Set<Ouder>();

    public DbSet<Kind> Kinderen => Set<Kind>();

    public DbSet<Leerkracht> Leerkrachten => Set<Leerkracht>();

    public DbSet<Vak> Vakken => Set<Vak>();

    public DbSet<LeerkrachtVak> LeerkrachtVakken => Set<LeerkrachtVak>();

    public DbSet<Afspraak> Afspraken => Set<Afspraak>();

    public DbSet<Resultaat> Resultaten => Set<Resultaat>();

    public OuderConnectContext(DbContextOptions<OuderConnectContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OuderConnectContext).Assembly);
        modelBuilder.ApplySeeding();
    }
}
