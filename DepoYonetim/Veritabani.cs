using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DepoYonetim
{
    
    public class Veritabani
    {

        string baglantiCumlesi = @"Data Source=.\SQLEXPRESS;Initial Catalog=DepoDB;Integrated Security=True";


        public DataTable Getir(string sorgu, params SqlParameter[] parametreler)
        {
            DataTable dt = new DataTable();
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddRange(parametreler);
                da.Fill(dt);
            }
            return dt;
        }

        
        public void Calistir(string sorgu, params SqlParameter[] parametreler)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddRange(parametreler);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
               
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new DepoException("Bu kayıt zaten var.");
                if (ex.Number == 547)
                    throw new DepoException("Bu kayıt başka kayıtlarda kullanıldığı için silinemez.");
                throw;
            }
        }

        

        public void KayitOl(Kullanici k)
        {
            Calistir("INSERT INTO Kullanicilar (KullaniciAdi, SifreHash) VALUES (@ad, @sifre)",
                new SqlParameter("@ad", k.KullaniciAdi),
                new SqlParameter("@sifre", Kullanici.Hashle(k.Sifre)));
        }

        
        public Kullanici GirisYap(string ad, string sifre)
        {
            DataTable dt = Getir("SELECT KullaniciId FROM Kullanicilar WHERE KullaniciAdi = @ad AND SifreHash = @sifre",
                new SqlParameter("@ad", ad),
                new SqlParameter("@sifre", Kullanici.Hashle(sifre)));
            if (dt.Rows.Count == 0)
                return null;

            Kullanici k = new Kullanici();
            k.Id = Convert.ToInt32(dt.Rows[0]["KullaniciId"]);
            k.KullaniciAdi = ad;
            return k;
        }

       

        public void UrunEkle(Urun u)
        {
            Calistir("INSERT INTO Urunler (UrunAdi, Barkod, UrunTipi, BirimHacim) VALUES (@ad, @barkod, @tip, @hacim)",
                new SqlParameter("@ad", u.Ad),
                new SqlParameter("@barkod", u.Barkod),
                new SqlParameter("@tip", u.Tip),
                new SqlParameter("@hacim", u.BirimHacim));
        }

        public DataTable UrunleriListele()
        {
            return Getir("SELECT UrunId, UrunAdi AS [Ürün Adı], Barkod, UrunTipi AS Tip, BirimHacim AS [Birim Hacim] FROM Urunler");
        }

      
        public List<Urun> UrunleriGetir()
        {
            List<Urun> liste = new List<Urun>();
            foreach (DataRow s in Getir("SELECT * FROM Urunler").Rows)
            {
                Urun u = Urun.Olustur(s["UrunTipi"].ToString());
                u.Id = Convert.ToInt32(s["UrunId"]);
                u.Ad = s["UrunAdi"].ToString();
                u.Barkod = s["Barkod"].ToString();
                u.BirimHacim = Convert.ToDouble(s["BirimHacim"]);
                liste.Add(u);
            }
            return liste;
        }



        public void RafEkle(Raf r)
        {
            Calistir("INSERT INTO Raflar (RafKodu, RafTipi, MaxHacim) VALUES (@kod, @tip, @hacim)",
                new SqlParameter("@kod", r.Kod),
                new SqlParameter("@tip", r.Tip),
                new SqlParameter("@hacim", r.MaxHacim));
        }

        
        string rafSorgusu = @"SELECT r.RafId, r.RafKodu, r.RafTipi, r.MaxHacim,
                                     ISNULL(SUM(y.Adet * u.BirimHacim), 0) AS DoluHacim   
                              FROM Raflar r
                              LEFT JOIN Yerlesimler y ON y.RafId = r.RafId
                              LEFT JOIN Lotlar l ON l.LotId = y.LotId
                              LEFT JOIN Urunler u ON u.UrunId = l.UrunId
                              GROUP BY r.RafId, r.RafKodu, r.RafTipi, r.MaxHacim";

        public DataTable RaflariListele()
        {
            return Getir(rafSorgusu);
        }

        public List<Raf> RaflariGetir()
        {
            List<Raf> liste = new List<Raf>();
            foreach (DataRow s in Getir(rafSorgusu).Rows)
            {
                Raf r = new Raf();
                r.Id = Convert.ToInt32(s["RafId"]);
                r.Kod = s["RafKodu"].ToString();
                r.Tip = s["RafTipi"].ToString();
                r.MaxHacim = Convert.ToDouble(s["MaxHacim"]);
                r.DoluHacim = Convert.ToDouble(s["DoluHacim"]);
                liste.Add(r);
            }
            return liste;
        }

       

        public void LotEkle(Lot lot, int kullaniciId)
        {
            lot.Kontrol();
            Calistir("INSERT INTO Lotlar (UrunId, KullaniciId, Tedarikci, LotNo, Adet, SKT) VALUES (@urun, @kul, @ted, @lot, @adet, @skt)",
                new SqlParameter("@urun", lot.Urun.Id),
                new SqlParameter("@kul", kullaniciId),
                new SqlParameter("@ted", lot.Tedarikci),
                new SqlParameter("@lot", lot.LotNo),
                new SqlParameter("@adet", lot.Adet),
                new SqlParameter("@skt", (object)lot.Skt ?? DBNull.Value));
        }

      
        string lotSorgusu = @"SELECT l.LotId, l.UrunId, u.UrunAdi AS [Ürün], l.Tedarikci AS [Tedarikçi], l.LotNo AS [Lot No],
                                     l.Adet, l.Adet - ISNULL((SELECT SUM(Adet) FROM Yerlesimler WHERE LotId = l.LotId), 0) AS Kalan, l.SKT
                              FROM Lotlar l INNER JOIN Urunler u ON u.UrunId = l.UrunId";

        public DataTable LotlariListele()
        {
            return Getir(lotSorgusu);
        }

        public DataTable BekleyenLotlar()
        {
            return Getir("SELECT *, [Lot No] + ' - ' + [Ürün] AS Bilgi FROM (" + lotSorgusu + ") t WHERE Kalan > 0");
        }

       

        public void Yerlestir(int lotId, int urunId, int kalan, Raf raf, int adet)
        {
            Urun urun = UrunleriGetir().Find(u => u.Id == urunId);

            if (adet > kalan)
                throw new DepoException("Bu lotta yerleştirilecek " + kalan + " adet ürün kaldı.");
            if (!urun.RafUygunMu(raf))   
                throw new DepoException(urun.Tip + " ürün " + raf.Kod + " rafına konamaz.");
            if (adet > raf.SigacakAdet(urun))
                throw new DepoException("Raf kapasitesi yetersiz! Bu rafa en fazla " + raf.SigacakAdet(urun) + " adet sığar.");

            Calistir("INSERT INTO Yerlesimler (LotId, RafId, Adet) VALUES (@lot, @raf, @adet)",
                new SqlParameter("@lot", lotId),
                new SqlParameter("@raf", raf.Id),
                new SqlParameter("@adet", adet));
        }

        public DataTable StokListele()
        {
            return Getir(@"SELECT y.YerlesimId, r.RafKodu AS Raf, u.UrunAdi AS [Ürün], l.LotNo AS [Lot No], y.Adet, l.SKT
                           FROM Yerlesimler y
                           INNER JOIN Raflar r ON r.RafId = y.RafId
                           INNER JOIN Lotlar l ON l.LotId = y.LotId
                           INNER JOIN Urunler u ON u.UrunId = l.UrunId");
        }


        public void Sil(string tablo, string idSutunu, int id)
        {
            Calistir("DELETE FROM " + tablo + " WHERE " + idSutunu + " = @id", new SqlParameter("@id", id));
        }
    }
}
