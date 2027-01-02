using CardsBot.Core.Models;
using System.ComponentModel;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class KindTool : OuderConnectToolBase
    {
        [Description("Gets all children from the API.")]
        public async Task<List<KindModel>> GetAllKindsAsync()
        {
            var result = await HttpClient.GetFromJsonAsync<List<KindModel>>("kinds");
            return result ?? new List<KindModel>();
        }

        [Description("Gets all children linked to one parent from the API.")]
        public async Task<List<KindModel>> GetKindsByOuderAsync(
            [Description("The id of the parent")] int ouderId)
        {
            var result = await HttpClient.GetFromJsonAsync<List<KindModel>>($"kinds/ouder/{ouderId}");
            return result ?? new List<KindModel>();
        }

        [Description("Gets one child by its id from the API.")]
        public async Task<KindModel?> GetKindByIdAsync(
            [Description("The id of the child")] int id)
        {
            var response = await HttpClient.GetAsync($"kinds/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<KindModel>();
        }

        [Description("Creates a child and links it to a parent via the API. Requires naam, klas and ouderId.")]
        public async Task<ToolResult<KindModel>> CreateKindAsync(
            [Description("Name of the child")] string naam,
            [Description("Class of the child, for example 3A")] string klas,
            [Description("The id of the parent profile the child belongs to")] int ouderId)
        {
            var response = await HttpClient.PostAsJsonAsync("kinds", new
            {
                naam = naam,
                klas = klas,
                ouderId = ouderId
            });

            return await ToResultAsync<KindModel>(response);
        }

        [Description("Updates an existing child via the API.")]
        public async Task<ToolResult<KindModel>> UpdateKindAsync(
            [Description("The id of the child")] int id,
            [Description("New name of the child")] string naam,
            [Description("New class of the child")] string klas,
            [Description("The id of the parent profile the child belongs to")] int ouderId)
        {
            var response = await HttpClient.PutAsJsonAsync($"kinds/{id}", new
            {
                naam = naam,
                klas = klas,
                ouderId = ouderId
            });

            return await ToResultAsync<KindModel>(response);
        }
    }
}
