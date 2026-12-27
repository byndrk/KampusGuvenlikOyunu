namespace KampusGuvenlikOyunu
{
    partial class FormOyun
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlUstBilgi;
        private Label lblSeviye;
        private Label lblSira;
        private Label lblPuan;
        private Label lblDogruYanlis;
        private Label lblTarih;
        private Label lblKural;

        private GroupBox grpKisi;
        private Label lblKisiAd;
        private Label lblKisiBolum;
        private Label lblKisiMesaj;

        private GroupBox grpKart;
        private Label lblKartDurum;
        private Label lblKartUniversite;
        private Label lblKartAd;
        private Label lblKartNo;
        private Label lblKartTarih;

        private Button btnGecir;
        private Button btnReddet;
        private Button btnSonraki;
        private Label lblSonuc;
        private Button btnAnaMenu;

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
            pnlUstBilgi = new Panel();
            lblSeviye = new Label();
            lblSira = new Label();
            lblPuan = new Label();
            lblDogruYanlis = new Label();
            lblTarih = new Label();
            lblKural = new Label();

            grpKisi = new GroupBox();
            lblKisiAd = new Label();
            lblKisiBolum = new Label();
            lblKisiMesaj = new Label();

            grpKart = new GroupBox();
            lblKartDurum = new Label();
            lblKartUniversite = new Label();
            lblKartAd = new Label();
            lblKartNo = new Label();
            lblKartTarih = new Label();

            btnGecir = new Button();
            btnReddet = new Button();
            btnSonraki = new Button();
            lblSonuc = new Label();
            btnAnaMenu = new Button();

            pnlUstBilgi.SuspendLayout();
            grpKisi.SuspendLayout();
            grpKart.SuspendLayout();
            SuspendLayout();

            // pnlUstBilgi
            pnlUstBilgi.BackColor = Color.WhiteSmoke;
            pnlUstBilgi.BorderStyle = BorderStyle.FixedSingle;
            pnlUstBilgi.Controls.Add(lblTarih);
            pnlUstBilgi.Controls.Add(lblDogruYanlis);
            pnlUstBilgi.Controls.Add(lblPuan);
            pnlUstBilgi.Controls.Add(lblSira);
            pnlUstBilgi.Controls.Add(lblSeviye);
            pnlUstBilgi.Location = new Point(20, 15);
            pnlUstBilgi.Name = "pnlUstBilgi";
            pnlUstBilgi.Size = new Size(700, 44);

            // lblSeviye
            lblSeviye.AutoSize = true;
            lblSeviye.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSeviye.Location = new Point(12, 12);
            lblSeviye.Text = "Seviye: 1";

            // lblSira
            lblSira.AutoSize = true;
            lblSira.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSira.Location = new Point(115, 12);
            lblSira.Text = "Kişi: 1 / 8";

            // lblPuan
            lblPuan.AutoSize = true;
            lblPuan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPuan.ForeColor = Color.DarkBlue;
            lblPuan.Location = new Point(235, 12);
            lblPuan.Text = "Puan: 0";

            // lblDogruYanlis
            lblDogruYanlis.AutoSize = true;
            lblDogruYanlis.Font = new Font("Segoe UI", 10F);
            lblDogruYanlis.Location = new Point(350, 12);
            lblDogruYanlis.Text = "Doğru: 0 | Yanlış: 0";

            // lblTarih
            lblTarih.AutoSize = true;
            lblTarih.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTarih.ForeColor = Color.DarkSlateGray;
            lblTarih.Location = new Point(535, 12);
            lblTarih.Text = "Tarih: 27.12.2026";

            // lblKural
            lblKural.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblKural.ForeColor = Color.DarkRed;
            lblKural.Location = new Point(20, 68);
            lblKural.Size = new Size(700, 26);
            lblKural.Text = "Kural:";

            // grpKisi (Sol Kutu: Kapidaki Kisi)
            grpKisi.Controls.Add(lblKisiMesaj);
            grpKisi.Controls.Add(lblKisiBolum);
            grpKisi.Controls.Add(lblKisiAd);
            grpKisi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpKisi.Location = new Point(20, 102);
            grpKisi.Name = "grpKisi";
            grpKisi.Size = new Size(340, 220);
            grpKisi.Text = "Kapıdaki Kişi (Beyan)";

            lblKisiAd.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblKisiAd.Location = new Point(15, 36);
            lblKisiAd.Size = new Size(310, 30);
            lblKisiAd.Text = "Ad Soyad: -";

            lblKisiBolum.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblKisiBolum.Location = new Point(15, 76);
            lblKisiBolum.Size = new Size(310, 30);
            lblKisiBolum.Text = "Bölüm: -";

            lblKisiMesaj.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblKisiMesaj.ForeColor = Color.DimGray;
            lblKisiMesaj.Location = new Point(15, 120);
            lblKisiMesaj.Size = new Size(310, 82);
            lblKisiMesaj.Text = "Söylediği: -";

            // grpKart (Sag Kutu: Ogrenci Karti)
            grpKart.Controls.Add(lblKartTarih);
            grpKart.Controls.Add(lblKartNo);
            grpKart.Controls.Add(lblKartAd);
            grpKart.Controls.Add(lblKartUniversite);
            grpKart.Controls.Add(lblKartDurum);
            grpKart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpKart.Location = new Point(380, 102);
            grpKart.Name = "grpKart";
            grpKart.Size = new Size(340, 220);
            grpKart.Text = "Öğrenci Kartı Bilgileri";

            lblKartDurum.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKartDurum.Location = new Point(15, 30);
            lblKartDurum.Size = new Size(310, 28);
            lblKartDurum.Text = "Durum: -";

            lblKartUniversite.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblKartUniversite.Location = new Point(15, 66);
            lblKartUniversite.Size = new Size(310, 28);
            lblKartUniversite.Text = "Üniversite: -";

            lblKartAd.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblKartAd.Location = new Point(15, 102);
            lblKartAd.Size = new Size(310, 28);
            lblKartAd.Text = "Karttaki İsim: -";

            lblKartNo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblKartNo.Location = new Point(15, 138);
            lblKartNo.Size = new Size(310, 28);
            lblKartNo.Text = "Öğrenci No: -";

            lblKartTarih.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblKartTarih.Location = new Point(15, 174);
            lblKartTarih.Size = new Size(310, 28);
            lblKartTarih.Text = "Son Geçerlilik: -";

            // btnGecir
            btnGecir.BackColor = Color.LightGreen;
            btnGecir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGecir.Location = new Point(20, 340);
            btnGecir.Name = "btnGecir";
            btnGecir.Size = new Size(220, 48);
            btnGecir.Text = "GEÇİR (İzin Ver)";
            btnGecir.UseVisualStyleBackColor = false;
            btnGecir.Click += btnGecir_Click;

            // btnReddet
            btnReddet.BackColor = Color.LightCoral;
            btnReddet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReddet.Location = new Point(260, 340);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(220, 48);
            btnReddet.Text = "REDDET (Geçiş Yasak)";
            btnReddet.UseVisualStyleBackColor = false;
            btnReddet.Click += btnReddet_Click;

            // btnSonraki
            btnSonraki.Enabled = false;
            btnSonraki.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSonraki.Location = new Point(500, 340);
            btnSonraki.Name = "btnSonraki";
            btnSonraki.Size = new Size(220, 48);
            btnSonraki.Text = "Sonraki Kişi ->";
            btnSonraki.UseVisualStyleBackColor = true;
            btnSonraki.Click += btnSonraki_Click;

            // lblSonuc
            lblSonuc.BorderStyle = BorderStyle.FixedSingle;
            lblSonuc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSonuc.Location = new Point(20, 404);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Padding = new Padding(8);
            lblSonuc.Size = new Size(700, 56);
            lblSonuc.Text = "Karar bekleniyor...";
            lblSonuc.TextAlign = ContentAlignment.MiddleLeft;

            // btnAnaMenu
            btnAnaMenu.Font = new Font("Segoe UI", 9.5F);
            btnAnaMenu.Location = new Point(570, 470);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(150, 30);
            btnAnaMenu.Text = "Ana Menüye Dön";
            btnAnaMenu.UseVisualStyleBackColor = true;
            btnAnaMenu.Click += btnAnaMenu_Click;

            // FormOyun
            ClientSize = new Size(740, 512);
            Controls.Add(btnAnaMenu);
            Controls.Add(lblSonuc);
            Controls.Add(btnSonraki);
            Controls.Add(btnReddet);
            Controls.Add(btnGecir);
            Controls.Add(grpKart);
            Controls.Add(grpKisi);
            Controls.Add(lblKural);
            Controls.Add(pnlUstBilgi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormOyun";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kampüs Güvenlik - Kapı Kontrol Ekranı";
            pnlUstBilgi.ResumeLayout(false);
            pnlUstBilgi.PerformLayout();
            grpKisi.ResumeLayout(false);
            grpKart.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
