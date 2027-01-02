using Domain.Model.Leerkrachten;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeding;

internal static class LeerkrachtSeeding
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Leerkracht>().HasData(
            new Leerkracht
            {
                Id = 1,
                Naam = "Mevrouw Janssens",
                Email = "mevrouw.janssens@ouderconnect.be",
                Klas = "3A",
                IsKlastitularis = true,
                Lokaal = "A201",
                FotoUrl = "https://gp-id-images-var.generated.photos/eu/variations/thumbs/wDlgyypn6AoNUezM.webp",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-wiskunde"
            },
            new Leerkracht
            {
                Id = 2,
                Naam = "Meneer Peeters",
                Email = "meneer.peeters@ouderconnect.be",
                Klas = "3B",
                IsKlastitularis = true,
                Lokaal = "B104",
                FotoUrl = "https://gp-id-images-var.generated.photos/rl/variations/thumbs/N2UsRImv00STBc8j.webp",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-nederlands"
            },
            new Leerkracht
            {
                Id = 3,
                Naam = "Mevrouw De Smet",
                Email = "mevrouw.desmet@ouderconnect.be",
                Klas = "4A",
                IsKlastitularis = true,
                Lokaal = "B112",
                FotoUrl = "https://gp-id-images-var.generated.photos/pm/variations/thumbs/He2htSpRC7vibcT8.webp",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-engels"
            },
            new Leerkracht
            {
                Id = 4,
                Naam = "Meneer Maes",
                Email = "meneer.maes@ouderconnect.be",
                Klas = "4B",
                IsKlastitularis = true,
                Lokaal = "B115",
                FotoUrl = "https://gp-id-images-var.generated.photos/vu/variations/thumbs/Ev0zgIoL88KRIC3x.webp",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-frans"
            },
            new Leerkracht
            {
                Id = 5,
                Naam = "Mevrouw Vermeulen",
                Email = "mevrouw.vermeulen@ouderconnect.be",
                Klas = "5A",
                IsKlastitularis = true,
                Lokaal = "C203",
                FotoUrl = "https://gp-id-images-var.generated.photos/kt/variations/thumbs/oKH_rdY4zjGlRHu5.webp",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-biologie"
            },
            new Leerkracht
            {
                Id = 6,
                Naam = "Meneer Claes",
                Email = "meneer.claes@ouderconnect.be",
                Klas = "5B",
                IsKlastitularis = true,
                Lokaal = "C105",
                FotoUrl = "https://gp-id-images-var.generated.photos/vq/variations/thumbs/EKl2OPj8ihsrmwVT.webp",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-geschiedenis"
            },
            new Leerkracht
            {
                Id = 7,
                Naam = "Mevrouw Wouters",
                Email = "mevrouw.wouters@ouderconnect.be",
                Klas = "6A",
                IsKlastitularis = true,
                Lokaal = "C108",
                FotoUrl = "https://gp-id-images-var.generated.photos/kq/variations/thumbs/i5H0StT4PFy1CPIy.webp",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-aardrijkskunde"
            },
            new Leerkracht
            {
                Id = 8,
                Naam = "Meneer Goossens",
                Email = "meneer.goossens@ouderconnect.be",
                Klas = "6B",
                IsKlastitularis = true,
                Lokaal = "D301",
                FotoUrl = "https://gp-id-images-var.generated.photos/dy/variations/thumbs/4Go7IPm18RBGuHPG.webp",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-informatica"
            }
        );
    }
}
