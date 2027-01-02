using Domain.Model.Afspraken;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AfspraakConfiguration : IEntityTypeConfiguration<Afspraak>
{
    public void Configure(EntityTypeBuilder<Afspraak> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Onderwerp)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Modus)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.Locatie)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne(a => a.Kind)
            .WithMany(k => k.Afspraken)
            .HasForeignKey(a => a.KindId)
            .OnDelete(DeleteBehavior.Cascade);

        // De relatie Afspraak -> Leerkracht (en de delete-rule) wordt in LeerkrachtConfiguration geconfigureerd.
        builder.HasOne(a => a.Vak)
            .WithMany()
            .HasForeignKey(a => a.VakId)
            .OnDelete(DeleteBehavior.Restrict);

        // Startafspraken: elke leerkracht heeft twee afspraken, verspreid over twee avonden.
        // De tijden zijn geldige tijdsloten (17:40-21:20, blokken van 20 minuten, pauze 19:20-19:40).
        builder.HasData(
            new Afspraak
            {
                Id = 1,
                KindId = 1,
                LeerkrachtId = 1,
                VakId = 1,
                Onderwerp = "Wiskunde",
                DatumTijd = new DateTime(2027, 3, 9, 17, 40, 0),
                Modus = "Fysiek",
                Locatie = "A201"
            },
            new Afspraak
            {
                Id = 2,
                KindId = 3,
                LeerkrachtId = 2,
                VakId = 2,
                Onderwerp = "Nederlands",
                DatumTijd = new DateTime(2027, 3, 9, 18, 0, 0),
                Modus = "Fysiek",
                Locatie = "B104"
            },
            new Afspraak
            {
                Id = 3,
                KindId = 5,
                LeerkrachtId = 3,
                VakId = 3,
                Onderwerp = "Engels",
                DatumTijd = new DateTime(2027, 3, 9, 18, 20, 0),
                Modus = "Online",
                Locatie = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-engels"
            },
            new Afspraak
            {
                Id = 4,
                KindId = 2,
                LeerkrachtId = 4,
                VakId = 4,
                Onderwerp = "Frans",
                DatumTijd = new DateTime(2027, 3, 9, 18, 40, 0),
                Modus = "Fysiek",
                Locatie = "B115"
            },
            new Afspraak
            {
                Id = 5,
                KindId = 4,
                LeerkrachtId = 5,
                VakId = 5,
                Onderwerp = "Biologie",
                DatumTijd = new DateTime(2027, 3, 9, 19, 0, 0),
                Modus = "Fysiek",
                Locatie = "C203"
            },
            new Afspraak
            {
                Id = 6,
                KindId = 6,
                LeerkrachtId = 6,
                VakId = 6,
                Onderwerp = "Geschiedenis",
                DatumTijd = new DateTime(2027, 3, 9, 19, 40, 0),
                Modus = "Fysiek",
                Locatie = "C105"
            },
            new Afspraak
            {
                Id = 7,
                KindId = 1,
                LeerkrachtId = 7,
                VakId = 7,
                Onderwerp = "Aardrijkskunde",
                DatumTijd = new DateTime(2027, 3, 9, 20, 0, 0),
                Modus = "Online",
                Locatie = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-aardrijkskunde"
            },
            new Afspraak
            {
                Id = 8,
                KindId = 3,
                LeerkrachtId = 8,
                VakId = 8,
                Onderwerp = "Informatica",
                DatumTijd = new DateTime(2027, 3, 9, 20, 20, 0),
                Modus = "Fysiek",
                Locatie = "D301"
            },
            new Afspraak
            {
                Id = 9,
                KindId = 2,
                LeerkrachtId = 1,
                VakId = 8,
                Onderwerp = "Informatica",
                DatumTijd = new DateTime(2027, 3, 10, 18, 0, 0),
                Modus = "Fysiek",
                Locatie = "A201"
            },
            new Afspraak
            {
                Id = 10,
                KindId = 4,
                LeerkrachtId = 2,
                VakId = 3,
                Onderwerp = "Engels",
                DatumTijd = new DateTime(2027, 3, 10, 17, 40, 0),
                Modus = "Online",
                Locatie = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-engels"
            },
            new Afspraak
            {
                Id = 11,
                KindId = 6,
                LeerkrachtId = 3,
                VakId = 4,
                Onderwerp = "Frans",
                DatumTijd = new DateTime(2027, 3, 10, 18, 20, 0),
                Modus = "Fysiek",
                Locatie = "B112"
            },
            new Afspraak
            {
                Id = 12,
                KindId = 1,
                LeerkrachtId = 4,
                VakId = 2,
                Onderwerp = "Nederlands",
                DatumTijd = new DateTime(2027, 3, 10, 18, 40, 0),
                Modus = "Fysiek",
                Locatie = "B115"
            },
            new Afspraak
            {
                Id = 13,
                KindId = 3,
                LeerkrachtId = 5,
                VakId = 1,
                Onderwerp = "Wiskunde",
                DatumTijd = new DateTime(2027, 3, 10, 19, 0, 0),
                Modus = "Fysiek",
                Locatie = "C203"
            },
            new Afspraak
            {
                Id = 14,
                KindId = 5,
                LeerkrachtId = 6,
                VakId = 7,
                Onderwerp = "Aardrijkskunde",
                DatumTijd = new DateTime(2027, 3, 10, 19, 40, 0),
                Modus = "Fysiek",
                Locatie = "C105"
            },
            new Afspraak
            {
                Id = 15,
                KindId = 2,
                LeerkrachtId = 7,
                VakId = 6,
                Onderwerp = "Geschiedenis",
                DatumTijd = new DateTime(2027, 3, 10, 20, 0, 0),
                Modus = "Online",
                Locatie = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-geschiedenis"
            },
            new Afspraak
            {
                Id = 16,
                KindId = 4,
                LeerkrachtId = 8,
                VakId = 1,
                Onderwerp = "Wiskunde",
                DatumTijd = new DateTime(2027, 3, 10, 20, 20, 0),
                Modus = "Fysiek",
                Locatie = "D301"
            }
        );
    }
}
