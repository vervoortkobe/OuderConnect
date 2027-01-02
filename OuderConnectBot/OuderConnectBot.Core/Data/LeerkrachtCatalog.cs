using CardsBot.Core.Models;

namespace CardsBot.Core.Data
{
    /// <summary>
    /// Demo-catalogus van leerkrachten voor het zoeken op naam, vak of klas.
    /// De afspraken zelf worden in de database (via de WebAPI) opgeslagen.
    /// </summary>
    public static class LeerkrachtCatalog
    {
        public static readonly List<LeerkrachtModel> Leerkrachten = new()
        {
            new LeerkrachtModel
            {
                Naam = "Mevrouw Janssens",
                Vak = "Wiskunde",
                Klas = "3A",
                IsKlastitularis = true,
                Lokaal = "A201",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-wiskunde"
            },
            new LeerkrachtModel
            {
                Naam = "Meneer Peeters",
                Vak = "Nederlands",
                Klas = "3B",
                IsKlastitularis = true,
                Lokaal = "B104",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/3135/3135715.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-nederlands"
            },
            new LeerkrachtModel
            {
                Naam = "Mevrouw De Smet",
                Vak = "Engels",
                Klas = "4A",
                IsKlastitularis = true,
                Lokaal = "B112",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-engels"
            },
            new LeerkrachtModel
            {
                Naam = "Meneer Maes",
                Vak = "Frans",
                Klas = "4B",
                IsKlastitularis = true,
                Lokaal = "B115",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/3135/3135715.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-frans"
            },
            new LeerkrachtModel
            {
                Naam = "Mevrouw Vermeulen",
                Vak = "Biologie",
                Klas = "5A",
                IsKlastitularis = true,
                Lokaal = "C203",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-biologie"
            },
            new LeerkrachtModel
            {
                Naam = "Meneer Claes",
                Vak = "Geschiedenis",
                Klas = "5B",
                IsKlastitularis = true,
                Lokaal = "C105",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/3135/3135715.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-geschiedenis"
            },
            new LeerkrachtModel
            {
                Naam = "Mevrouw Wouters",
                Vak = "Aardrijkskunde",
                Klas = "6A",
                IsKlastitularis = true,
                Lokaal = "C108",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-aardrijkskunde"
            },
            new LeerkrachtModel
            {
                Naam = "Meneer Goossens",
                Vak = "Informatica",
                Klas = "6B",
                IsKlastitularis = true,
                Lokaal = "D301",
                FotoUrl = "https://cdn-icons-png.flaticon.com/512/3135/3135715.png",
                TeamsUrl = "https://teams.microsoft.com/l/meetup-join/ouderconnect-demo-informatica"
            }
        };
    }
}
