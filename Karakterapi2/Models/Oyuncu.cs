namespace Karakterapi2.Models
{
    public class Oyuncu
    {
        public int Id { get; set; }

        public string Ad { get; set; } = string.Empty;

        public string? Rol { get; set; }

        public string? Film { get; set; }

        public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;
    }
}


