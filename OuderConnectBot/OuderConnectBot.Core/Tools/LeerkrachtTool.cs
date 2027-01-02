using CardsBot.Core.Models;
using System.ComponentModel;
using System.Globalization;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class LeerkrachtTool : OuderConnectToolBase
    {
        [Description("Searches teachers by name, subject and/or class via the API. Returns teacher id, name, e-mail, subject, class, whether they are the homeroom teacher (klastitularis), classroom, photo URL and Teams link. Leave a parameter empty to ignore it.")]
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

        [Description("Gets all teachers who teach a subject by subject id from the API. Use GetAllVakkenAsync first to find the subject id. Returns teacher id, name, e-mail, subject, class, homeroom teacher flag, classroom, photo URL and Teams link.")]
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

        [Description("Gives the available and taken time slots (16:00-20:00 in blocks of 20 minutes) for a teacher on a given date. Always use this when a parent or teacher asks for free time slots.")]
        public async Task<ToolResult<BeschikbareSlotsModel>> GetAvailableSlotsAsync(
            [Description("Name of the teacher, for example Mevrouw Janssens")] string leerkrachtNaam,
            [Description("Date in format yyyy-MM-dd")] string datum)
        {
            if (!DateOnly.TryParseExact(datum, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return new ToolResult<BeschikbareSlotsModel>
                {
                    Success = false,
                    StatusCode = 400,
                    Error = "De datum moet in het formaat yyyy-MM-dd zijn."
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

            var afspraken = await GetAppointmentsAsync(leerkracht.Id);
            var dayStart = date.ToDateTime(TimeOnly.MinValue);

            var takenForTeacher = afspraken
                .Where(a => a.DatumTijd.Date == dayStart.Date)
                .Select(a => a.DatumTijd)
                .ToList();

            var free = new List<string>();
            var taken = new List<string>();

            for (var slot = dayStart.AddHours(16); slot < dayStart.AddHours(20); slot = slot.AddMinutes(20))
            {
                var label = slot.ToString("HH:mm");
                var isTaken = takenForTeacher.Any(t => t >= slot && t < slot.AddMinutes(20));

                if (isTaken)
                {
                    taken.Add(label);
                }
                else
                {
                    free.Add(label);
                }
            }

            return new ToolResult<BeschikbareSlotsModel>
            {
                Success = true,
                StatusCode = 200,
                Data = new BeschikbareSlotsModel
                {
                    LeerkrachtNaam = leerkracht.Naam,
                    Datum = datum,
                    BeschikbareTijden = free,
                    BezetteTijden = taken
                }
            };
        }

        private async Task<List<AfspraakModel>> GetAppointmentsAsync(int leerkrachtId)
        {
            var response = await HttpClient.GetAsync($"afspraken/leerkracht/{leerkrachtId}");
            if (!response.IsSuccessStatusCode) return new List<AfspraakModel>();
            var result = await response.Content.ReadFromJsonAsync<List<AfspraakModel>>();
            return result ?? new List<AfspraakModel>();
        }
    }
}
