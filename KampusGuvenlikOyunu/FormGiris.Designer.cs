namespace KampusGuvenlikOyunu
{
    partial class FormGiris
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button btnKayit;
        private Label lblDemoBilgi;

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
            lblBaslik = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            btnKayit = new Button();
            lblDemoBilgi = new Label();
            SuspendLayout();

            // lblBaslik
            lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBaslik.Location = new Point(25, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(340, 32);
            lblBaslik.Text = "KAMPÜS GÜVENLİK GİRİŞİ";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

            // lblKullaniciAdi
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 10F);
            lblKullaniciAdi.Location = new Point(40, 72);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Text = "Kullanıcı Adı:";

            // txtKullaniciAdi
            txtKullaniciAdi.Font = new Font("Segoe UI", 10F);
            txtKullaniciAdi.Location = new Point(40, 96);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(310, 27);

            // lblSifre
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 10F);
            lblSifre.Location = new Point(40, 134);
            lblSifre.Name = "lblSifre";
            lblSifre.Text = "Şifre:";

            // txtSifre
            txtSifre.Font = new Font("Segoe UI", 10F);
            txtSifre.Location = new Point(40, 158);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(310, 27);
            txtSifre.UseSystemPasswordChar = true;

            // btnGiris
            btnGiris.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGiris.Location = new Point(40, 202);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(148, 36);
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;

            // btnKayit
            btnKayit.Font = new Font("Segoe UI", 10F);
            btnKayit.Location = new Point(202, 202);
            btnKayit.Name = "btnKayit";
            btnKayit.Size = new Size(148, 36);
            btnKayit.Text = "Kayıt Ol";
            btnKayit.UseVisualStyleBackColor = true;
            btnKayit.Click += btnKayit_Click;

            // lblDemoBilgi
            lblDemoBilgi.ForeColor = Color.DimGray;
            lblDemoBilgi.Location = new Point(40, 250);
            lblDemoBilgi.Name = "lblDemoBilgi";
            lblDemoBilgi.Size = new Size(310, 25);
            lblDemoBilgi.Text = "Hazır Demo Hesap -> Kullanıcı: admin  |  Şifre: 1234";
            lblDemoBilgi.TextAlign = ContentAlignment.MiddleCenter;

            // FormGiris
            AcceptButton = btnGiris;
            ClientSize = new Size(390, 290);
            Controls.Add(lblBaslik);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblSifre);
            Controls.Add(txtSifre);
            Controls.Add(btnGiris);
            Controls.Add(btnKayit);
            Controls.Add(lblDemoBilgi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kampüs Güvenlik - Giriş";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
