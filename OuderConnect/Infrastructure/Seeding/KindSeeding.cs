using Domain.Model.Kinderen;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeding;

internal static class KindSeeding
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // 22 kinderen: elk kind hoort bij een bestaande ouder en heeft resultaten voor alle vakken.
        modelBuilder.Entity<Kind>().HasData(
            new Kind { Id = 1, Naam = "Lotte De Backer", Klas = "3A", OuderId = 1 },
            new Kind { Id = 2, Naam = "Finn De Backer", Klas = "5A", OuderId = 1 },
            new Kind { Id = 3, Naam = "Noah Van den Broeck", Klas = "4A", OuderId = 2 },
            new Kind { Id = 4, Naam = "Emma Van den Broeck", Klas = "6A", OuderId = 2 },
            new Kind { Id = 5, Naam = "Jules Verstraeten", Klas = "3B", OuderId = 3 },
            new Kind { Id = 6, Naam = "Marie Verstraeten", Klas = "4B", OuderId = 3 },
            new Kind { Id = 7, Naam = "Lucas De Backer", Klas = "4A", OuderId = 1 },
            new Kind { Id = 8, Naam = "Nora De Backer", Klas = "6B", OuderId = 1 },
            new Kind { Id = 9, Naam = "Liam Van den Broeck", Klas = "3A", OuderId = 2 },
            new Kind { Id = 10, Naam = "Olivia Van den Broeck", Klas = "5B", OuderId = 2 },
            new Kind { Id = 11, Naam = "Bram Verstraeten", Klas = "5A", OuderId = 3 },
            new Kind { Id = 12, Naam = "Ella Verstraeten", Klas = "6A", OuderId = 3 },
            new Kind { Id = 13, Naam = "Milan Vangeel", Klas = "3A", OuderId = 4 },
            new Kind { Id = 14, Naam = "Lien Vangeel", Klas = "4A", OuderId = 4 },
            new Kind { Id = 15, Naam = "Seppe Vangeel", Klas = "5A", OuderId = 4 },
            new Kind { Id = 16, Naam = "Fien Vangeel", Klas = "6A", OuderId = 4 },
            new Kind { Id = 17, Naam = "Tuur Vangeel", Klas = "3B", OuderId = 4 },
            new Kind { Id = 18, Naam = "Wout Vermeersch", Klas = "3B", OuderId = 5 },
            new Kind { Id = 19, Naam = "Kaat Vermeersch", Klas = "4B", OuderId = 5 },
            new Kind { Id = 20, Naam = "Lars Vermeersch", Klas = "5B", OuderId = 5 },
            new Kind { Id = 21, Naam = "Mila Vermeersch", Klas = "6B", OuderId = 5 },
            new Kind { Id = 22, Naam = "Jef Vermeersch", Klas = "4A", OuderId = 5 }
        );
    }
}
