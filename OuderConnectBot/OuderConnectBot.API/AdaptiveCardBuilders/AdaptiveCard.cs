using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    /// <summary>
    /// Kleine fluent builder voor de Adaptive Cards van de bot (vergelijkbaar met
    /// <c>new Embed().setTitle(...)</c> in Discord.js).
    /// </summary>
    public class AdaptiveCard
    {
        private string? _title;
        private string _titleColor = "Accent";
        private string? _description;
        private string? _imageUrl;
        private string? _imageAltText;
        private string? _question;
        private readonly List<object> _body = new();

        public AdaptiveCard SetTitle(string title, string color = "Accent")
        {
            _title = title;
            _titleColor = color;
            return this;
        }

        public AdaptiveCard SetDescription(string description)
        {
            _description = description;
            return this;
        }

        public AdaptiveCard SetImage(string url, string? altText = null)
        {
            _imageUrl = url;
            _imageAltText = altText;
            return this;
        }

        public AdaptiveCard AddFacts(string heading, IEnumerable<Fact> facts)
        {
            _body.Add(new
            {
                type = "Container",
                spacing = "Medium",
                items = new object[]
                {
                    new
                    {
                        type = "TextBlock",
                        text = heading,
                        weight = "Bolder",
                        size = "Medium",
                        color = "Accent",
                        wrap = true
                    },
                    new
                    {
                        type = "FactSet",
                        facts = ToJsonFacts(facts)
                    }
                }
            });

            return this;
        }

        public AdaptiveCard AddFacts(params Fact[] facts)
        {
            _body.Add(new
            {
                type = "FactSet",
                spacing = "Medium",
                facts = ToJsonFacts(facts)
            });

            return this;
        }

        public AdaptiveCard AddText(string text, string? color = null)
        {
            if (string.IsNullOrEmpty(color))
            {
                _body.Add(new
                {
                    type = "TextBlock",
                    text,
                    wrap = true,
                    spacing = "Medium"
                });
            }
            else
            {
                _body.Add(new
                {
                    type = "TextBlock",
                    text,
                    wrap = true,
                    spacing = "Medium",
                    color
                });
            }

            return this;
        }

        public AdaptiveCard SetQuestion(string? question)
        {
            _question = question;
            return this;
        }

        public string Build()
        {
            var body = new List<object>();

            if (_title != null || _description != null || _imageUrl != null)
            {
                body.Add(BuildHeader());
            }

            body.AddRange(_body);

            if (!string.IsNullOrWhiteSpace(_question))
            {
                body.Add(new
                {
                    type = "TextBlock",
                    text = _question,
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

        private object BuildHeader()
        {
            var columns = new List<object>();

            if (_imageUrl != null)
            {
                columns.Add(new
                {
                    type = "Column",
                    width = "auto",
                    items = new object[]
                    {
                        new
                        {
                            type = "Image",
                            url = _imageUrl,
                            size = "Small",
                            altText = _imageAltText,
                            pixelWidth = 48,
                            pixelHeight = 48
                        }
                    }
                });
            }

            var titleColumnItems = new List<object>();

            if (_title != null)
            {
                titleColumnItems.Add(new
                {
                    type = "TextBlock",
                    text = _title,
                    weight = "Bolder",
                    size = "Large",
                    color = _titleColor,
                    wrap = true
                });
            }

            if (_description != null)
            {
                titleColumnItems.Add(new
                {
                    type = "TextBlock",
                    text = _description,
                    wrap = true,
                    spacing = "Small"
                });
            }

            columns.Add(new
            {
                type = "Column",
                width = "stretch",
                items = titleColumnItems.ToArray()
            });

            return new
            {
                type = "Container",
                style = "emphasis",
                items = new object[]
                {
                    new
                    {
                        type = "ColumnSet",
                        columns = columns.ToArray()
                    }
                }
            };
        }

        private static object[] ToJsonFacts(IEnumerable<Fact> facts)
        {
            return facts
                .Select(fact => (object)new { title = fact.Title, value = fact.Value })
                .ToArray();
        }
    }
}
