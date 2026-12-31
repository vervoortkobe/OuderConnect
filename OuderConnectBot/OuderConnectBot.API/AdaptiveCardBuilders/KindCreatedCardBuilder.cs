using System.Text.Json;
using CardsBot.Core.Tools;
using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public static class KindCreatedCardBuilder
    {
        public static string Build(string response)
        {
            var dto = JsonSerializer.Deserialize<KindCreatedResponse>(response) ?? new KindCreatedResponse();

            return new AdaptiveCardBuilder()
                .AddTextBlock($"Nieuw Kind - {dto.Naam}", "Large", "Bolder")
                .AddImage("https://via.placeholder.com/150/8BC34A/FFFFFF?text=Child", "Medium")
                .AddFactSet(new List<(string, string)>
                {
                    ("Naam:", dto.Naam),
                    ("Klas:", dto.Klas),
                    ("Ouder:", dto.OuderNaam)
                })
                .AddTextBlock("Het kind is succesvol aan het ouderprofiel toegevoegd!", "Medium")
                .Build();
        }
    }
}