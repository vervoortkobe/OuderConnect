using Domain.Model.Vakken;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeding;

internal static class VakSeeding
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vak>().HasData(
            new Vak { Id = 1, Naam = "Wiskunde" },
            new Vak { Id = 2, Naam = "Nederlands" },
            new Vak { Id = 3, Naam = "Engels" },
            new Vak { Id = 4, Naam = "Frans" },
            new Vak { Id = 5, Naam = "Biologie" },
            new Vak { Id = 6, Naam = "Geschiedenis" },
            new Vak { Id = 7, Naam = "Aardrijkskunde" },
            new Vak { Id = 8, Naam = "Informatica" }
        );
    }
}
