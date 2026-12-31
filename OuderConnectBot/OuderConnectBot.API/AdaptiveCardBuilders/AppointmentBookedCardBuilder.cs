using System.Text.Json;
using CardsBot.Core.Tools;
using CardsBot.API.CoreResponses;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public static class AppointmentBookedCardBuilder
    {
        public static string Build(string response)
        {
            var dto = JsonSerializer.Deserialize<AppointmentBookedResponse>(response) ?? new AppointmentBookedResponse();

            return new AdaptiveCardBuilder()
                .AddTextBlock("Afspraak Geboekt", "Large", "Bolder")
                .AddImage("https://via.placeholder.com/150/FFC107/FFFFFF?text=Appointment", "Medium")
                .AddFactSet(new List<(string, string)>
                {
                    ("Leerkracht:", dto.LeerkrachtNaam),
                    ("Onderwerp:", dto.Onderwerp),
                    ("Datum/Tijd:", dto.DatumTijd),
                    ("Modus:", dto.Modus),
                    ("Locatie:", dto.Locatie)
                })
                .AddTextBlock("De afspraak is succesvol geboekt! Er wordt geen dubbele boeking gemaakt.", "Medium")
                .Build();
        }
    }
}