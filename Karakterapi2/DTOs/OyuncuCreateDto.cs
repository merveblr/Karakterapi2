using System.ComponentModel.DataAnnotations;

namespace Karakterapi2.DTOs
{
    public class OyuncuCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Rol { get; set; }

        [MaxLength(150)]
        public string? Film { get; set; }
    }
}
