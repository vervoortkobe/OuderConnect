using System.Text.Json;
using CardsBot.Core.Tools;
using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public static class ParentCreatedCardBuilder
    {
        public static string Build(string response)
        {
            var dto = JsonSerializer.Deserialize<ParentCreatedResponse>(response) ?? new ParentCreatedResponse();

            return new AdaptiveCardBuilder()
                .AddTextBlock($"Nieuw Ouder Profiel - {dto.Naam}", "Large", "Bolder")
                .AddImage("https://via.placeholder.com/150/33C1FF/FFFFFF?text=Parent", "Medium")
                .AddFactSet(new List<(string, string)>
                {
                    ("Naam:", dto.Naam),
                    ("Email:", dto.Email),
                    ("Telefoon:", dto.TelefoonNummer),
                    ("Voorkeur:", dto.Voorkeur)
                })
                .AddTextBlock("Het ouderprofiel is succesvol aangemaakt!", "Medium")
                .Build();
        }
    }
}