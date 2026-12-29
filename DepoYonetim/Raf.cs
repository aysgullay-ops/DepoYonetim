namespace DepoYonetim
{
    public class Raf
    {
        private string kod;
        private double maxHacim;

        public int Id { get; set; }
        public string Tip { get; set; }
        public double DoluHacim { get; set; }

        public string Kod
        {
            get { return kod; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new DepoException("Raf kodu boş olamaz.");
                kod = value.Trim().ToUpper();
            }
        }

        public double MaxHacim
        {
            get { return maxHacim; }
            set
            {
                if (value <= 0)
                    throw new DepoException("Raf hacmi 0'dan büyük olmalı.");
                maxHacim = value;
            }
        }

        
        public int SigacakAdet(Urun urun)
        {
            double bosHacim = MaxHacim * urun.DolulukOrani - DoluHacim;
            if (bosHacim <= 0)
                return 0;
            return (int)(bosHacim / urun.BirimHacim);
        }

        public override string ToString()
        {
            return Kod + " (" + Tip + ")";
        }
    }
}
