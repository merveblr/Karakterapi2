namespace Karakterapi2.DTOs
{
    public class OyuncuDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Rol { get; set; }
        public string? Film { get; set; }
        public DateTime OlusturulmaTarihi { get; set; }
    }
}