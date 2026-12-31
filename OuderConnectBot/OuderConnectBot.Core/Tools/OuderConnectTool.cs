using CardsBot.Core.Models;
using System.ComponentModel;
using System.Net.Http; using System.Net.Http.Json; using Microsoft.Extensions.AI;

namespace CardsBot.Core.Tools
{
    public class OuderConnectTool
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseAddress;

        public OuderConnectTool()
        {
            _baseAddress = "http://localhost:5000";
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseAddress)
            };
        }

        [Description("Gets all parents from the API.")]
        public async Task<List<OuderModel>> GetAllOudersAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<OuderModel>>("api/ouders");
            return result ?? new List<OuderModel>();
        }

        [Description("Gets a parent by ID from the API.")]
        public async Task<OuderModel?> GetOuderByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<OuderModel>($"api/ouders/{id}");
        }

        [Description("Creates a new parent via the API. Covers 5 fields: Naam, Email, TelefoonNummer, Voorkeur.")]
        public async Task<OuderModel?> CreateOuderAsync(
            [Description("Name of the parent")] string naam,
            [Description("Email address")] string email,
            [Description("Phone number")] string telefoonNummer,
            [Description("Preference: Fysiek or Online")] string voorkeur)
        {
            var response = await _httpClient.PostAsJsonAsync("api/ouders", new
            {
                Naam = naam,
                Email = email,
                TelefoonNummer = telefoonNummer,
                Voorkeur = voorkeur
            });

            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<OuderModel>();
        }

        [Description("Gets all children from the API.")]
        public async Task<List<KindModel>> GetAllKindsAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<KindModel>>("api/kinds");
            return result ?? new List<KindModel>();
        }

        [Description("Gets a child by ID from the API.")]
        public async Task<KindModel?> GetKindByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<KindModel>($"api/kinds/{id}");
        }

        [Description("Creates a new child via the API.")]
        public async Task<KindModel?> CreateKindAsync(
            [Description("Name of the child")] string naam,
            [Description("Class")] string klas,
            [Description("Parent name")] string ouderNaam)
        {
            var response = await _httpClient.PostAsJsonAsync("api/kinds", new
            {
                Naam = naam,
                Klas = klas,
                OuderNaam = ouderNaam
            });

            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<KindModel>();
        }

        [Description("Gets all appointments from the API.")]
        public async Task<List<AfspraakModel>> GetAllAppointmentsAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<AfspraakModel>>("api/afspraken");
            return result ?? new List<AfspraakModel>();
        }

        [Description("Gets an appointment by ID from the API.")]
        public async Task<AfspraakModel?> GetAppointmentByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<AfspraakModel>($"api/afspraken/{id}");
        }

        [Description("Creates a new appointment via the API. Covers 5 fields: LeerkrachtNaam, Onderwerp, DatumTijd, Modus, Locatie.")]
        public async Task<AfspraakModel?> CreateAppointmentAsync(
            [Description("Teacher name")] string leerkrachtNaam,
            [Description("Subject")] string onderwerp,
            [Description("Date and time")] DateTime datumTijd,
            [Description("Mode: Fysiek or Online")] string modus,
            [Description("Location: classroom or Teams URL")] string locatie)
        {
            var response = await _httpClient.PostAsJsonAsync("api/afspraken", new
            {
                LeerkrachtNaam = leerkrachtNaam,
                Onderwerp = onderwerp,
                DatumTijd = datumTijd,
                Modus = modus,
                Locatie = locatie
            });

            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<AfspraakModel>();
        }

        [Description("Updates an appointment via the API. Changes data.")]
        public async Task<AfspraakModel?> UpdateAppointmentAsync(
            [Description("Appointment ID")] int id,
            [Description("New teacher name (optional)")] string? leerkrachtNaam,
            [Description("New subject (optional)")] string? onderwerp,
            [Description("New mode: Fysiek or Online (optional)")] string? modus,
            [Description("New location (optional)")] string? locatie)
        {
            var existing = await _httpClient.GetFromJsonAsync<AfspraakModel>($"api/afspraken/{id}");
            if (existing == null) return null;

            existing.LeerkrachtNaam = leerkrachtNaam ?? existing.LeerkrachtNaam;
            existing.Onderwerp = onderwerp ?? existing.Onderwerp;
            existing.Modus = modus ?? existing.Modus;
            existing.Locatie = locatie ?? existing.Locatie;

            var response = await _httpClient.PutAsJsonAsync($"api/afspraken/{id}", existing);
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<AfspraakModel>();
        }
    }
}
