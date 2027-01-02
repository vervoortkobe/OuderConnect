using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class KindCreatedCardBuilder
    {
        public static string Build(KindCreatedResponse response)
        {
            var kind = response.Kind;

            var card = new AdaptiveCard()
                .SetTitle("Kind toegevoegd", "Accent")
                .SetDescription(response.Answer)
                .SetImage(
                    "https://cdn-icons-png.flaticon.com/512/2997/2997310.png",
                    "Kind toegevoegd");

            if (kind != null)
            {
                card.AddFacts("Gegevens van het kind", new[]
                {
                    new Fact("Naam:", kind.Naam),
                    new Fact("Klas:", kind.Klas),
                    new Fact("Ouder-id:", kind.OuderId.ToString())
                });
            }

            return card
                .SetQuestion(response.Question)
                .Build();
        }
    }
}
