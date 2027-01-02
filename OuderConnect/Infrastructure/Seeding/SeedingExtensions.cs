using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeding;

public static class SeedingExtensions
{
    /// <summary>
    /// Seed-data voor de WebAPI: ouders, kinderen, vakken, leerkrachten, de koppeling leerkracht-vak,
    /// resultaten en afspraken. Wordt toegepast in <see cref="Contexts.OuderConnectContext.OnModelCreating"/>.
    /// </summary>
    public static void ApplySeeding(this ModelBuilder modelBuilder)
    {
        OuderSeeding.Seed(modelBuilder);
        KindSeeding.Seed(modelBuilder);
        VakSeeding.Seed(modelBuilder);
        LeerkrachtSeeding.Seed(modelBuilder);
        LeerkrachtVakSeeding.Seed(modelBuilder);
        ResultaatSeeding.Seed(modelBuilder);
        AfspraakSeeding.Seed(modelBuilder);
    }
}
