using Domain.Model.Resultaten;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeding;

internal static class ResultaatSeeding
{
    private const int AantalKinderen = 22;
    private const int AantalVakken = 8;

    public static void Seed(ModelBuilder modelBuilder)
    {
        // Elk van de 22 kinderen heeft een resultaat voor elk van de 8 vakken (176 resultaten).
        var resultaten = new List<Resultaat>();

        for (var kindId = 1; kindId <= AantalKinderen; kindId++)
        {
            for (var vakId = 1; vakId <= AantalVakken; vakId++)
            {
                var punt = 8m
                    + ((kindId * 7 + vakId * 3) % 10)
                    + (((kindId + vakId) % 4 == 0) ? 0.5m : 0m);

                resultaten.Add(new Resultaat
                {
                    Id = (kindId - 1) * AantalVakken + vakId,
                    KindId = kindId,
                    VakId = vakId,
                    Punt = punt
                });
            }
        }

        modelBuilder.Entity<Resultaat>().HasData(resultaten);
    }
}
