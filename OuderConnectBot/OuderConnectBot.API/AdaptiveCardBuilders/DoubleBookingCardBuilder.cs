using CardsBot.API.CoreResponses;
using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class DoubleBookingCardBuilder
    {
        public static string Build(DoubleBookingResponse response)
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
                                            url = "https://cdn-icons-png.flaticon.com/512/1828/1828640.png",
                                            size = "Small",
                                            altText = "Dubbele boeking",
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
                                            text = "Dubbele boeking voorkomen",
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
                }
            };

            if (!string.IsNullOrWhiteSpace(response.Conflict?.Melding))
            {
                body.Add(new
                {
                    type = "TextBlock",
                    text = response.Conflict.Melding,
                    wrap = true,
                    spacing = "Medium",
                    color = "Attention"
                });
            }

            body.Add(new
            {
                type = "TextBlock",
                text = "Kies een ander tijdslot zodat de ouder niet twee afspraken op hetzelfde moment heeft.",
                wrap = true,
                spacing = "Medium"
            });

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
