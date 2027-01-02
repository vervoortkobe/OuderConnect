using CardsBot.API.CoreResponses;
using System.Globalization;
using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class AppointmentBookedCardBuilder
    {
        public static string Build(AppointmentBookedResponse response)
        {
            var appointment = response.Appointment;

            var body = new List<object>
            {
                new
                {
                    type = "Container",
                    style = "emphasis",
                    items = new object[]
                    {
                        new
                        {
                            type = "ColumnSet",
                            columns = new object[]
                            {
                                new
                                {
                                    type = "Column",
                                    width = "auto",
                                    items = new object[]
                                    {
                                        new
                                        {
                                            type = "Image",
                                            url = "https://cdn-icons-png.flaticon.com/512/2693/2693507.png",
                                            size = "Small",
                                            altText = "Afspraak geboekt",
                                            pixelWidth = 48,
                                            pixelHeight = 48
                                        }
                                    }
                                },
                                new
                                {
                                    type = "Column",
                                    width = "stretch",
                                    items = new object[]
                                    {
                                        new
                                        {
                                            type = "TextBlock",
                                            text = "Afspraak geboekt",
                                            weight = "Bolder",
                                            size = "Large",
                                            color = "Good",
                                            wrap = true
                                        },
                                        new
                                        {
                                            type = "TextBlock",
                                            text = response.Answer,
                                            wrap = true,
                                            spacing = "Small"
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            if (appointment != null)
            {
                var datumTekst = appointment.DatumTijd == default
                    ? "Onbekend"
                    : Capitalize(appointment.DatumTijd.ToString("dddd dd MMMM yyyy 'om' HH:mm", new CultureInfo("nl-BE")));

                body.Add(new
                {
                    type = "Container",
                    spacing = "Medium",
                    items = new object[]
                    {
                        new
                        {
                            type = "TextBlock",
                            text = "Details van de afspraak",
                            weight = "Bolder",
                            size = "Medium",
                            color = "Accent",
                            wrap = true
                        },
                        new
                        {
                            type = "FactSet",
                            facts = new object[]
                            {
                                new { title = "Afspraak-id:", value = appointment.Id.ToString() },
                                new { title = "Leerkracht:", value = appointment.LeerkrachtNaam },
                                new { title = "Onderwerp:", value = appointment.Onderwerp },
                                new { title = "Datum en tijd:", value = datumTekst },
                                new { title = "Type gesprek:", value = appointment.Modus },
                                new { title = "Locatie:", value = appointment.Locatie },
                                new { title = "Kind-id:", value = appointment.KindId.ToString() }
                            }
                        }
                    }
                });
            }

            if (!string.IsNullOrWhiteSpace(response.Question))
            {
                body.Add(new
                {
                    type = "TextBlock",
                    text = response.Question,
                    wrap = true,
                    spacing = "Medium",
                    isSubtle = true
                });
            }

            var adaptiveCard = new Dictionary<string, object>
            {
                ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
                ["type"] = "AdaptiveCard",
                ["version"] = "1.0",
                ["body"] = body
            };

            return JsonSerializer.Serialize(adaptiveCard);
        }

        private static string Capitalize(string value)
        {
            return string.IsNullOrEmpty(value) ? value : char.ToUpper(value[0]) + value[1..];
        }
    }
}
