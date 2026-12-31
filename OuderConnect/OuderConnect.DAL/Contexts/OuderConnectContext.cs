using Microsoft.EntityFrameworkCore;

namespace OuderConnect.DAL.Contexts
{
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
}