using Domain.Model.Leerkrachten;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeding;

internal static class LeerkrachtVakSeeding
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // Elke leerkracht geeft meerdere vakken.
        modelBuilder.Entity<LeerkrachtVak>().HasData(
            new LeerkrachtVak { LeerkrachtId = 1, VakId = 1 }, // Mevrouw Janssens: Wiskunde
            new LeerkrachtVak { LeerkrachtId = 1, VakId = 8 }, // Mevrouw Janssens: Informatica
            new LeerkrachtVak { LeerkrachtId = 2, VakId = 2 }, // Meneer Peeters: Nederlands
            new LeerkrachtVak { LeerkrachtId = 2, VakId = 3 }, // Meneer Peeters: Engels
            new LeerkrachtVak { LeerkrachtId = 3, VakId = 3 }, // Mevrouw De Smet: Engels
            new LeerkrachtVak { LeerkrachtId = 3, VakId = 4 }, // Mevrouw De Smet: Frans
            new LeerkrachtVak { LeerkrachtId = 4, VakId = 4 }, // Meneer Maes: Frans
            new LeerkrachtVak { LeerkrachtId = 4, VakId = 2 }, // Meneer Maes: Nederlands
            new LeerkrachtVak { LeerkrachtId = 5, VakId = 5 }, // Mevrouw Vermeulen: Biologie
            new LeerkrachtVak { LeerkrachtId = 5, VakId = 1 }, // Mevrouw Vermeulen: Wiskunde
            new LeerkrachtVak { LeerkrachtId = 6, VakId = 6 }, // Meneer Claes: Geschiedenis
            new LeerkrachtVak { LeerkrachtId = 6, VakId = 7 }, // Meneer Claes: Aardrijkskunde
            new LeerkrachtVak { LeerkrachtId = 7, VakId = 7 }, // Mevrouw Wouters: Aardrijkskunde
            new LeerkrachtVak { LeerkrachtId = 7, VakId = 6 }, // Mevrouw Wouters: Geschiedenis
            new LeerkrachtVak { LeerkrachtId = 8, VakId = 8 }, // Meneer Goossens: Informatica
            new LeerkrachtVak { LeerkrachtId = 8, VakId = 1 }  // Meneer Goossens: Wiskunde
        );
    }
}
