namespace KarakterApi.Models
{
    public class Oyuncu
    {
        public int Id { get; set; }          // PK
        public string Ad { get; set; }       // Oyuncu adı
        public string Rol { get; set; }      // Filmdeki rolü (Hero, Villain, Yan Karakter vb.)
        public int Yas { get; set; }         // Yaş
        public string Film { get; set; }     // Oynadığı film
    }
}
