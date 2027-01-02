using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class DoubleBookingCardBuilder
    {
        public static string Build(DoubleBookingResponse response)
        {
            var card = new AdaptiveCard()
                .SetTitle("Dubbele boeking voorkomen", "Warning")
                .SetDescription(response.Answer)
                .SetImage(
                    "https://cdn-icons-png.flaticon.com/512/1828/1828640.png",
                    "Dubbele boeking");

            if (!string.IsNullOrWhiteSpace(response.Conflict?.Melding))
            {
                card.AddText(response.Conflict.Melding, "Attention");
            }

            return card
                .AddText("Kies een ander tijdslot zodat de ouder of leerkracht niet dubbel geboekt wordt.")
                .SetQuestion(response.Question)
                .Build();
        }
    }
}
