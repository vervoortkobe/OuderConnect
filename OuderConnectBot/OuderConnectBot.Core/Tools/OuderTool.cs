using CardsBot.Core.Models;
using System.ComponentModel;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class OuderTool : OuderConnectToolBase
    {
        [Description("Gets all parent profiles from the API.")]
        public async Task<List<OuderModel>> GetAllOudersAsync()
        {
            var result = await HttpClient.GetFromJsonAsync<List<OuderModel>>("ouders");
            return result ?? new List<OuderModel>();
        }

        [Description("Gets one parent profile by its id from the API.")]
        public async Task<OuderModel?> GetOuderByIdAsync(
            [Description("The id of the parent")] int id)
        {
            var response = await HttpClient.GetAsync($"ouders/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<OuderModel>();
        }

        [Description("Gets one parent profile by e-mail address from the API. Use this to find an existing parent profile.")]
        public async Task<OuderModel?> GetOuderByEmailAsync(
            [Description("The e-mail address of the parent")] string email)
        {
            var response = await HttpClient.GetAsync($"ouders/by-email?email={Uri.EscapeDataString(email)}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<OuderModel>();
        }

        [Description("Creates a new parent profile via the API. Requires naam, email, telefoonNummer and voorkeur (Fysiek or Online).")]
        public async Task<ToolResult<OuderModel>> CreateOuderAsync(
            [Description("Full name of the parent")] string naam,
            [Description("E-mail address of the parent")] string email,
            [Description("Phone number of the parent")] string telefoonNummer,
            [Description("Preferred appointment type: Fysiek or Online")] string voorkeur)
        {
            var response = await HttpClient.PostAsJsonAsync("ouders", new
            {
                naam = naam,
                email = email,
                telefoonNummer = telefoonNummer,
                voorkeur = voorkeur
            });

            return await ToResultAsync<OuderModel>(response);
        }

        [Description("Updates an existing parent profile via the API.")]
        public async Task<ToolResult<OuderModel>> UpdateOuderAsync(
            [Description("The id of the parent")] int id,
            [Description("Full name of the parent")] string naam,
            [Description("E-mail address of the parent")] string email,
            [Description("Phone number of the parent")] string telefoonNummer,
            [Description("Preferred appointment type: Fysiek or Online")] string voorkeur)
        {
            var response = await HttpClient.PutAsJsonAsync($"ouders/{id}", new
            {
                naam = naam,
                email = email,
                telefoonNummer = telefoonNummer,
                voorkeur = voorkeur
            });

            return await ToResultAsync<OuderModel>(response);
        }

        [Description("Deletes a parent profile via the API. This also deletes all of the parent's children and their appointments. Only use after explicit confirmation from the user.")]
        public async Task<ToolResult<OuderModel>> DeleteOuderAsync(
            [Description("The id of the parent to delete")] int id)
        {
            var existing = await GetOuderByIdAsync(id);
            var response = await HttpClient.DeleteAsync($"ouders/{id}");

            if (response.IsSuccessStatusCode)
            {
                return new ToolResult<OuderModel>
                {
                    Success = true,
                    StatusCode = (int)response.StatusCode,
                    Data = existing
                };
            }

            return new ToolResult<OuderModel>
            {
                Success = false,
                StatusCode = (int)response.StatusCode,
                Error = await ReadErrorAsync(response)
            };
        }
    }
}
