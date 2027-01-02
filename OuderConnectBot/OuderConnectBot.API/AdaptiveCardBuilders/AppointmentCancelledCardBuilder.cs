using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class AppointmentCancelledCardBuilder
    {
        public static string Build(AppointmentCancelledResponse response)
        {
            var card = new AdaptiveCard()
                .SetTitle("Afspraak geannuleerd", "Warning")
                .SetDescription(response.Answer)
                .SetImage(
                    "https://cdn-icons-png.flaticon.com/512/1828/1828665.png",
                    "Afspraak geannuleerd")
                .AddText("Het tijdslot is opnieuw vrijgekomen. Je kan meteen een nieuwe afspraak maken op een ander moment.");

            if (response.Cancelled != null)
            {
                card.AddFacts(new Fact("Geannuleerde afspraak-id:", response.Cancelled.Id.ToString()));
            }

            return card
                .SetQuestion(response.Question)
                .Build();
        }
    }
}
