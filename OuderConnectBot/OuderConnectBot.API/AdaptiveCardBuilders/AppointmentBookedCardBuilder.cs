using CardsBot.API.CoreResponses;
using System.Globalization;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class AppointmentBookedCardBuilder
    {
        public static string Build(AppointmentBookedResponse response)
        {
            var appointment = response.Appointment;

            var card = new AdaptiveCard()
                .SetTitle("Afspraak geboekt", "Good")
                .SetDescription(response.Answer)
                .SetImage(
                    "https://cdn-icons-png.flaticon.com/512/2693/2693507.png",
                    "Afspraak geboekt");

            if (appointment != null)
            {
                var datumTekst = appointment.DatumTijd == default
                    ? "Onbekend"
                    : appointment.DatumTijd.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

                var facts = new List<Fact>
                {
                    new("Afspraak-id:", appointment.Id.ToString()),
                    new("Leerkracht:", appointment.LeerkrachtNaam)
                };

                if (!string.IsNullOrWhiteSpace(appointment.VakNaam))
                {
                    facts.Add(new Fact("Vak:", appointment.VakNaam));
                }

                facts.AddRange(new[]
                {
                    new Fact("Onderwerp:", appointment.Onderwerp),
                    new Fact("Datum en tijd:", datumTekst),
                    new Fact("Type gesprek:", appointment.Modus),
                    new Fact("Locatie:", appointment.Locatie)
                });

                if (!string.IsNullOrWhiteSpace(appointment.KindNaam))
                {
                    var kindValue = string.IsNullOrWhiteSpace(appointment.Klas)
                        ? appointment.KindNaam
                        : $"{appointment.KindNaam} ({appointment.Klas})";
                    facts.Add(new Fact("Kind:", kindValue));
                }
                else
                {
                    facts.Add(new Fact("Kind-id:", appointment.KindId.ToString()));
                }

                if (!string.IsNullOrWhiteSpace(appointment.OuderNaam))
                {
                    facts.Add(new Fact("Ouder:", appointment.OuderNaam));
                }

                card.AddFacts("Details van de afspraak", facts);
            }

            return card
                .SetQuestion(response.Question)
                .Build();
        }
    }
}
