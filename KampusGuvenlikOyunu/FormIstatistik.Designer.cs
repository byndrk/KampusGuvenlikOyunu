using System.Windows.Forms.DataVisualization.Charting;

namespace KampusGuvenlikOyunu
{
    partial class FormIstatistik
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblBaslik;
        private Button btnBenimSkorlar;
        private Button btnTumSkorlar;
        private DataGridView dgvSkorlar;
        private Chart chartSkorlar;
        private GroupBox grpDosya;
        private Button btnRaporKaydet;
        private Button btnRaporOku;
        private Button btnGunlukOku;
        private TextBox txtDosyaIcerik;
        private Button btnKapat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ChartArea chartArea1 = new ChartArea();
            Series series1 = new Series();

            lblBaslik = new Label();
            btnBenimSkorlar = new Button();
            btnTumSkorlar = new Button();
            dgvSkorlar = new DataGridView();
            chartSkorlar = new Chart();
            grpDosya = new GroupBox();
            btnRaporKaydet = new Button();
            btnRaporOku = new Button();
            btnGunlukOku = new Button();
            txtDosyaIcerik = new TextBox();
            btnKapat = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartSkorlar).BeginInit();
            grpDosya.SuspendLayout();
            SuspendLayout();

            // lblBaslik
            lblBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Size = new Size(460, 28);
            lblBaslik.Text = "Skorlar, Puan Grafiği ve Dosya İşlemleri";

            // btnBenimSkorlar
            btnBenimSkorlar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBenimSkorlar.Location = new Point(510, 14);
            btnBenimSkorlar.Size = new Size(145, 30);
            btnBenimSkorlar.Text = "Benim Skorlarım";
            btnBenimSkorlar.UseVisualStyleBackColor = true;
            btnBenimSkorlar.Click += btnBenimSkorlar_Click;

            // btnTumSkorlar
            btnTumSkorlar.Font = new Font("Segoe UI", 9.5F);
            btnTumSkorlar.Location = new Point(665, 14);
            btnTumSkorlar.Size = new Size(145, 30);
            btnTumSkorlar.Text = "Tüm Kullanıcılar";
            btnTumSkorlar.UseVisualStyleBackColor = true;
            btnTumSkorlar.Click += btnTumSkorlar_Click;

            // dgvSkorlar
            dgvSkorlar.AllowUserToAddRows = false;
            dgvSkorlar.AllowUserToDeleteRows = false;
            dgvSkorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSkorlar.Location = new Point(20, 55);
            dgvSkorlar.Name = "dgvSkorlar";
            dgvSkorlar.ReadOnly = true;
            dgvSkorlar.RowHeadersVisible = false;
            dgvSkorlar.Size = new Size(390, 270);

            // chartSkorlar (Odev gereksinimi: Chart kullanimi)
            chartArea1.Name = "ChartArea1";
            chartSkorlar.ChartAreas.Add(chartArea1);
            chartSkorlar.Location = new Point(425, 55);
            chartSkorlar.Name = "chartSkorlar";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Puan";
            chartSkorlar.Series.Add(series1);
            chartSkorlar.Size = new Size(385, 270);
            chartSkorlar.Text = "Puan Grafiği";

            // grpDosya (Odev gereksinimi: Dosyalama islemleri)
            grpDosya.Controls.Add(txtDosyaIcerik);
            grpDosya.Controls.Add(btnGunlukOku);
            grpDosya.Controls.Add(btnRaporOku);
            grpDosya.Controls.Add(btnRaporKaydet);
            grpDosya.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDosya.Location = new Point(20, 338);
            grpDosya.Name = "grpDosya";
            grpDosya.Size = new Size(790, 200);
            grpDosya.Text = "Dosyalama İşlemleri (Vardiya Raporu Kaydet / Oku)";

            // btnRaporKaydet
            btnRaporKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            btnRaporKaydet.Location = new Point(15, 28);
            btnRaporKaydet.Size = new Size(210, 32);
            btnRaporKaydet.Text = "Raporu Dosyaya Kaydet (.txt)";
            btnRaporKaydet.UseVisualStyleBackColor = true;
            btnRaporKaydet.Click += btnRaporKaydet_Click;

            // btnRaporOku
            btnRaporOku.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            btnRaporOku.Location = new Point(240, 28);
            btnRaporOku.Size = new Size(210, 32);
            btnRaporOku.Text = "Dosyadan Rapor Oku (.txt)";
            btnRaporOku.UseVisualStyleBackColor = true;
            btnRaporOku.Click += btnRaporOku_Click;

            // btnGunlukOku
            btnGunlukOku.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            btnGunlukOku.Location = new Point(465, 28);
            btnGunlukOku.Size = new Size(210, 32);
            btnGunlukOku.Text = "Otomatik Vardiya Günlüğünü Aç";
            btnGunlukOku.UseVisualStyleBackColor = true;
            btnGunlukOku.Click += btnGunlukOku_Click;

            // txtDosyaIcerik
            txtDosyaIcerik.Font = new Font("Consolas", 9F, FontStyle.Regular);
            txtDosyaIcerik.Location = new Point(15, 70);
            txtDosyaIcerik.Multiline = true;
            txtDosyaIcerik.ReadOnly = true;
            txtDosyaIcerik.ScrollBars = ScrollBars.Vertical;
            txtDosyaIcerik.Size = new Size(760, 118);
            txtDosyaIcerik.Text = "Dosyadan okunan rapor veya vardiya günlüğü burada görünecektir.";

            // btnKapat
            btnKapat.Font = new Font("Segoe UI", 9.5F);
            btnKapat.Location = new Point(690, 548);
            btnKapat.Size = new Size(120, 32);
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;

            // FormIstatistik
            ClientSize = new Size(830, 592);
            Controls.Add(btnKapat);
            Controls.Add(grpDosya);
            Controls.Add(chartSkorlar);
            Controls.Add(dgvSkorlar);
            Controls.Add(btnTumSkorlar);
            Controls.Add(btnBenimSkorlar);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormIstatistik";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kampüs Güvenlik - İstatistikler, Grafik ve Dosya İşlemleri";

            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartSkorlar).EndInit();
            grpDosya.ResumeLayout(false);
            grpDosya.PerformLayout();
            ResumeLayout(false);
        }
    }
}
