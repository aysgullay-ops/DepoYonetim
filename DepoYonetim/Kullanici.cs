using System.Security.Cryptography;
using System.Text;

namespace DepoYonetim
{
    public class Kullanici
    {
        private string kullaniciAdi;
        private string sifre;

        public int Id { get; set; }

        public string KullaniciAdi
        {
            get { return kullaniciAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new DepoException("Kullanıcı adı en az 3 karakter olmalı.");
                kullaniciAdi = value.Trim();
            }
        }

        public string Sifre
        {
            get { return sifre; }
            set
            {
                if (value == null || value.Length < 6)
                    throw new DepoException("Şifre en az 6 karakter olmalı.");
                sifre = value;
            }
        }


        public static string Hashle(string metin)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] dizi = sha.ComputeHash(Encoding.UTF8.GetBytes(metin));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in dizi)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }
    }
}
