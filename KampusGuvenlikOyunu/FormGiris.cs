namespace KampusGuvenlikOyunu
{
    // 1. FORM: Kullanici Giris Formu
    public partial class FormGiris : Form
    {
        public FormGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Veritabanindan kullaniciyi kontrol et
            bool basarili = Veritabani.GirisYap(kullaniciAdi, sifre, out int kullaniciId, out string adSoyad);

            if (basarili)
            {
                // Formlar arasi veri aktarimi: kullanici bilgilerini Ana Menuye gonderiyoruz
                FormAnaMenu anaMenu = new FormAnaMenu(kullaniciId, kullaniciAdi, adSoyad);
                this.Hide();
                anaMenu.ShowDialog();

                // Ana menu kapaninca tekrar giris ekranina don (oturum kapatildiysa)
                if (anaMenu.UygulamadanCikilsinMi)
                {
                    Application.Exit();
                }
                else
                {
                    txtSifre.Clear();
                    this.Show();
                }
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            // Kayit formunu ac ve kayit olan kullanici adini geri al (formlar arasi veri alisverisi)
            FormKayit kayitFormu = new FormKayit();
            if (kayitFormu.ShowDialog() == DialogResult.OK)
            {
                txtKullaniciAdi.Text = kayitFormu.KayitliKullaniciAdi;
                txtSifre.Clear();
                txtSifre.Focus();
            }
        }
    }
}
