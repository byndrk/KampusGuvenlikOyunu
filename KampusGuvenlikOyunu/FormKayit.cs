namespace KampusGuvenlikOyunu
{
    // 2. FORM: Kullanici Kayit Formu
    public partial class FormKayit : Form
    {
        // Kayit basarili olursa bu ozellik FormGiris'e geri aktarilir
        public string KayitliKullaniciAdi { get; private set; }

        public FormKayit()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string sifreTekrar = txtSifreTekrar.Text.Trim();

            // Basit dogrulama kontrolleri
            if (adSoyad == "" || kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler birbiriyle uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // SQLite veritabanina kaydet
            bool eklendi = Veritabani.KayitOl(adSoyad, kullaniciAdi, sifre);

            if (eklendi)
            {
                KayitliKullaniciAdi = kullaniciAdi;
                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor. Başka bir ad seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
