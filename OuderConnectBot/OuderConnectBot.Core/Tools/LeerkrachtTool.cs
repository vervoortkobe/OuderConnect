using CardsBot.Core.Models;
using System.ComponentModel;
using System.Globalization;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class LeerkrachtTool : OuderConnectToolBase
    {
        [Description("Searches teachers by name, subject and/or class via the API. Returns teacher id, name, e-mail, all subjects they teach (vakken), class, whether they are the homeroom teacher (klastitularis), classroom, photo URL and Teams link. Leave a parameter empty to ignore it.")]
        public async Task<List<LeerkrachtModel>> SearchLeerkrachtenAsync(
            [Description("(Part of) the teacher name, or empty string")] string naam,
            [Description("(Part of) the subject, or empty string")] string vak,
            [Description("Class, for example 3A, or empty string")] string klas)
        {
            var parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(naam))
                parameters.Add($"naam={Uri.EscapeDataString(naam.Trim())}");
            if (!string.IsNullOrWhiteSpace(vak))
                parameters.Add($"vak={Uri.EscapeDataString(vak.Trim())}");
            if (!string.IsNullOrWhiteSpace(klas))
                parameters.Add($"klas={Uri.EscapeDataString(klas.Trim())}");

            var url = parameters.Count == 0
                ? "leerkrachten"
                : $"leerkrachten?{string.Join("&", parameters)}";

            try
            {
                var result = await HttpClient.GetFromJsonAsync<List<LeerkrachtModel>>(url);
                return result ?? new List<LeerkrachtModel>();
            }
            catch (HttpRequestException)
            {
                return new List<LeerkrachtModel>();
            }
        }

        [Description("Gets all teachers who teach a subject by subject id from the API. Use GetAllVakkenAsync first to find the subject id. Returns teacher id, name, e-mail, all subjects they teach (vakken), class, homeroom teacher flag, classroom, photo URL and Teams link.")]
        public async Task<List<LeerkrachtModel>> GetLeerkrachtenByVakAsync(
            [Description("The id of the subject")] int vakId)
        {
            try
            {
                var result = await HttpClient.GetFromJsonAsync<List<LeerkrachtModel>>($"leerkrachten?vakId={vakId}");
                return result ?? new List<LeerkrachtModel>();
            }
            catch (HttpRequestException)
            {
                return new List<LeerkrachtModel>();
            }
        }

        [Description("Gets one teacher by its id from the API.")]
        public async Task<LeerkrachtModel?> GetLeerkrachtByIdAsync(
            [Description("The id of the teacher")] int id)
        {
            var response = await HttpClient.GetAsync($"leerkrachten/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<LeerkrachtModel>();
        }

        [Description("Gets one teacher by e-mail address from the API. Use this when a teacher identifies themselves by e-mail.")]
        public async Task<LeerkrachtModel?> GetLeerkrachtByEmailAsync(
            [Description("The e-mail address of the teacher")] string email)
        {
            var response = await HttpClient.GetAsync($"leerkrachten/by-email?email={Uri.EscapeDataString(email)}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<LeerkrachtModel>();
        }

        [Description("Gets one teacher by exact full name from the API, for example Mevrouw Janssens. Use this when a teacher identifies themselves by name.")]
        public async Task<LeerkrachtModel?> GetLeerkrachtByNaamAsync(
            [Description("Exact full name of the teacher, for example Mevrouw Janssens")] string naam)
        {
            var response = await HttpClient.GetAsync($"leerkrachten/by-naam?naam={Uri.EscapeDataString(naam)}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<LeerkrachtModel>();
        }

        [Description("Gives an anonymous overview of all appointment slots for a teacher on a Belgian local date. The slots are 17:40-18:00, 18:00-18:20, 18:20-18:40, 18:40-19:00, 19:00-19:20, then the break 19:20-19:40, then 19:40-20:00, 20:00-20:20, 20:20-20:40, 20:40-21:00 and 21:00-21:20. Every slot has status Vrij, Bezet or Pauze; the break is included as Pauze and is never available. Occupied slots are Bezet and free slots are Vrij. No parent or child names are returned. The result contains an 'overzicht' field with the complete ready-to-show list. Always use this when a parent or teacher asks for free or occupied time slots or needs to choose a slot.")]
        public async Task<ToolResult<BeschikbareSlotsModel>> GetAvailableSlotsAsync(
            [Description("Name of the teacher, for example Mevrouw Janssens")] string leerkrachtNaam,
            [Description("Date in format dd/MM/yyyy, for example 09/03/2027")] string datum)
        {
            string[] datumFormats = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"];

            if (!DateOnly.TryParseExact(datum.Trim(), datumFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDatum))
            {
                return new ToolResult<BeschikbareSlotsModel>
                {
                    Success = false,
                    StatusCode = 400,
                    Error = "De datum moet in het formaat dd/MM/yyyy zijn, bijvoorbeeld 09/03/2027."
                };
            }

            var leerkracht = await GetLeerkrachtByNaamAsync(leerkrachtNaam.Trim());
            if (leerkracht == null)
            {
                return new ToolResult<BeschikbareSlotsModel>
                {
                    Success = false,
                    StatusCode = 404,
                    Error = $"Leerkracht '{leerkrachtNaam}' werd niet gevonden. Gebruik SearchLeerkrachtenAsync om de juiste naam te vinden."
                };
            }

            var apiDatum = parsedDatum.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var response = await HttpClient.GetAsync($"afspraken/leerkracht/{leerkracht.Id}/timeslots?datum={apiDatum}");
            if (!response.IsSuccessStatusCode)
            {
                return new ToolResult<BeschikbareSlotsModel>
                {
                    Success = false,
                    StatusCode = (int)response.StatusCode,
                    Error = await ReadErrorAsync(response)
                };
            }

            var overzicht = await response.Content.ReadFromJsonAsync<TimeslotOverzichtModel>();
            if (overzicht == null)
            {
                return new ToolResult<BeschikbareSlotsModel>
                {
                    Success = false,
                    StatusCode = 500,
                    Error = "Het tijdslotoverzicht kon niet worden gelezen."
                };
            }

            var datumWeergave = parsedDatum.ToString(BelgianTime.DisplayDateFormat, CultureInfo.InvariantCulture);

            return new ToolResult<BeschikbareSlotsModel>
            {
                Success = true,
                StatusCode = 200,
                Data = new BeschikbareSlotsModel
                {
                    LeerkrachtNaam = leerkracht.Naam,
                    Datum = datumWeergave,
                    PauzeStart = overzicht.PauzeStart,
                    PauzeEind = overzicht.PauzeEind,
                    PauzeTijd = $"{overzicht.PauzeStart}-{overzicht.PauzeEind}",
                    BeschikbareTijden = overzicht.Slots.Where(s => s.Beschikbaar).Select(s => s.Tijdslot).ToList(),
                    BezetteTijden = overzicht.Slots.Where(s => s.Bezet).Select(s => s.Tijdslot).ToList(),
                    Slots = overzicht.Slots,
                    Overzicht = BuildOverzicht(leerkracht.Naam, datumWeergave, overzicht.Slots)
                }
            };
        }

        private static string BuildOverzicht(string leerkrachtNaam, string datum, List<TimeslotModel> slots)
        {
            var regels = slots.Select(slot =>
            {
                var status = !string.IsNullOrWhiteSpace(slot.Status)
                    ? slot.Status
                    : slot.Pauze ? "Pauze" : slot.Bezet ? "Bezet" : "Vrij";

                return $"- {slot.Tijdslot}: {status}";
            });

            return $"Tijdsloten voor {leerkrachtNaam} op {datum}:{Environment.NewLine}{string.Join(Environment.NewLine, regels)}";
        }
    }
}
