namespace KampusGuvenlikOyunu
{
    // 3. FORM: Ana Menu Formu (MenuStrip ve seviye secimi burada)
    public partial class FormAnaMenu : Form
    {
        private readonly int _kullaniciId;
        private readonly string _kullaniciAdi;
        private readonly string _adSoyad;

        public bool UygulamadanCikilsinMi { get; private set; }

        // FormGiris'ten gelen kullanici bilgileri constructor ile alinir
        public FormAnaMenu(int kullaniciId, string kullaniciAdi, string adSoyad)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
            _kullaniciAdi = kullaniciAdi;
            _adSoyad = adSoyad;

            lblHosgeldin.Text = $"Hoş geldiniz, {_adSoyad} ({_kullaniciAdi})";
        }

        private void OyunuBaslat(int seviye)
        {
            // Kullanici bilgisi ve secilen seviyeyi Oyun Formuna gonderiyoruz
            FormOyun oyunFormu = new FormOyun(_kullaniciId, _kullaniciAdi, _adSoyad, seviye);
            oyunFormu.ShowDialog();

            // Oyun Formundan geri donen son skor bilgisini Ana Menude gosteriyoruz
            if (oyunFormu.OyunTamamlandi)
            {
                lblSonOyun.Text = $"Son Vardiya -> Seviye {oyunFormu.SonSeviye} | Puan: {oyunFormu.SonPuan} | Doğru: {oyunFormu.SonDogru} | Yanlış: {oyunFormu.SonYanlis}";
            }
        }

        private void btnSeviye1_Click(object sender, EventArgs e)
        {
            OyunuBaslat(1);
        }

        private void btnSeviye2_Click(object sender, EventArgs e)
        {
            OyunuBaslat(2);
        }

        private void btnIstatistik_Click(object sender, EventArgs e)
        {
            // Kullanici bilgilerini Istatistik ve Grafik Formuna gonderiyoruz
            FormIstatistik istatistikFormu = new FormIstatistik(_kullaniciId, _kullaniciAdi, _adSoyad);
            istatistikFormu.ShowDialog();
        }

        private void oturumuKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UygulamadanCikilsinMi = false;
            this.Close();
        }

        private void cikisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UygulamadanCikilsinMi = true;
            this.Close();
        }

        private void nasilOynanirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string metin =
                "NASIL OYNANIR?\n\n" +
                "Her vardiyada kapıya 8 kişi gelir.\n\n" +
                "SEVİYE 1 (Kart Kontrolü):\n" +
                "- Kişinin öğrenci kartı varsa 'GEÇİR' butonuna basın.\n" +
                "- Kartı yoksa 'REDDET' butonuna basın.\n\n" +
                "SEVİYE 2 (Sahte Kart Kontrolü):\n" +
                "- Karttaki ad-soyad, kişinin söylediği ad-soyad ile aynı olmalı.\n" +
                "- Son geçerlilik tarihi bugünden (27.12.2026) eski olmamalı.\n" +
                "- Üniversite adı 'Anadolu Teknoloji Üniversitesi' olmalı.\n" +
                "- Bunlardan biri bile hatalıysa kart sahtedir -> 'REDDET' butonuna basın.\n\n" +
                "PUANLAMA:\n" +
                "Doğru karar: +10 Puan  |  Yanlış karar: -5 Puan";

            MessageBox.Show(metin, "Nasıl Oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hakkindaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Kampüs Güvenlik Kontrol Oyunu\n\nMetin tabanlı üniversite kapı güvenliği simülasyonu.\nC# Windows Forms + SQLite + Chart + Dosyalama",
                "Hakkında",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
