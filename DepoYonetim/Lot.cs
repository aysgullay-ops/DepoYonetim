using System;

namespace DepoYonetim
{
    
    public class Lot
    {
        public Urun Urun { get; set; }
        public string Tedarikci { get; set; }
        public string LotNo { get; set; }
        public int Adet { get; set; }
        public DateTime? Skt { get; set; }

        
        public void Kontrol()
        {
            if (Urun == null)
                throw new DepoException("Ürün seçin.");
            if (string.IsNullOrWhiteSpace(Tedarikci) || string.IsNullOrWhiteSpace(LotNo))
                throw new DepoException("Tedarikçi ve lot no boş olamaz.");
            if (Urun.SktZorunlu && Skt == null)
                throw new DepoException("Soğuk ürünlerde son kullanma tarihi zorunlu.");
            if (Skt != null && Skt.Value < DateTime.Today)
                throw new DepoException("Son kullanma tarihi geçmiş ürün kabul edilemez.");
        }
    }
}
