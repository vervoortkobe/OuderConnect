using System.ComponentModel.DataAnnotations;

namespace OuderConnect.BLL.DTO
{
    public sealed class CreateOuderRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Naam { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string TelefoonNummer { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Voorkeur { get; set; } = string.Empty; // "Fysiek" or "Online"
    }
}