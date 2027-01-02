using Domain.Model.Ouders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeding;

internal static class OuderSeeding
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ouder>().HasData(
            new Ouder
            {
                Id = 1,
                Naam = "Annelies De Backer",
                Email = "annelies.debacker@gmail.com",
                TelefoonNummer = "0470111222"
            },
            new Ouder
            {
                Id = 2,
                Naam = "Bart Van den Broeck",
                Email = "bart.vandenbroeck@gmail.com",
                TelefoonNummer = "0470333444"
            },
            new Ouder
            {
                Id = 3,
                Naam = "Els Verstraeten",
                Email = "els.verstraeten@hotmail.com",
                TelefoonNummer = "0470555666"
            },
            new Ouder
            {
                Id = 4,
                Naam = "Koen Vangeel",
                Email = "koen.vangeel@outlook.com",
                TelefoonNummer = "0470777888"
            },
            new Ouder
            {
                Id = 5,
                Naam = "Nathalie Vermeersch",
                Email = "nathalie.vermeersch@telenet.be",
                TelefoonNummer = "0470999000"
            }
        );
    }
}
