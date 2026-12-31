using CardsBot.API.CoreResponses;
using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class DishesCardBuilder
    {
        public static string Build(DishesResponse response)
        {
            var body = new List<object>();

            body.Add(new
            {
                type = "TextBlock",
                text = response.Answer,
                wrap = true,
                weight = "Bolder",
                size = "Medium"
            });

            bool firstDish = true;
            foreach (var dish in response.Dishes)
            {
                body.Add(new
                {
                    type = "Container",
                    separator = !firstDish,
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
                                    type = "Image",
                                    url = dish.ImageUrl,
                                    size = "Medium",
                                    altText = dish.Name,
                                    style = "Person",
                                    pixelHeight = 80,
                                    pixelWidth = 80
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
                                    text = dish.Name,
                                    weight = "Bolder",
                                    wrap = true
                                },
                                new
                                {
                                    type = "TextBlock",
                                    text = dish.Description,
                                    wrap = true
                                },
                                new
                                {
                                    type = "TextBlock",
                                    text = dish.Price + " euro",
                                    wrap = true
                                }
                            }
                        }
                    }
                }
                    }
                });

                firstDish = false;
            }

            body.Add(new
            {
                type = "TextBlock",
                text = response.Question,
                wrap = true,
                spacing = "Medium"
            });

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
