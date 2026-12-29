using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace DepoYonetim
{
    public partial class Form2 : Form
    {
        Veritabani db = new Veritabani();
        Kullanici aktifKullanici;



        public Form2(Kullanici k)
        {
            InitializeComponent();
            aktifKullanici = k;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

            lblKullanici.Text = "Hoş geldin, " + aktifKullanici.KullaniciAdi;
            cmbUrunTip.SelectedIndex = 0;
            cmbRafTip.SelectedIndex = 0;
            Yenile();
        }


        private void Yenile()
        {
            try
            {
                dgvUrunler.DataSource = db.UrunleriListele();
                dgvRaflar.DataSource = db.RaflariListele();
                dgvLotlar.DataSource = db.LotlariListele();
                dgvStok.DataSource = db.StokListele();

                cmbKabulUrun.DataSource = db.UrunleriGetir();
                cmbRaf.DataSource = db.RaflariGetir();
                cmbLot.DisplayMember = "Bilgi";
                cmbLot.ValueMember = "LotId";
                cmbLot.DataSource = db.BekleyenLotlar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }


        private int SeciliId(DataGridView dgv)
        {
            if (dgv.CurrentRow == null)
                throw new DepoException("Önce tablodan bir satır seçin.");
            return Convert.ToInt32(dgv.CurrentRow.Cells[0].Value);
        }

        private bool SilmeOnayi()
        {
            return MessageBox.Show("Seçili kayıt silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes;
        }



        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Urun u = Urun.Olustur(cmbUrunTip.Text);
                u.Ad = txtUrunAd.Text;
                u.Barkod = txtBarkod.Text;
                u.BirimHacim = (double)nudUrunHacim.Value;
                db.UrunEkle(u);
                Yenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }



        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            try
            {
                int id = SeciliId(dgvUrunler);
                if (SilmeOnayi())
                {
                    db.Sil("Urunler", "UrunId", id);
                    Yenile();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRafEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Raf r = new Raf();
                r.Kod = txtRafKod.Text;
                r.Tip = cmbRafTip.Text;
                r.MaxHacim = (double)nudRafHacim.Value;
                db.RafEkle(r);
                Yenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }

        }

        private void btnRafSil_Click(object sender, EventArgs e)
        {
            try
            {
                int id = SeciliId(dgvRaflar);
                if (SilmeOnayi())
                {
                    db.Sil("Raflar", "RafId", id);
                    Yenile();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }

        }

        private void btnKabulEt_Click(object sender, EventArgs e)
        {
            try
            {
                Lot lot = new Lot();
                lot.Urun = cmbKabulUrun.SelectedItem as Urun;
                lot.Tedarikci = txtTedarikci.Text;
                lot.LotNo = txtLotNo.Text;
                lot.Adet = (int)nudLotAdet.Value;
                if (chkSkt.Checked)
                    lot.Skt = dtpSkt.Value.Date;

                db.LotEkle(lot, aktifKullanici.Id);
                Yenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }

        }

        private void btnLotSil_Click(object sender, EventArgs e)
        {
            try
            {
                int id = SeciliId(dgvLotlar);
                if (SilmeOnayi())
                {
                    db.Sil("Lotlar", "LotId", id);
                    Yenile();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }

        }

        private void btnYerlestir_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView lot = cmbLot.SelectedItem as DataRowView;
                Raf raf = cmbRaf.SelectedItem as Raf;
                if (lot == null || raf == null)
                    throw new DepoException("Lot ve raf seçin.");

                db.Yerlestir(Convert.ToInt32(lot["LotId"]), Convert.ToInt32(lot["UrunId"]),
                             Convert.ToInt32(lot["Kalan"]), raf, (int)nudAdet.Value);
                Yenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }

        }

        private void btnYerlesimSil_Click(object sender, EventArgs e)
        {
            try
            {
                int id = SeciliId(dgvStok);
                if (SilmeOnayi())
                {
                    db.Sil("Yerlesimler", "YerlesimId", id);
                    Yenile();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }

        }
        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

      

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {

            Color bgColor = (e.Index == tabControl1.SelectedIndex)
                ? Color.FromArgb(45, 55, 65)
                : Color.FromArgb(30, 38, 46);

            using (SolidBrush bgBrush = new SolidBrush(bgColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }


            string tabText = tabControl1.TabPages[e.Index].Text;
            TextRenderer.DrawText(e.Graphics, tabText, e.Font, e.Bounds, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                                      "Çıkış Onayı",
                                      MessageBoxButtons.YesNo,
                                      MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                Form1 giris = new Form1();
                giris.Show();
                this.Hide(); 
            }
        }
    }
}
