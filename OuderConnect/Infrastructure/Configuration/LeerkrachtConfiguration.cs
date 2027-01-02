using Domain.Model.Leerkrachten;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class LeerkrachtConfiguration : IEntityTypeConfiguration<Leerkracht>
{
    public void Configure(EntityTypeBuilder<Leerkracht> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Naam)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(l => l.Email)
            .IsUnique();

        builder.Property(l => l.Vak)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.Klas)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(l => l.Lokaal)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(l => l.FotoUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(l => l.TeamsUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasMany(l => l.Afspraken)
            .WithOne(a => a.Leerkracht)
            .HasForeignKey(a => a.LeerkrachtId)
            .OnDelete(DeleteBehavior.Restrict);

        // Startcatalogus van leerkrachten (demo-data voor het schoolproject).
        builder.HasData(
            new Leerkracht
            {
                Id = 1,
                Naam = "Mevrouw Janssens",
                Email = "mevrouw.janssens@ouderconnect.be",
                Vak = "Wiskunde",
                Klas = "3A",
                IsKlastitularis = true,
                Lokaal = "A201",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-wiskunde"
            },
            new Leerkracht
            {
                Id = 2,
                Naam = "Meneer Peeters",
                Email = "meneer.peeters@ouderconnect.be",
                Vak = "Nederlands",
                Klas = "3B",
                IsKlastitularis = true,
                Lokaal = "B104",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/3135/3135715.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-nederlands"
            },
            new Leerkracht
            {
                Id = 3,
                Naam = "Mevrouw De Smet",
                Email = "mevrouw.desmet@ouderconnect.be",
                Vak = "Engels",
                Klas = "4A",
                IsKlastitularis = true,
                Lokaal = "B112",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-engels"
            },
            new Leerkracht
            {
                Id = 4,
                Naam = "Meneer Maes",
                Email = "meneer.maes@ouderconnect.be",
                Vak = "Frans",
                Klas = "4B",
                IsKlastitularis = true,
                Lokaal = "B115",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/3135/3135715.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-frans"
            },
            new Leerkracht
            {
                Id = 5,
                Naam = "Mevrouw Vermeulen",
                Email = "mevrouw.vermeulen@ouderconnect.be",
                Vak = "Biologie",
                Klas = "5A",
                IsKlastitularis = true,
                Lokaal = "C203",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-biologie"
            },
            new Leerkracht
            {
                Id = 6,
                Naam = "Meneer Claes",
                Email = "meneer.claes@ouderconnect.be",
                Vak = "Geschiedenis",
                Klas = "5B",
                IsKlastitularis = true,
                Lokaal = "C105",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/3135/3135715.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-geschiedenis"
            },
            new Leerkracht
            {
                Id = 7,
                Naam = "Mevrouw Wouters",
                Email = "mevrouw.wouters@ouderconnect.be",
                Vak = "Aardrijkskunde",
                Klas = "6A",
                IsKlastitularis = true,
                Lokaal = "C108",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-aardrijkskunde"
            },
            new Leerkracht
            {
                Id = 8,
                Naam = "Meneer Goossens",
                Email = "meneer.goossens@ouderconnect.be",
                Vak = "Informatica",
                Klas = "6B",
                IsKlastitularis = true,
                Lokaal = "D301",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/3135/3135715.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-informatica"
            }
        );
    }
}
