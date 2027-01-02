using CardsBot.API.CoreResponses;
using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class KindCreatedCardBuilder
    {
        public static string Build(KindCreatedResponse response)
        {
            var kind = response.Kind;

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
                                            url = "https://cdn-icons-png.flaticon.com/512/2997/2997310.png",
                                            size = "Small",
                                            altText = "Kind toegevoegd",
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
                                            text = "Kind toegevoegd",
                                            weight = "Bolder",
                                            size = "Large",
                                            color = "Accent",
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

            if (kind != null)
            {
                body.Add(new
                {
                    type = "Container",
                    spacing = "Medium",
                    items = new object[]
                    {
                        new
                        {
                            type = "TextBlock",
                            text = "Gegevens van het kind",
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
                                new { title = "Naam:", value = kind.Naam },
                                new { title = "Klas:", value = kind.Klas },
                                new { title = "Ouder-id:", value = kind.OuderId.ToString() }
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
    }
}
