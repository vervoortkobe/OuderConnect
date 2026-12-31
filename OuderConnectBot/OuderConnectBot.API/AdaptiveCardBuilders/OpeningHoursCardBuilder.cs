using CardsBot.API.CoreResponses;
using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class OpeningHoursCardBuilder
    {
        public static string Build(OpeningHoursResponse response)
        {
            var body = new List<object>();

            body.Add(new
            {
                type = "Image",
                url = response.HeaderImageUrl,
                size = "stretch",
                altText = "Restaurant image"
            });

            body.Add(new
            {
                type = "TextBlock",
                text = "Our Opening Hours",
                weight = "Bolder",
                size = "Large",
                spacing = "Medium",
                horizontalAlignment = "Center"
            });

            body.Add(new
            {
                type = "TextBlock",
                text = response.Description,
                wrap = true,
                isSubtle = true,
                spacing = "Small",
                horizontalAlignment = "Center"
            });

            bool firstDay = true;
            foreach (var hour in response.OpeningHours)
            {
                body.Add(new
                {
                    type = "Container",
                    separator = !firstDay,
                    spacing = "Medium",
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
                                            type = "TextBlock",
                                            text = hour.Day,
                                            weight = "Bolder",
                                            wrap = true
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
                                            text = hour.OpeningTime + " - " + hour.ClosingTime,
                                            wrap = true,
                                            horizontalAlignment = "Right"
                                        }
                                    }
                                }
                            }
                        }
                    }
                });

                firstDay = false;
            }

            var adaptiveCard = new Dictionary<string, object>
            {
                ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
                ["type"] = "AdaptiveCard",
                ["version"] = "1.0",
                ["body"] = body
            };

            return JsonSerializer.Serialize(adaptiveCard, new JsonSerializerOptions());
        }

    }
}
