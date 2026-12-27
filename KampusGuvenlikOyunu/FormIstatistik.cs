using System.Data;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;

namespace KampusGuvenlikOyunu
{
    // 5. FORM: Istatistik, Grafik (Chart) ve Dosyalama Formu
    public partial class FormIstatistik : Form
    {
        private readonly int _kullaniciId;
        private readonly string _kullaniciAdi;
        private readonly string _adSoyad;
        private DataTable _aktifTablo;

        public FormIstatistik(int kullaniciId, string kullaniciAdi, string adSoyad)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
            _kullaniciAdi = kullaniciAdi;
            _adSoyad = adSoyad;

            lblBaslik.Text = $"İstatistikler - {_adSoyad} ({_kullaniciAdi})";

            // Acilista kullanicinin kendi skorlarini yukle
            VerileriYukle(sadeceBenim: true);
        }

        private void VerileriYukle(bool sadeceBenim)
        {
            if (sadeceBenim)
            {
                _aktifTablo = Veritabani.KullaniciSkorlariniGetir(_kullaniciId);
            }
            else
            {
                _aktifTablo = Veritabani.TumSkorlariGetir();
            }

            dgvSkorlar.DataSource = _aktifTablo;
            GrafigiCiz(_aktifTablo, sadeceBenim);
        }

        // Chart kontrolune puan sutun grafigini cizer
        private void GrafigiCiz(DataTable tablo, bool sadeceBenim)
        {
            chartSkorlar.Series.Clear();
            chartSkorlar.Titles.Clear();

            string baslik = sadeceBenim ? "Oyunlara Göre Puan Gelişimi" : "Tüm Kullanıcılar Puan Grafiği";
            chartSkorlar.Titles.Add(baslik);

            Series seri = new Series("Puan");
            seri.ChartType = SeriesChartType.Column;
            seri.IsValueShownAsLabel = true;

            foreach (DataRow satir in tablo.Rows)
            {
                string etiket = sadeceBenim
                    ? $"Oyun {satir["OyunNo"]} (S{satir["Seviye"]})"
                    : $"{satir["Kullanici"]} (S{satir["Seviye"]})";

                int puan = Convert.ToInt32(satir["Puan"]);
                seri.Points.AddXY(etiket, puan);
            }

            chartSkorlar.Series.Add(seri);
            chartSkorlar.ChartAreas[0].AxisX.Title = "Oyunlar";
            chartSkorlar.ChartAreas[0].AxisY.Title = "Puan";
            chartSkorlar.ChartAreas[0].AxisY.Minimum = 0;
        }

        private void btnBenimSkorlar_Click(object sender, EventArgs e)
        {
            VerileriYukle(sadeceBenim: true);
        }

        private void btnTumSkorlar_Click(object sender, EventArgs e)
        {
            VerileriYukle(sadeceBenim: false);
        }

        // DOSYALAMA 1: Tablodaki skorlari .txt dosyasi olarak kaydetme
        private void btnRaporKaydet_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydetPenceresi = new SaveFileDialog();
            kaydetPenceresi.Filter = "Metin Dosyası (*.txt)|*.txt";
            kaydetPenceresi.FileName = "vardiya_raporu.txt";

            if (kaydetPenceresi.ShowDialog() == DialogResult.OK)
            {
                StringBuilder metin = new StringBuilder();
                metin.AppendLine("========================================");
                metin.AppendLine("   KAMPÜS GÜVENLİK VARDİYA RAPORU");
                metin.AppendLine("========================================");
                metin.AppendLine($"Görevli: {_adSoyad} ({_kullaniciAdi})");
                metin.AppendLine($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}");
                metin.AppendLine("----------------------------------------");

                if (_aktifTablo.Rows.Count == 0)
                {
                    metin.AppendLine("Henüz kayıtlı oyun skoru bulunmamaktadır.");
                }
                else
                {
                    foreach (DataRow satir in _aktifTablo.Rows)
                    {
                        metin.AppendLine(
                            $"#{satir["OyunNo"]} | Kullanıcı: {satir["Kullanici"]} | Seviye: {satir["Seviye"]} | " +
                            $"Puan: {satir["Puan"]} | Doğru: {satir["Dogru"]} | Yanlış: {satir["Yanlis"]} | Tarih: {satir["Tarih"]}"
                        );
                    }
                }

                File.WriteAllText(kaydetPenceresi.FileName, metin.ToString(), Encoding.UTF8);
                txtDosyaIcerik.Text = metin.ToString();

                MessageBox.Show("Rapor başarıyla dosyaya kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // DOSYALAMA 2: Secilen .txt rapor dosyasini okuyup ekranda gosterme
        private void btnRaporOku_Click(object sender, EventArgs e)
        {
            OpenFileDialog acPenceresi = new OpenFileDialog();
            acPenceresi.Filter = "Metin Dosyası (*.txt)|*.txt";

            if (acPenceresi.ShowDialog() == DialogResult.OK)
            {
                string icerik = File.ReadAllText(acPenceresi.FileName, Encoding.UTF8);
                txtDosyaIcerik.Text = icerik;
            }
        }

        // DOSYALAMA 3: Otomatik kaydedilen vardiya_gunlugu.txt dosyasini okuma
        private void btnGunlukOku_Click(object sender, EventArgs e)
        {
            string gunlukYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vardiya_gunlugu.txt");

            if (File.Exists(gunlukYolu))
            {
                txtDosyaIcerik.Text = File.ReadAllText(gunlukYolu, Encoding.UTF8);
            }
            else
            {
                txtDosyaIcerik.Text = "Henüz vardiya günlüğü dosyası oluşmadı. Önce bir oyun tamamlayın.";
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
