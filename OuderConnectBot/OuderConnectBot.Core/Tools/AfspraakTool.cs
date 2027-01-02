using CardsBot.Core.Models;
using System.ComponentModel;
using System.Globalization;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class AfspraakTool : OuderConnectToolBase
    {
        [Description("Gets all appointments from the API.")]
        public async Task<List<AfspraakModel>> GetAllAppointmentsAsync()
        {
            var result = await HttpClient.GetFromJsonAsync<List<AfspraakModel>>("afspraken");
            return AddReminders(result ?? new List<AfspraakModel>());
        }

        [Description("Gets one appointment by its id from the API.")]
        public async Task<AfspraakModel?> GetAppointmentByIdAsync(
            [Description("The id of the appointment")] int id)
        {
            var response = await HttpClient.GetAsync($"afspraken/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return AddReminder(await response.Content.ReadFromJsonAsync<AfspraakModel>());
        }

        [Description("Gets all appointments of one child from the API.")]
        public async Task<List<AfspraakModel>> GetAppointmentsByKindAsync(
            [Description("The id of the child")] int kindId)
        {
            var result = await HttpClient.GetFromJsonAsync<List<AfspraakModel>>($"afspraken/kind/{kindId}");
            return AddReminders(result ?? new List<AfspraakModel>());
        }

        [Description("Gets all appointments of all children of one parent from the API.")]
        public async Task<List<AfspraakModel>> GetAppointmentsByOuderAsync(
            [Description("The id of the parent")] int ouderId)
        {
            var result = await HttpClient.GetFromJsonAsync<List<AfspraakModel>>($"afspraken/ouder/{ouderId}");
            return AddReminders(result ?? new List<AfspraakModel>());
        }

        [Description("Gets all appointments of one teacher from the API. Use the teacher id from GetLeerkrachtByNaamAsync, GetLeerkrachtByEmailAsync or SearchLeerkrachtenAsync.")]
        public async Task<List<AfspraakModel>> GetAppointmentsByLeerkrachtAsync(
            [Description("The id of the teacher")] int leerkrachtId)
        {
            var response = await HttpClient.GetAsync($"afspraken/leerkracht/{leerkrachtId}");
            if (!response.IsSuccessStatusCode) return new List<AfspraakModel>();
            var result = await response.Content.ReadFromJsonAsync<List<AfspraakModel>>();
            return AddReminders(result ?? new List<AfspraakModel>());
        }

        [Description("Books a new appointment via the API. Requires leerkrachtNaam, vakNaam, onderwerp, datumTijd, modus, locatie and kindId. leerkrachtNaam must be the exact name of an existing teacher from SearchLeerkrachtenAsync or GetLeerkrachtenByVakAsync, and that teacher must teach vakNaam. The parent must explicitly choose the teacher for the subject. datumTijd must be in Belgian local 24-hour format dd/MM/yyyy HH:mm (for example 09/03/2027 19:40) and must be a valid slot start: 17:40, 18:00, 18:20, 18:40, 19:00, 19:40, 20:00, 20:20, 20:40 or 21:00 (break 19:20-19:40). The API rejects double bookings for the same parent or the same teacher.")]
        public async Task<ToolResult<AfspraakModel>> CreateAppointmentAsync(
            [Description("Exact name of an existing teacher who teaches the subject, for example Mevrouw Janssens")] string leerkrachtNaam,
            [Description("Exact name of the subject, for example Wiskunde")] string vakNaam,
            [Description("Subject or topic of the conversation")] string onderwerp,
            [Description("Date and time in Belgian local 24-hour format dd/MM/yyyy HH:mm, for example 09/03/2027 19:40, using a valid slot start")] string datumTijd,
            [Description("Appointment type: Fysiek or Online")] string modus,
            [Description("Classroom (for Fysiek) or Teams link (for Online)")] string locatie,
            [Description("The id of the child the appointment is for")] int kindId)
        {
            if (!TryParseDatumTijd(datumTijd, out var parsedDatumTijd))
            {
                return new ToolResult<AfspraakModel>
                {
                    Success = false,
                    StatusCode = 400,
                    Error = "De datum/tijd moet in het formaat dd/MM/yyyy HH:mm zijn (24-uursnotatie), bijvoorbeeld 12/06/2026 18:00."
                };
            }

            var response = await HttpClient.PostAsJsonAsync("afspraken", new
            {
                leerkrachtNaam = leerkrachtNaam,
                vakNaam = vakNaam,
                onderwerp = onderwerp,
                datumTijd = parsedDatumTijd,
                modus = modus,
                locatie = locatie,
                kindId = kindId
            });

            var result = await ToResultAsync<AfspraakModel>(response);
            if (result.Success && result.Data != null)
            {
                result.Data.Herinnering = BuildReminder(result.Data);
            }
            return result;
        }

        [Description("Updates an existing appointment via the API. Leave a field empty (or kindId 0) to keep the current value. The teacher must teach the subject after the update. datumTijd must be in Belgian local 24-hour format dd/MM/yyyy HH:mm and must be a valid slot start.")]
        public async Task<ToolResult<AfspraakModel>> UpdateAppointmentAsync(
            [Description("The id of the appointment")] int id,
            [Description("New teacher name, or empty string to keep current")] string leerkrachtNaam = "",
            [Description("New exact subject name, or empty string to keep current")] string vakNaam = "",
            [Description("New subject or topic of the conversation, or empty string to keep current")] string onderwerp = "",
            [Description("New date and time in Belgian local 24-hour format dd/MM/yyyy HH:mm, or empty string to keep current")] string datumTijd = "",
            [Description("New type: Fysiek or Online, or empty string to keep current")] string modus = "",
            [Description("New classroom or Teams link, or empty string to keep current")] string locatie = "",
            [Description("New child id, or 0 to keep current")] int kindId = 0)
        {
            var payload = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(leerkrachtNaam)) payload["leerkrachtNaam"] = leerkrachtNaam;
            if (!string.IsNullOrWhiteSpace(vakNaam)) payload["vakNaam"] = vakNaam;
            if (!string.IsNullOrWhiteSpace(onderwerp)) payload["onderwerp"] = onderwerp;
            if (!string.IsNullOrWhiteSpace(modus)) payload["modus"] = modus;
            if (!string.IsNullOrWhiteSpace(locatie)) payload["locatie"] = locatie;
            if (kindId > 0) payload["kindId"] = kindId;

            if (!string.IsNullOrWhiteSpace(datumTijd))
            {
                if (!TryParseDatumTijd(datumTijd, out var parsedDatumTijd))
                {
                    return new ToolResult<AfspraakModel>
                    {
                        Success = false,
                        StatusCode = 400,
                        Error = "De datum/tijd moet in het formaat dd/MM/yyyy HH:mm zijn (24-uursnotatie)."
                    };
                }

                payload["datumTijd"] = parsedDatumTijd;
            }

            var response = await HttpClient.PutAsJsonAsync($"afspraken/{id}", payload);
            var result = await ToResultAsync<AfspraakModel>(response);
            if (result.Success && result.Data != null)
            {
                result.Data.Herinnering = BuildReminder(result.Data);
            }
            return result;
        }

        [Description("Cancels (deletes) an appointment via the API. Returns the cancelled appointment's details (including id) on success. The time slot becomes free again.")]
        public async Task<ToolResult<AfspraakModel>> CancelAppointmentAsync(
            [Description("The id of the appointment to cancel")] int id)
        {
            // Bewaar de gegevens van de afspraak zodat we ze kunnen teruggeven na het verwijderen.
            var existing = await GetAppointmentByIdAsync(id);
            var response = await HttpClient.DeleteAsync($"afspraken/{id}");

            if (response.IsSuccessStatusCode)
            {
                return new ToolResult<AfspraakModel> { Success = true, StatusCode = (int)response.StatusCode, Data = existing };
            }

            return new ToolResult<AfspraakModel>
            {
                Success = false,
                StatusCode = (int)response.StatusCode,
                Error = await ReadErrorAsync(response)
            };
        }

        private static List<AfspraakModel> AddReminders(List<AfspraakModel> afspraken)
        {
            foreach (var afspraak in afspraken)
            {
                afspraak.Herinnering = BuildReminder(afspraak);
            }
            return afspraken;
        }

        private static AfspraakModel? AddReminder(AfspraakModel? afspraak)
        {
            if (afspraak != null)
            {
                afspraak.Herinnering = BuildReminder(afspraak);
            }
            return afspraak;
        }

        private static string? BuildReminder(AfspraakModel afspraak)
        {
            var now = BelgianTime.Now;
            if (afspraak.DatumTijd <= now)
            {
                return null;
            }

            var remaining = afspraak.DatumTijd - now;
            var tijdTotAfspraak = FormatTimeUntil(remaining);
            var datum = afspraak.DatumTijd.ToString(BelgianTime.DisplayDateTimeFormat, CultureInfo.InvariantCulture);
            var vak = string.IsNullOrWhiteSpace(afspraak.VakNaam) ? string.Empty : $" ({afspraak.VakNaam})";
            var locatie = string.IsNullOrWhiteSpace(afspraak.Locatie) ? "locatie onbekend" : $"locatie: {afspraak.Locatie}";

            return $"Herinnering: nog {tijdTotAfspraak} tot de afspraak op {datum} bij {afspraak.LeerkrachtNaam}{vak}, {locatie}.";
        }

        private static string FormatTimeUntil(TimeSpan remaining)
        {
            if (remaining.TotalDays >= 1)
            {
                var days = (int)remaining.TotalDays;
                var hours = remaining.Hours;
                var dayText = days == 1 ? "1 dag" : $"{days} dagen";
                return hours > 0 ? $"{dayText} en {hours} uur" : dayText;
            }

            if (remaining.TotalHours >= 1)
            {
                var hours = (int)remaining.TotalHours;
                var minutes = remaining.Minutes;
                var hourText = hours == 1 ? "1 uur" : $"{hours} uur";
                return minutes > 0 ? $"{hourText} en {minutes} minuten" : hourText;
            }

            var totalMinutes = Math.Max(1, (int)Math.Ceiling(remaining.TotalMinutes));
            return totalMinutes == 1 ? "1 minuut" : $"{totalMinutes} minuten";
        }
    }
}
