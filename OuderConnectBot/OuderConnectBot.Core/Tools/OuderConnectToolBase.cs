using CardsBot.Core.Models;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace CardsBot.Core.Tools
{
    public abstract class OuderConnectToolBase
    {
        protected HttpClient HttpClient { get; }

        protected OuderConnectToolBase()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var baseAddress = config["OuderConnectApi:Url"]
                ?? throw new InvalidOperationException("OuderConnectApi:Url is not configured in appsettings.json.");

            if (!baseAddress.EndsWith('/'))
            {
                baseAddress += "/";
            }

            HttpClient = new HttpClient
            {
                BaseAddress = new Uri(baseAddress)
            };
        }

        protected static async Task<ToolResult<T>> ToResultAsync<T>(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return new ToolResult<T>
                {
                    Success = true,
                    StatusCode = (int)response.StatusCode,
                    Data = await response.Content.ReadFromJsonAsync<T>()
                };
            }

            return new ToolResult<T>
            {
                Success = false,
                StatusCode = (int)response.StatusCode,
                Error = await ReadErrorAsync(response)
            };
        }

        protected static async Task<string> ReadErrorAsync(HttpResponseMessage response)
        {
            try
            {
                var body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);

                if (doc.RootElement.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
                    return detail.GetString() ?? "Onbekende fout.";
                if (doc.RootElement.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                    return title.GetString() ?? "Onbekende fout.";
                if (doc.RootElement.TryGetProperty("errors", out var errors))
                    return errors.ToString();
            }
            catch
            {
                // Geen JSON-antwoord; val terug op de HTTP-status.
            }

            return response.ReasonPhrase ?? "Onbekende fout.";
        }

        protected static bool TryParseDatumTijd(string value, out DateTime result)
        {
            string[] formats =
            {
                "dd/MM/yyyy HH:mm",
                "dd/MM/yyyy HH:mm:ss",
                "d/M/yyyy HH:mm",
                "d/M/yyyy H:mm",
                "yyyy-MM-ddTHH:mm",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-dd HH:mm",
                "yyyy-MM-dd HH:mm:ss"
            };

            if (DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return true;
            }

            return DateTime.TryParse(value, CultureInfo.GetCultureInfo("nl-BE"), DateTimeStyles.None, out result);
        }
    }
}
