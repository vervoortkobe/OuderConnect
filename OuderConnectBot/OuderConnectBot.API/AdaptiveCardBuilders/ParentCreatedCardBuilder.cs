using CardsBot.API.CoreResponses;
using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class ParentCreatedCardBuilder
    {
        public static string Build(ParentCreatedResponse response)
        {
            var parent = response.Parent;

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
                                            url = "https://cdn-icons-png.flaticon.com/512/4140/4140048.png",
                                            size = "Small",
                                            altText = "Ouderprofiel",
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
                                            text = "Ouderprofiel aangemaakt",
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

            if (parent != null)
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
                            text = "Gegevens van het ouderprofiel",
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
                                new { title = "Naam:", value = parent.Naam },
                                new { title = "E-mail:", value = parent.Email },
                                new { title = "Telefoonnummer:", value = parent.TelefoonNummer },
                                new { title = "Voorkeur:", value = parent.Voorkeur }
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
