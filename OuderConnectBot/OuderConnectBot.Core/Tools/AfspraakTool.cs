using CardsBot.Core.Models;
using System.ComponentModel;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class AfspraakTool : OuderConnectToolBase
    {
        [Description("Gets all parent-teacher appointments (oudercontact-afspraken) from the API.")]
        public async Task<List<AfspraakModel>> GetAllAppointmentsAsync()
        {
            var result = await HttpClient.GetFromJsonAsync<List<AfspraakModel>>("afspraken");
            return result ?? new List<AfspraakModel>();
        }

        [Description("Gets one appointment by its id from the API.")]
        public async Task<AfspraakModel?> GetAppointmentByIdAsync(
            [Description("The id of the appointment")] int id)
        {
            var response = await HttpClient.GetAsync($"afspraken/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AfspraakModel>();
        }

        [Description("Gets all appointments of one child from the API.")]
        public async Task<List<AfspraakModel>> GetAppointmentsByKindAsync(
            [Description("The id of the child")] int kindId)
        {
            var result = await HttpClient.GetFromJsonAsync<List<AfspraakModel>>($"afspraken/kind/{kindId}");
            return result ?? new List<AfspraakModel>();
        }

        [Description("Gets all appointments of all children of one parent from the API.")]
        public async Task<List<AfspraakModel>> GetAppointmentsByOuderAsync(
            [Description("The id of the parent")] int ouderId)
        {
            var result = await HttpClient.GetFromJsonAsync<List<AfspraakModel>>($"afspraken/ouder/{ouderId}");
            return result ?? new List<AfspraakModel>();
        }

        [Description("Gets all appointments of one teacher from the API. Use the teacher id from GetLeerkrachtByNaamAsync, GetLeerkrachtByEmailAsync or SearchLeerkrachtenAsync.")]
        public async Task<List<AfspraakModel>> GetAppointmentsByLeerkrachtAsync(
            [Description("The id of the teacher")] int leerkrachtId)
        {
            var response = await HttpClient.GetAsync($"afspraken/leerkracht/{leerkrachtId}");
            if (!response.IsSuccessStatusCode) return new List<AfspraakModel>();
            var result = await response.Content.ReadFromJsonAsync<List<AfspraakModel>>();
            return result ?? new List<AfspraakModel>();
        }

        [Description("Books a new parent-teacher appointment (oudercontact-afspraak) via the API. Requires leerkrachtNaam, onderwerp, datumTijd, modus, locatie and kindId. leerkrachtNaam must be the exact name of an existing teacher from SearchLeerkrachtenAsync. datumTijd must be in format yyyy-MM-ddTHH:mm. The API rejects double bookings for the same parent or the same teacher.")]
        public async Task<ToolResult<AfspraakModel>> CreateAppointmentAsync(
            [Description("Name of an existing teacher, for example Mevrouw Janssens")] string leerkrachtNaam,
            [Description("Subject or topic of the conversation")] string onderwerp,
            [Description("Date and time in format yyyy-MM-ddTHH:mm")] string datumTijd,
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
                    Error = "De datum/tijd moet in het formaat yyyy-MM-ddTHH:mm zijn, bijvoorbeeld 2026-06-12T18:00."
                };
            }

            var response = await HttpClient.PostAsJsonAsync("afspraken", new
            {
                leerkrachtNaam = leerkrachtNaam,
                onderwerp = onderwerp,
                datumTijd = parsedDatumTijd,
                modus = modus,
                locatie = locatie,
                kindId = kindId
            });

            return await ToResultAsync<AfspraakModel>(response);
        }

        [Description("Updates an existing appointment via the API. Leave a field empty (or kindId 0) to keep the current value. datumTijd must be in format yyyy-MM-ddTHH:mm.")]
        public async Task<ToolResult<AfspraakModel>> UpdateAppointmentAsync(
            [Description("The id of the appointment")] int id,
            [Description("New teacher name, or empty string to keep current")] string leerkrachtNaam = "",
            [Description("New subject, or empty string to keep current")] string onderwerp = "",
            [Description("New date and time in format yyyy-MM-ddTHH:mm, or empty string to keep current")] string datumTijd = "",
            [Description("New type: Fysiek or Online, or empty string to keep current")] string modus = "",
            [Description("New classroom or Teams link, or empty string to keep current")] string locatie = "",
            [Description("New child id, or 0 to keep current")] int kindId = 0)
        {
            var payload = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(leerkrachtNaam)) payload["leerkrachtNaam"] = leerkrachtNaam;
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
                        Error = "De datum/tijd moet in het formaat yyyy-MM-ddTHH:mm zijn."
                    };
                }

                payload["datumTijd"] = parsedDatumTijd;
            }

            var response = await HttpClient.PutAsJsonAsync($"afspraken/{id}", payload);
            return await ToResultAsync<AfspraakModel>(response);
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
    }
}
