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
        [Range(1, int.MaxValue, ErrorMessage = "OuderId moet een geldige ouder-id zijn.")]
        public int OuderId { get; set; }
    }
}
