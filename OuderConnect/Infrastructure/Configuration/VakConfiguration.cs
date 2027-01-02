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

        builder.HasMany(v => v.Leerkrachten)
            .WithOne(l => l.Vak)
            .HasForeignKey(l => l.VakId)
            .OnDelete(DeleteBehavior.Restrict);

        // Startlijst van vakken die in de leerkrachtencatalogus gebruikt worden.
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
