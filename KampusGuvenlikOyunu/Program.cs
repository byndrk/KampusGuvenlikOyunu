namespace KampusGuvenlikOyunu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Program acilirken SQLite veritabanini ve tablolari hazirla
            Veritabani.TablolariOlustur();

            // Giris formu ile uygulamayi baslat
            Application.Run(new FormGiris());
        }
    }
}
