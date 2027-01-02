using CardsBot.Core.Models;
using System.ComponentModel;
using System.Net.Http.Json;

namespace CardsBot.Core.Tools
{
    public class VakTool : OuderConnectToolBase
    {
        [Description("Gets all subjects (vakken) from the API, for example Wiskunde, Frans, Biologie. Use this when someone wants to see all subjects or wants to find the subject id.")]
        public async Task<List<VakModel>> GetAllVakkenAsync()
        {
            try
            {
                var result = await HttpClient.GetFromJsonAsync<List<VakModel>>("vakken");
                return result ?? new List<VakModel>();
            }
            catch (HttpRequestException)
            {
                return new List<VakModel>();
            }
        }

        [Description("Gets one subject by its id from the API.")]
        public async Task<VakModel?> GetVakByIdAsync(
            [Description("The id of the subject")] int id)
        {
            var response = await HttpClient.GetAsync($"vakken/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<VakModel>();
        }

        [Description("Gets one subject by exact name from the API, for example Wiskunde.")]
        public async Task<VakModel?> GetVakByNaamAsync(
            [Description("Exact name of the subject, for example Wiskunde")] string naam)
        {
            var response = await HttpClient.GetAsync($"vakken/by-naam?naam={Uri.EscapeDataString(naam)}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<VakModel>();
        }
    }
}
