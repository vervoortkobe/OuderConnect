using CardsBot.Core.Data;
using CardsBot.Core.Models;
using System.ComponentModel;
using System.Globalization;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class LeerkrachtTool : OuderConnectToolBase
    {
        [Description("Gives the available and taken time slots (16:00-20:00) for a teacher on a given date. Always use this when the parent asks for free time slots.")]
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

            var afspraken = await GetAppointmentsAsync();
            var dayStart = date.ToDateTime(TimeOnly.MinValue);

            var takenForTeacher = afspraken
                .Where(a => a.DatumTijd.Date == dayStart.Date &&
                            string.Equals(a.LeerkrachtNaam, leerkrachtNaam.Trim(), StringComparison.OrdinalIgnoreCase))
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
                    LeerkrachtNaam = leerkrachtNaam,
                    Datum = datum,
                    BeschikbareTijden = free,
                    BezetteTijden = taken
                }
            };
        }

        [Description("Searches teachers by name, subject and/or class. Returns teacher name, subject, class, whether they are the homeroom teacher (klastitularis), classroom, photo URL and Teams link. Leave a parameter empty to ignore it.")]
        public async Task<List<LeerkrachtModel>> SearchLeerkrachtenAsync(
            [Description("(Part of) the teacher name, or empty string")] string naam,
            [Description("(Part of) the subject, or empty string")] string vak,
            [Description("Class, for example 3A, or empty string")] string klas)
        {
            await Task.CompletedTask;

            return LeerkrachtCatalog.Leerkrachten
                .Where(l =>
                    (string.IsNullOrWhiteSpace(naam) || l.Naam.Contains(naam, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(vak) || l.Vak.Contains(vak, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(klas) || l.Klas.Contains(klas, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        // Private helper: niet publiek, dus wordt niet als tool geregistreerd door ToolExtensions.
        private async Task<List<AfspraakModel>> GetAppointmentsAsync()
        {
            var result = await HttpClient.GetFromJsonAsync<List<AfspraakModel>>("afspraken");
            return result ?? new List<AfspraakModel>();
        }
    }
}
