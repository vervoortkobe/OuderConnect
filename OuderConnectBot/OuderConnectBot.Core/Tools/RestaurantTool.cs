using CardsBot.Core.Models;
using System;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace CardsBot.Core.Tools
{
    public class RestaurantTool
    {
        private readonly HttpClient _httpClient;

        public RestaurantTool()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5000")
            };
        }

        [Description("Gets a list of all categories of dishes on the menu from the API. Give the re")]
        public async Task<List<CategoryModel>> GetCategoriesAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<CategoryModel>>("categories");
            return result ?? new List<CategoryModel>();
        }

        [Description("Given a categoryId, gets a list of all dishes on the menu of that category from the API. Give the response in JSON format.")]
        public async Task<List<DishModel>> GetDishesAsync(
            [Description("CategoryId of the category to be searched")] int categoryId)
        {
            var result = await _httpClient.GetFromJsonAsync<List<DishModel>>($"categories/{categoryId}/dishes");
            return result ?? new List<DishModel>();
        }

        [Description("Make a restaurantreservation for a customer via the API. Give the response in JSON format.")]
        public async Task<ReservationModel?> MakeReservation(
            [Description("Name of the customer")] string name,
            [Description("Number of people")] string count,
            [Description("Date of the reservation")] string date)
        {
            var response = await _httpClient.PostAsJsonAsync("reservations", new ReservationModel { Name = name, Count = count, Date = date });
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<ReservationModel>();
        }

    }
}