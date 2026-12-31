using System.ComponentModel.DataAnnotations;

namespace OuderConnect.BLL.DTO
{
    public sealed class CreateKindRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Naam { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 1)]
        public string Klas { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string OuderNaam { get; set; } = string.Empty; // For simplicity, we use name
    }
}