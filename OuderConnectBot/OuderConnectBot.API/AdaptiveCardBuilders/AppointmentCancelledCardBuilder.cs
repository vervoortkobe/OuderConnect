using System.Text.Json;
using CardsBot.Core.Tools;
using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public static class AppointmentCancelledCardBuilder
    {
        public static string Build(string response)
        {
            return new AdaptiveCardBuilder()
                .AddTextBlock("Afspraak Verwijderd", "Large", "Bolder")
                .AddImage("https://via.placeholder.com/150/9C27B0/FFFFFF?text=Cancel", "Medium")
                .AddTextBlock("De afspraak is succesvol geannuleerd. Het tijdslot is weer vrijgekomen.", "Medium")
                .AddTextBlock("Er kan een nieuwe afspraak worden gemaakt op een ander tijdstip.", "Medium")
                .Build();
        }
    }
}