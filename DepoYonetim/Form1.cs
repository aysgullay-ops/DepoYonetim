namespace DepoYonetim
{
    public partial class Form1 : Form
    {
        Veritabani db = new Veritabani();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(170, 45, 55, 65);
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                Kullanici k = db.GirisYap(txtKullaniciAdi.Text.Trim(), txtSifre.Text);
                if (k == null)
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                    return;

                }
                Form2 frm = new Form2(k);
                frm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }


        private void btnKayit_Click(object sender, EventArgs e)
        {
            try
            {
                Kullanici k = new Kullanici();
                k.KullaniciAdi = txtKullaniciAdi.Text;
                k.Sifre = txtSifre.Text;
                db.KayitOl(k);
                MessageBox.Show("Kayıt başarılı, şimdi giriş yapabilirsiniz.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

       
    }
}

        

