namespace KampusGuvenlikOyunu
{
    partial class FormAnaMenu
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem oyunToolStripMenuItem;
        private ToolStripMenuItem seviye1ToolStripMenuItem;
        private ToolStripMenuItem seviye2ToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem oturumuKapatToolStripMenuItem;
        private ToolStripMenuItem cikisToolStripMenuItem;
        private ToolStripMenuItem istatistiklerToolStripMenuItem;
        private ToolStripMenuItem skorGrafikToolStripMenuItem;
        private ToolStripMenuItem yardimToolStripMenuItem;
        private ToolStripMenuItem nasilOynanirToolStripMenuItem;
        private ToolStripMenuItem hakkindaToolStripMenuItem;

        private Label lblHosgeldin;
        private GroupBox grpGorev;
        private Label lblGorevMetni;
        private Label lblSonOyun;
        private Button btnSeviye1;
        private Button btnSeviye2;
        private Button btnIstatistik;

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
            menuStrip1 = new MenuStrip();
            oyunToolStripMenuItem = new ToolStripMenuItem();
            seviye1ToolStripMenuItem = new ToolStripMenuItem();
            seviye2ToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            oturumuKapatToolStripMenuItem = new ToolStripMenuItem();
            cikisToolStripMenuItem = new ToolStripMenuItem();
            istatistiklerToolStripMenuItem = new ToolStripMenuItem();
            skorGrafikToolStripMenuItem = new ToolStripMenuItem();
            yardimToolStripMenuItem = new ToolStripMenuItem();
            nasilOynanirToolStripMenuItem = new ToolStripMenuItem();
            hakkindaToolStripMenuItem = new ToolStripMenuItem();

            lblHosgeldin = new Label();
            grpGorev = new GroupBox();
            lblGorevMetni = new Label();
            lblSonOyun = new Label();
            btnSeviye1 = new Button();
            btnSeviye2 = new Button();
            btnIstatistik = new Button();

            menuStrip1.SuspendLayout();
            grpGorev.SuspendLayout();
            SuspendLayout();

            // MenuStrip
            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                oyunToolStripMenuItem,
                istatistiklerToolStripMenuItem,
                yardimToolStripMenuItem
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(600, 24);

            // Oyun menusu
            oyunToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                seviye1ToolStripMenuItem,
                seviye2ToolStripMenuItem,
                toolStripSeparator1,
                oturumuKapatToolStripMenuItem,
                cikisToolStripMenuItem
            });
            oyunToolStripMenuItem.Text = "Oyun";

            seviye1ToolStripMenuItem.Text = "Seviye 1 - Kart Kontrolü";
            seviye1ToolStripMenuItem.Click += btnSeviye1_Click;

            seviye2ToolStripMenuItem.Text = "Seviye 2 - Sahte Kart Kontrolü";
            seviye2ToolStripMenuItem.Click += btnSeviye2_Click;

            oturumuKapatToolStripMenuItem.Text = "Oturumu Kapat";
            oturumuKapatToolStripMenuItem.Click += oturumuKapatToolStripMenuItem_Click;

            cikisToolStripMenuItem.Text = "Çıkış";
            cikisToolStripMenuItem.Click += cikisToolStripMenuItem_Click;

            // Istatistikler menusu
            istatistiklerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                skorGrafikToolStripMenuItem
            });
            istatistiklerToolStripMenuItem.Text = "İstatistikler";

            skorGrafikToolStripMenuItem.Text = "Skorlar, Grafik ve Dosya Raporu";
            skorGrafikToolStripMenuItem.Click += btnIstatistik_Click;

            // Yardim menusu
            yardimToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                nasilOynanirToolStripMenuItem,
                hakkindaToolStripMenuItem
            });
            yardimToolStripMenuItem.Text = "Yardım";

            nasilOynanirToolStripMenuItem.Text = "Nasıl Oynanır?";
            nasilOynanirToolStripMenuItem.Click += nasilOynanirToolStripMenuItem_Click;

            hakkindaToolStripMenuItem.Text = "Hakkında";
            hakkindaToolStripMenuItem.Click += hakkindaToolStripMenuItem_Click;

            // lblHosgeldin
            lblHosgeldin.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHosgeldin.Location = new Point(25, 42);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new Size(550, 30);
            lblHosgeldin.Text = "Hoş geldiniz, Görevli!";

            // grpGorev
            grpGorev.Controls.Add(lblGorevMetni);
            grpGorev.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpGorev.Location = new Point(25, 82);
            grpGorev.Name = "grpGorev";
            grpGorev.Size = new Size(550, 140);
            grpGorev.Text = "Üniversite Kampüs Güvenlik Görevi";

            // lblGorevMetni
            lblGorevMetni.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblGorevMetni.Location = new Point(15, 28);
            lblGorevMetni.Name = "lblGorevMetni";
            lblGorevMetni.Size = new Size(520, 100);
            lblGorevMetni.Text =
                "Anadolu Teknoloji Üniversitesi ana kapısında güvenlik görevlisisiniz.\n\n" +
                "• Seviye 1: Sadece öğrenci kartı olanlar geçebilir, kartı olmayanlar reddedilir.\n" +
                "• Seviye 2: Kartın gerçekliği kontrol edilir (İsim uyumu, geçerlilik tarihi, üniversite adı).\n" +
                "• Doğru karar: +10 Puan   |   Yanlış karar: -5 Puan";

            // lblSonOyun
            lblSonOyun.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblSonOyun.ForeColor = Color.DarkBlue;
            lblSonOyun.Location = new Point(25, 232);
            lblSonOyun.Name = "lblSonOyun";
            lblSonOyun.Size = new Size(550, 24);
            lblSonOyun.Text = "Son Vardiya Özeti: Henüz bu oturumda vardiya tamamlanmadı.";

            // btnSeviye1
            btnSeviye1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSeviye1.Location = new Point(25, 268);
            btnSeviye1.Name = "btnSeviye1";
            btnSeviye1.Size = new Size(265, 50);
            btnSeviye1.Text = "Seviye 1 Başlat\n(Kart Var / Yok)";
            btnSeviye1.UseVisualStyleBackColor = true;
            btnSeviye1.Click += btnSeviye1_Click;

            // btnSeviye2
            btnSeviye2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSeviye2.Location = new Point(310, 268);
            btnSeviye2.Name = "btnSeviye2";
            btnSeviye2.Size = new Size(265, 50);
            btnSeviye2.Text = "Seviye 2 Başlat\n(Sahte Kart Kontrolü)";
            btnSeviye2.UseVisualStyleBackColor = true;
            btnSeviye2.Click += btnSeviye2_Click;

            // btnIstatistik
            btnIstatistik.Font = new Font("Segoe UI", 10F);
            btnIstatistik.Location = new Point(25, 332);
            btnIstatistik.Name = "btnIstatistik";
            btnIstatistik.Size = new Size(550, 42);
            btnIstatistik.Text = "İstatistikler, Puan Grafiği ve Vardiya Raporları (Dosya İşlemleri)";
            btnIstatistik.UseVisualStyleBackColor = true;
            btnIstatistik.Click += btnIstatistik_Click;

            // FormAnaMenu
            ClientSize = new Size(600, 395);
            Controls.Add(btnIstatistik);
            Controls.Add(btnSeviye2);
            Controls.Add(btnSeviye1);
            Controls.Add(lblSonOyun);
            Controls.Add(grpGorev);
            Controls.Add(lblHosgeldin);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "FormAnaMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kampüs Güvenlik - Ana Menü";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpGorev.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
