using System.Linq;

namespace DepoYonetim
{
   
    public abstract class Urun
    {
        private string ad;
        private string barkod;
        private double birimHacim;

        public int Id { get; set; }

        public string Ad
        {
            get { return ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DepoException("Ürün adı boş olamaz.");
                ad = value.Trim();
            }
        }

        public string Barkod
        {
            get { return barkod; }
            set
            {
                if (value == null || value.Length != 13 || !value.All(char.IsDigit))
                    throw new DepoException("Barkod 13 haneli rakamlardan oluşmalı.");
                barkod = value;
            }
        }

        public double BirimHacim
        {
            get { return birimHacim; }
            set
            {
                if (value <= 0)
                    throw new DepoException("Birim hacim 0'dan büyük olmalı.");
                birimHacim = value;
            }
        }

       
        public abstract string Tip { get; }
        public abstract bool RafUygunMu(Raf raf);

       
        public virtual double DolulukOrani { get { return 1.0; } }

       
        public virtual bool SktZorunlu { get { return false; } }

       
        public static Urun Olustur(string tip)
        {
            if (tip == "Kirilgan") return new KirilganUrun();
            if (tip == "Soguk") return new SogukUrun();
            return new StandartUrun();
        }

        public override string ToString()
        {
            return Ad;
        }
    }

    public class StandartUrun : Urun
    {
        public override string Tip { get { return "Standart"; } }

        public override bool RafUygunMu(Raf raf)
        {
            return raf.Tip == "Standart";
        }
    }

    public class KirilganUrun : Urun
    {
        public override string Tip { get { return "Kirilgan"; } }

        
        public override double DolulukOrani { get { return 0.8; } }

        public override bool RafUygunMu(Raf raf)
        {
            return raf.Tip == "Standart";
        }
    }

    public class SogukUrun : Urun
    {
        public override string Tip { get { return "Soguk"; } }
        public override bool SktZorunlu { get { return true; } }

        public override bool RafUygunMu(Raf raf)
        {
            return raf.Tip == "Soguk";
        }
    }
}
