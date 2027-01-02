using Domain.Model.Leerkrachten;
using Domain.Model.Vakken;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class VakConfiguration : IEntityTypeConfiguration<Vak>
{
    public void Configure(EntityTypeBuilder<Vak> builder)
    {
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Naam)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(v => v.Naam)
            .IsUnique();

        // Veel-op-veel: een vak wordt door meerdere leerkrachten gegeven en een leerkracht kan meerdere vakken geven.
        builder.HasMany(v => v.Leerkrachten)
            .WithMany(l => l.Vakken)
            .UsingEntity<LeerkrachtVak>(
                j => j.HasOne(jv => jv.Leerkracht)
                    .WithMany()
                    .HasForeignKey(jv => jv.LeerkrachtId)
                    .OnDelete(DeleteBehavior.Cascade),
                j => j.HasOne(jv => jv.Vak)
                    .WithMany()
                    .HasForeignKey(jv => jv.VakId)
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey(jv => new { jv.LeerkrachtId, jv.VakId });

                    // Seed: elke leerkracht geeft meerdere vakken.
                    j.HasData(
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
                });

        // Startlijst van vakken.
        builder.HasData(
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
