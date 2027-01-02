using CardsBot.Core.Models;
using System.ComponentModel;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class KindTool : OuderConnectToolBase
    {
        [Description("Gets all children from the API.")]
        public async Task<List<KindModel>> GetAllKinderenAsync()
        {
            var result = await HttpClient.GetFromJsonAsync<List<KindModel>>("kinderen");
            return result ?? new List<KindModel>();
        }

        [Description("Gets all children linked to one parent from the API.")]
        public async Task<List<KindModel>> GetKinderenByOuderAsync(
            [Description("The id of the parent")] int ouderId)
        {
            var result = await HttpClient.GetFromJsonAsync<List<KindModel>>($"kinderen/ouder/{ouderId}");
            return result ?? new List<KindModel>();
        }

        [Description("Gets one child by its id from the API, including the results (points per subject) of the child.")]
        public async Task<KindModel?> GetKindByIdAsync(
            [Description("The id of the child")] int id)
        {
            var response = await HttpClient.GetAsync($"kinderen/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<KindModel>();
        }

        [Description("Gets all results (points per subject) of one child from the API. Each child has a result for every subject.")]
        public async Task<List<ResultaatModel>> GetKindResultsAsync(
            [Description("The id of the child")] int kindId)
        {
            try
            {
                var result = await HttpClient.GetFromJsonAsync<List<ResultaatModel>>($"resultaten/kind/{kindId}");
                return result ?? new List<ResultaatModel>();
            }
            catch (HttpRequestException)
            {
                return new List<ResultaatModel>();
            }
        }

        [Description("Creates a child and links it to a parent via the API. Requires naam, klas and ouderId.")]
        public async Task<ToolResult<KindModel>> CreateKindAsync(
            [Description("Name of the child")] string naam,
            [Description("Class of the child, for example 3A")] string klas,
            [Description("The id of the parent profile the child belongs to")] int ouderId)
        {
            var response = await HttpClient.PostAsJsonAsync("kinderen", new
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
            var response = await HttpClient.PutAsJsonAsync($"kinderen/{id}", new
            {
                naam = naam,
                klas = klas,
                ouderId = ouderId
            });

            return await ToResultAsync<KindModel>(response);
        }

        [Description("Deletes a child (and all of the child's appointments) via the API. Only use after explicit confirmation from the user.")]
        public async Task<ToolResult<KindModel>> DeleteKindAsync(
            [Description("The id of the child to delete")] int id)
        {
            var existing = await GetKindByIdAsync(id);
            var response = await HttpClient.DeleteAsync($"kinderen/{id}");

            if (response.IsSuccessStatusCode)
            {
                return new ToolResult<KindModel>
                {
                    Success = true,
                    StatusCode = (int)response.StatusCode,
                    Data = existing
                };
            }

            return new ToolResult<KindModel>
            {
                Success = false,
                StatusCode = (int)response.StatusCode,
                Error = await ReadErrorAsync(response)
            };
        }
    }
}
