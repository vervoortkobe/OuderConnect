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

            if (HasKey(botReply, "parent"))
            {
                var response = JsonSerializer.Deserialize<ParentCreatedResponse>(botReply) ?? new ParentCreatedResponse();
                reply = ParentCreatedCardBuilder.Build(response);
            }
            else if (HasKey(botReply, "kind"))
            {
                var response = JsonSerializer.Deserialize<KindCreatedResponse>(botReply) ?? new KindCreatedResponse();
                reply = KindCreatedCardBuilder.Build(response);
            }
            else if (HasKey(botReply, "cancelled"))
            {
                var response = JsonSerializer.Deserialize<AppointmentCancelledResponse>(botReply) ?? new AppointmentCancelledResponse();
                reply = AppointmentCancelledCardBuilder.Build(response);
            }
            else if (HasKey(botReply, "conflict"))
            {
                var response = JsonSerializer.Deserialize<DoubleBookingResponse>(botReply) ?? new DoubleBookingResponse();
                reply = DoubleBookingCardBuilder.Build(response);
            }
            else if (HasKey(botReply, "appointment"))
            {
                var response = JsonSerializer.Deserialize<AppointmentBookedResponse>(botReply) ?? new AppointmentBookedResponse();
                reply = AppointmentBookedCardBuilder.Build(response);
            }
            else
            {
                reply = botReply;
            }

            var responseDto = new ChatResponseDto
            {
                Reply = reply
            };

            return Ok(responseDto);
        }

        private bool HasKey(string result, string key)
        {
            try
            {
                using var doc = JsonDocument.Parse(result);
                return doc.RootElement.ValueKind == JsonValueKind.Object &&
                       doc.RootElement.TryGetProperty(key, out _);
            }
            catch
            {
                return false;
            }
        }
    }
}
