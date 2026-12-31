using System.ComponentModel.DataAnnotations;

namespace CardsBot.API.Models
{
    public class ChatRequestDto
    {
        [Required(ErrorMessage = "SessionId is required")]
        public string SessionId { get; set; } = string.Empty;
        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; } = string.Empty;
    }
}
