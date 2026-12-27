namespace KampusGuvenlikOyunu
{
    // 4. FORM: Metin Tabanli Oyun Formu (Seviye 1 ve Seviye 2)
    public partial class FormOyun : Form
    {
        private const int ToplamKisiSayisi = 8;

        private readonly int _kullaniciId;
        private readonly string _kullaniciAdi;
        private readonly string _adSoyad;

        private int _seviye;
        private int _kisiSirasi;
        private int _puan;
        private int _dogruSayisi;
        private int _yanlisSayisi;
        private Ziyaretci _mevcutKisi;

        // FormAnaMenu'ye geri aktarilan oyun sonu bilgileri
        public bool OyunTamamlandi { get; private set; }
        public int SonSeviye { get; private set; }
        public int SonPuan { get; private set; }
        public int SonDogru { get; private set; }
        public int SonYanlis { get; private set; }

        public FormOyun(int kullaniciId, string kullaniciAdi, string adSoyad, int seviye)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
            _kullaniciAdi = kullaniciAdi;
            _adSoyad = adSoyad;

            SeviyeyiBaslat(seviye);
        }

        private void SeviyeyiBaslat(int seviye)
        {
            _seviye = seviye;
            _kisiSirasi = 0;
            _puan = 0;
            _dogruSayisi = 0;
            _yanlisSayisi = 0;

            lblTarih.Text = "Tarih: " + Ziyaretci.BugununTarihi.ToString("dd.MM.yyyy");

            if (_seviye == 1)
            {
                this.Text = "Kampüs Güvenlik - Seviye 1 (Kart Kontrolü)";
                lblKural.Text = "SEVİYE 1 KURALI: Sadece öğrenci kartı olanlar geçebilir. Kartı olmayanları REDDET.";
            }
            else
            {
                this.Text = "Kampüs Güvenlik - Seviye 2 (Sahte Kart Kontrolü)";
                lblKural.Text = "SEVİYE 2 KURALI: İsim aynı olmalı, tarih 27.12.2026 sonrası olmalı, üniversite 'Anadolu Teknoloji Üniversitesi' olmalı.";
            }

            YeniKisiGetir();
        }

        private void YeniKisiGetir()
        {
            _kisiSirasi++;
            _mevcutKisi = Ziyaretci.Uret(_seviye);

            UstBilgiyiGuncelle();

            // Kapidaki kisinin beyanini yaz (tamamen metin tabanli)
            lblKisiAd.Text = "Ad Soyad: " + _mevcutKisi.SoyledigiAdSoyad;
            lblKisiBolum.Text = "Bölüm: " + _mevcutKisi.Bolum;
            lblKisiMesaj.Text = "Söylediği: \"" + _mevcutKisi.Mesaj + "\"";

            // Kart bilgilerini yaz
            if (_mevcutKisi.KartiVarMi)
            {
                lblKartDurum.Text = "KART MEVCUT";
                lblKartDurum.ForeColor = Color.DarkGreen;
                lblKartUniversite.Text = "Üniversite: " + _mevcutKisi.UniversiteAdi;
                lblKartAd.Text = "Karttaki İsim: " + _mevcutKisi.KarttakiAdSoyad;
                lblKartNo.Text = "Öğrenci No: " + _mevcutKisi.OgrenciNo;
                lblKartTarih.Text = "Son Geçerlilik: " + _mevcutKisi.SonGecerlilikTarihi.ToString("dd.MM.yyyy");
            }
            else
            {
                lblKartDurum.Text = "ÖĞRENCİ KARTI YOK!";
                lblKartDurum.ForeColor = Color.DarkRed;
                lblKartUniversite.Text = "Üniversite: -";
                lblKartAd.Text = "Karttaki İsim: -";
                lblKartNo.Text = "Öğrenci No: -";
                lblKartTarih.Text = "Son Geçerlilik: -";
            }

            // Butonlari karar vermeye hazir hale getir
            btnGecir.Enabled = true;
            btnReddet.Enabled = true;
            btnSonraki.Enabled = false;
            lblSonuc.ForeColor = Color.Black;
            lblSonuc.Text = "Bilgileri inceleyip GEÇİR veya REDDET butonuna basınız.";
        }

        private void KararVer(bool gecirdiMi)
        {
            bool kararDogru = (gecirdiMi == _mevcutKisi.GecebilirMi);

            if (kararDogru)
            {
                _puan += 10;
                _dogruSayisi++;
                lblSonuc.ForeColor = Color.DarkGreen;
                lblSonuc.Text = $"DOĞRU KARAR! (+10 Puan) - {_mevcutKisi.Aciklama}";
            }
            else
            {
                _puan -= 5;
                if (_puan < 0)
                {
                    _puan = 0;
                }
                _yanlisSayisi++;
                lblSonuc.ForeColor = Color.DarkRed;
                lblSonuc.Text = $"YANLIŞ KARAR! (-5 Puan) - {_mevcutKisi.Aciklama}";
            }

            UstBilgiyiGuncelle();

            btnGecir.Enabled = false;
            btnReddet.Enabled = false;
            btnSonraki.Enabled = true;

            if (_kisiSirasi >= ToplamKisiSayisi)
            {
                btnSonraki.Text = "Vardiyayı Bitir";
            }
            else
            {
                btnSonraki.Text = "Sonraki Kişi ->";
            }
        }

        private void UstBilgiyiGuncelle()
        {
            lblSeviye.Text = $"Seviye: {_seviye}";
            lblSira.Text = $"Kişi: {_kisiSirasi} / {ToplamKisiSayisi}";
            lblPuan.Text = $"Puan: {_puan}";
            lblDogruYanlis.Text = $"Doğru: {_dogruSayisi} | Yanlış: {_yanlisSayisi}";
        }

        private void btnGecir_Click(object sender, EventArgs e)
        {
            KararVer(true);
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            KararVer(false);
        }

        private void btnSonraki_Click(object sender, EventArgs e)
        {
            if (_kisiSirasi < ToplamKisiSayisi)
            {
                YeniKisiGetir();
                return;
            }

            // Vardiya bitti -> 1) SQLite veritabanina kaydet
            Veritabani.SkorKaydet(_kullaniciId, _kullaniciAdi, _seviye, _puan, _dogruSayisi, _yanlisSayisi);

            // 2) Dosyalama islemi: vardiya_gunlugu.txt dosyasina satir ekle
            string gunlukYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vardiya_gunlugu.txt");
            string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm}] Görevli: {_adSoyad} ({_kullaniciAdi}) | Seviye: {_seviye} | Puan: {_puan} | Doğru: {_dogruSayisi} | Yanlış: {_yanlisSayisi}{Environment.NewLine}";
            File.AppendAllText(gunlukYolu, satir);

            // Ana menuye donecek sonuclari kaydet
            OyunTamamlandi = true;
            SonSeviye = _seviye;
            SonPuan = _puan;
            SonDogru = _dogruSayisi;
            SonYanlis = _yanlisSayisi;

            string ozet =
                $"Vardiya Tamamlandı! (Seviye {_seviye})\n\n" +
                $"Toplam Puan: {_puan}\n" +
                $"Doğru Karar: {_dogruSayisi}\n" +
                $"Yanlış Karar: {_yanlisSayisi}\n\n" +
                "Skorunuz veritabanına ve vardiya günlüğüne kaydedildi.";

            if (_seviye == 1)
            {
                DialogResult secim = MessageBox.Show(
                    ozet + "\n\nŞimdi Seviye 2'ye (Sahte Kart Kontrolü) geçmek ister misiniz?",
                    "Seviye 1 Tamamlandı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (secim == DialogResult.Yes)
                {
                    SeviyeyiBaslat(2);
                    return;
                }
            }
            else
            {
                MessageBox.Show(ozet, "Seviye 2 Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.Close();
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
