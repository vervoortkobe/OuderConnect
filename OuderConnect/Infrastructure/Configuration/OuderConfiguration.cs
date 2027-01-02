using Domain.Model.Ouders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class OuderConfiguration : IEntityTypeConfiguration<Ouder>
{
    public void Configure(EntityTypeBuilder<Ouder> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Naam)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(o => o.Email)
            .IsUnique();

        builder.Property(o => o.TelefoonNummer)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(o => o.Voorkeur)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasMany(o => o.Kinderen)
            .WithOne(k => k.Ouder)
            .HasForeignKey(k => k.OuderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Startouders met hun kinderen.
        builder.HasData(
            new Ouder
            {
                Id = 1,
                Naam = "Annelies De Backer",
                Email = "annelies.debacker@example.com",
                TelefoonNummer = "0470111222",
                Voorkeur = "Fysiek"
            },
            new Ouder
            {
                Id = 2,
                Naam = "Bart Van den Broeck",
                Email = "bart.vandenbroeck@example.com",
                TelefoonNummer = "0470333444",
                Voorkeur = "Online"
            },
            new Ouder
            {
                Id = 3,
                Naam = "Els Verstraeten",
                Email = "els.verstraeten@example.com",
                TelefoonNummer = "0470555666",
                Voorkeur = "Fysiek"
            }
        );
    }
}
