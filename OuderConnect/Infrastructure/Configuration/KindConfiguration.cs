using Domain.Model.Kinderen;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class KindConfiguration : IEntityTypeConfiguration<Kind>
{
    public void Configure(EntityTypeBuilder<Kind> builder)
    {
        builder.HasKey(k => k.Id);

        builder.Property(k => k.Naam)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(k => k.Klas)
            .IsRequired()
            .HasMaxLength(10);

        // De relatie Kind -> Ouder (en de delete-rule) wordt in OuderConfiguration geconfigureerd.

        // Startkinderen: twee kinderen per ouder.
        builder.HasData(
            new Kind { Id = 1, Naam = "Lotte De Backer", Klas = "3A", OuderId = 1 },
            new Kind { Id = 2, Naam = "Finn De Backer", Klas = "5A", OuderId = 1 },
            new Kind { Id = 3, Naam = "Noah Van den Broeck", Klas = "4A", OuderId = 2 },
            new Kind { Id = 4, Naam = "Emma Van den Broeck", Klas = "6A", OuderId = 2 },
            new Kind { Id = 5, Naam = "Jules Verstraeten", Klas = "3B", OuderId = 3 },
            new Kind { Id = 6, Naam = "Marie Verstraeten", Klas = "4B", OuderId = 3 }
        );
    }
}
