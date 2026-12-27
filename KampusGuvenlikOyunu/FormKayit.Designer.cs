namespace KampusGuvenlikOyunu
{
    partial class FormKayit
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblBaslik;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Label lblSifreTekrar;
        private TextBox txtSifreTekrar;
        private Button btnKaydet;
        private Button btnIptal;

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
            lblAdSoyad = new Label();
            txtAdSoyad = new TextBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            lblSifreTekrar = new Label();
            txtSifreTekrar = new TextBox();
            btnKaydet = new Button();
            btnIptal = new Button();
            SuspendLayout();

            // lblBaslik
            lblBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBaslik.Location = new Point(25, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(340, 28);
            lblBaslik.Text = "YENİ GÖREVLİ KAYDI";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

            // lblAdSoyad
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Font = new Font("Segoe UI", 10F);
            lblAdSoyad.Location = new Point(40, 60);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Text = "Ad Soyad:";

            // txtAdSoyad
            txtAdSoyad.Font = new Font("Segoe UI", 10F);
            txtAdSoyad.Location = new Point(40, 82);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(310, 27);

            // lblKullaniciAdi
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 10F);
            lblKullaniciAdi.Location = new Point(40, 118);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Text = "Kullanıcı Adı:";

            // txtKullaniciAdi
            txtKullaniciAdi.Font = new Font("Segoe UI", 10F);
            txtKullaniciAdi.Location = new Point(40, 140);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(310, 27);

            // lblSifre
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 10F);
            lblSifre.Location = new Point(40, 176);
            lblSifre.Name = "lblSifre";
            lblSifre.Text = "Şifre:";

            // txtSifre
            txtSifre.Font = new Font("Segoe UI", 10F);
            txtSifre.Location = new Point(40, 198);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(310, 27);
            txtSifre.UseSystemPasswordChar = true;

            // lblSifreTekrar
            lblSifreTekrar.AutoSize = true;
            lblSifreTekrar.Font = new Font("Segoe UI", 10F);
            lblSifreTekrar.Location = new Point(40, 234);
            lblSifreTekrar.Name = "lblSifreTekrar";
            lblSifreTekrar.Text = "Şifre Tekrar:";

            // txtSifreTekrar
            txtSifreTekrar.Font = new Font("Segoe UI", 10F);
            txtSifreTekrar.Location = new Point(40, 256);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(310, 27);
            txtSifreTekrar.UseSystemPasswordChar = true;

            // btnKaydet
            btnKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKaydet.Location = new Point(40, 300);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(150, 36);
            btnKaydet.Text = "Kaydı Tamamla";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;

            // btnIptal
            btnIptal.Font = new Font("Segoe UI", 10F);
            btnIptal.Location = new Point(200, 300);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(150, 36);
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;

            // FormKayit
            AcceptButton = btnKaydet;
            ClientSize = new Size(390, 355);
            Controls.Add(lblBaslik);
            Controls.Add(lblAdSoyad);
            Controls.Add(txtAdSoyad);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblSifre);
            Controls.Add(txtSifre);
            Controls.Add(lblSifreTekrar);
            Controls.Add(txtSifreTekrar);
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormKayit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kampüs Güvenlik - Kayıt Ol";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
