using CardsBot.API.CoreResponses;
using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class AppointmentCancelledCardBuilder
    {
        public static string Build(AppointmentCancelledResponse response)
        {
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
                                            url = "https://cdn-icons-png.flaticon.com/512/1828/1828665.png",
                                            size = "Small",
                                            altText = "Afspraak geannuleerd",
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
                                            text = "Afspraak geannuleerd",
                                            weight = "Bolder",
                                            size = "Large",
                                            color = "Warning",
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
                },
                new
                {
                    type = "TextBlock",
                    text = "Het tijdslot is opnieuw vrijgekomen. Je kan meteen een nieuwe afspraak maken op een ander moment.",
                    wrap = true,
                    spacing = "Medium"
                }
            };

            if (response.Cancelled != null)
            {
                body.Add(new
                {
                    type = "FactSet",
                    spacing = "Medium",
                    facts = new object[]
                    {
                        new { title = "Geannuleerde afspraak-id:", value = response.Cancelled.Id.ToString() }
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
    }
}
