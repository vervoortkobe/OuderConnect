using System.Text.Json;
using CardsBot.Core.Tools;
using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public static class DoubleBookingCardBuilder
    {
        public static string Build(string response)
        {
            return new AdaptiveCardBuilder()
                .AddTextBlock("Dubbele Boeking Voorkomen", "Large", "Bolder")
                .AddImage("https://via.placeholder.com/150/FF5722/FFFFFF?text=Warning", "Medium")
                .AddTextBlock("U heeft al een afspraak gepland op dit moment. Wilt u een ander tijdslot kiezen?", "Medium")
                .Build();
        }
    }
}