using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class ParentCreatedCardBuilder
    {
        public static string Build(ParentCreatedResponse response)
        {
            var parent = response.Parent;

            var card = new AdaptiveCard()
                .SetTitle("Ouderprofiel aangemaakt", "Accent")
                .SetDescription(response.Answer)
                .SetImage(
                    "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                    "Ouderprofiel");

            if (parent != null)
            {
                card.AddFacts("Gegevens van het ouderprofiel", new[]
                {
                    new Fact("Naam:", parent.Naam),
                    new Fact("E-mail:", parent.Email),
                    new Fact("Telefoonnummer:", parent.TelefoonNummer)
                });
            }

            return card
                .SetQuestion(response.Question)
                .Build();
        }
    }
}
