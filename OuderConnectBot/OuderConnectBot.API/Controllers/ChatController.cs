using CardsBot.API.AdaptiveCardBuilders;
using CardsBot.API.CoreResponses;
using CardsBot.API.Models;
using CardsBot.Core;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CardsBot.API.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly AgentChatService _agentChatService;

        public ChatController(AgentChatService agentChatService)
        {
            _agentChatService = agentChatService;
        }

        [HttpPost]
        public async Task<IActionResult> Post(ChatRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string botReply = await _agentChatService.GetChatResponseAsync(request.SessionId, request.Message);
            string reply;

            if (HasKey(botReply, "dishes"))
            {
                var dishesResponse = JsonSerializer.Deserialize<DishesResponse>(botReply) ?? new DishesResponse();
                reply = DishesCardBuilder.Build(dishesResponse);
            }
            else if (HasKey(botReply, "reservation"))
            {
                var reservationResponse = JsonSerializer.Deserialize<ReservationResponse>(botReply) ?? new ReservationResponse();
                reply = ReservationCardBuilder.Build(reservationResponse);
            }
            else if (HasKey(botReply, "parentCreated"))
            {
                reply = ParentCreatedCardBuilder.Build(botReply);
            }
            else if (HasKey(botReply, "kindCreated"))
            {
                reply = KindCreatedCardBuilder.Build(botReply);
            }
            else if (HasKey(botReply, "appointmentBooked"))
            {
                reply = AppointmentBookedCardBuilder.Build(botReply);
            }
            else if (HasKey(botReply, "appointmentCancelled"))
            {
                reply = AppointmentCancelledCardBuilder.Build(botReply);
            }
            else if (HasKey(botReply, "doubleBooking"))
            {
                reply = DoubleBookingCardBuilder.Build(botReply);
            }
            else
            {
                reply = botReply;
            }

            var response = new ChatResponseDto
            {
                Reply = reply
            };

            await Task.Delay(500);
            return Ok(response);
        }

        private bool HasKey(string result, string key)
        {
            try
            {
                using var doc = JsonDocument.Parse(result);
                return doc.RootElement.TryGetProperty(key, out _);
            }
            catch
            {
                return false;
            }
        }
    }
}