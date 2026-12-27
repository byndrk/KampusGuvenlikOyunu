namespace KampusGuvenlikOyunu
{
    // Kapiya gelen kisinin ve ogrenci kartinin metin bilgilerini tutan sade sinif
    public class Ziyaretci
    {
        public const string BizimUniversite = "Anadolu Teknoloji Üniversitesi";
        public static readonly DateTime BugununTarihi = new DateTime(2026, 12, 27);

        // Kapidaki kisinin soyledigi bilgiler
        public string SoyledigiAdSoyad { get; set; }
        public string Bolum { get; set; }
        public string Mesaj { get; set; }

        // Ogrenci karti bilgileri
        public bool KartiVarMi { get; set; }
        public string KarttakiAdSoyad { get; set; }
        public string OgrenciNo { get; set; }
        public string UniversiteAdi { get; set; }
        public DateTime SonGecerlilikTarihi { get; set; }

        // Oyunun bekledigi dogru karar ve sebebi
        public bool GecebilirMi { get; set; }
        public string Aciklama { get; set; }

        private static readonly Random Rastgele = new Random();

        private static readonly string[] Isimler =
        {
            "Ahmet", "Mehmet", "Ayşe", "Fatma", "Ali", "Zeynep",
            "Emre", "Elif", "Can", "Selin", "Burak", "Merve", "Kerem", "Deniz"
        };

        private static readonly string[] Soyisimler =
        {
            "Yılmaz", "Kaya", "Demir", "Çelik", "Şahin", "Yıldız",
            "Aydın", "Öztürk", "Arslan", "Doğan", "Koç", "Kurt"
        };

        private static readonly string[] Bolumler =
        {
            "Bilgisayar Mühendisliği",
            "Yazılım Mühendisliği",
            "Endüstri Mühendisliği",
            "İşletme",
            "Hukuk",
            "Mimarlık",
            "Psikoloji"
        };

        private static readonly string[] SahteUniversiteler =
        {
            "Marmara Teknik Koleji",
            "Bilinmeyen Üniversite",
            "Anadolu Ticaret Lisesi",
            "Özel Kampüs Akademisi"
        };

        // Seviyeye gore rastgele bir ziyaretci uretir
        public static Ziyaretci Uret(int seviye)
        {
            string ad = Isimler[Rastgele.Next(Isimler.Length)];
            string soyad = Soyisimler[Rastgele.Next(Soyisimler.Length)];
            string tamAd = ad + " " + soyad;
            string bolum = Bolumler[Rastgele.Next(Bolumler.Length)];
            string ogrenciNo = "202" + Rastgele.Next(2, 7) + Rastgele.Next(1000, 9999);

            Ziyaretci kisi = new Ziyaretci();
            kisi.SoyledigiAdSoyad = tamAd;
            kisi.Bolum = bolum;
            kisi.OgrenciNo = ogrenciNo;

            if (seviye == 1)
            {
                // SEVIYE 1: Sadece karti var mi yok mu kontrol edilir
                bool kartVar = Rastgele.Next(2) == 0;
                kisi.KartiVarMi = kartVar;

                if (kartVar)
                {
                    kisi.Mesaj = "Merhaba, öğrenci kartım burada. Derse yetişmem gerekiyor.";
                    kisi.KarttakiAdSoyad = tamAd;
                    kisi.UniversiteAdi = BizimUniversite;
                    kisi.SonGecerlilikTarihi = new DateTime(2027, 6, 30);
                    kisi.GecebilirMi = true;
                    kisi.Aciklama = "Geçerli öğrenci kartı var, kampüse girebilir.";
                }
                else
                {
                    string[] bahane =
                    {
                        "Kartımı evde unutmuşum, sadece 5 dakika girip çıkacağım.",
                        "Öğrenciyim ama kartım yanımda değil, geçebilir miyim?",
                        "Arkadaşımı ziyarete geldim, kartım yok."
                    };
                    kisi.Mesaj = bahane[Rastgele.Next(bahane.Length)];
                    kisi.KarttakiAdSoyad = "-";
                    kisi.UniversiteAdi = "-";
                    kisi.SonGecerlilikTarihi = DateTime.MinValue;
                    kisi.GecebilirMi = false;
                    kisi.Aciklama = "Öğrenci kartı yok, geçişe izin verilmez.";
                }
            }
            else
            {
                // SEVIYE 2: Herkeste kart var, ama sahtelik / uyumluluk kontrol edilir
                kisi.KartiVarMi = true;
                kisi.Mesaj = "Buyurun kartım, kontrol edebilirsiniz.";

                // %45 gercek kart, %55 sahte/gecersiz kart
                int durum = Rastgele.Next(100);

                if (durum < 45)
                {
                    // Gercek ve gecerli kart
                    kisi.KarttakiAdSoyad = tamAd;
                    kisi.UniversiteAdi = BizimUniversite;
                    kisi.SonGecerlilikTarihi = new DateTime(Rastgele.Next(2027, 2029), 6, 30);
                    kisi.GecebilirMi = true;
                    kisi.Aciklama = "İsim uyumlu, tarih geçerli ve üniversite doğru. Geçebilir.";
                }
                else
                {
                    // Sahte / gecersiz kart (3 farkli hata turunden biri)
                    int hataTuru = Rastgele.Next(3);
                    kisi.GecebilirMi = false;

                    if (hataTuru == 0)
                    {
                        // Hata 1: Isim uyusmazligi
                        string farkliSoyad = Soyisimler[Rastgele.Next(Soyisimler.Length)];
                        while (farkliSoyad == soyad)
                        {
                            farkliSoyad = Soyisimler[Rastgele.Next(Soyisimler.Length)];
                        }

                        kisi.KarttakiAdSoyad = ad + " " + farkliSoyad;
                        kisi.UniversiteAdi = BizimUniversite;
                        kisi.SonGecerlilikTarihi = new DateTime(2027, 6, 30);
                        kisi.Aciklama = $"SAHTE/BAŞKASININ KARTI! Kişi '{tamAd}' dedi ama kartta '{kisi.KarttakiAdSoyad}' yazıyor.";
                    }
                    else if (hataTuru == 1)
                    {
                        // Hata 2: Son gecerlilik tarihi gecmis
                        int eskiYil = Rastgele.Next(2022, 2026);
                        kisi.KarttakiAdSoyad = tamAd;
                        kisi.UniversiteAdi = BizimUniversite;
                        kisi.SonGecerlilikTarihi = new DateTime(eskiYil, 6, 30);
                        kisi.Aciklama = $"SÜRESİ GEÇMİŞ KART! Son geçerlilik tarihi {kisi.SonGecerlilikTarihi:dd.MM.yyyy} (bugün {BugununTarihi:dd.MM.yyyy}).";
                    }
                    else
                    {
                        // Hata 3: Yanlis / sahte universite adi
                        kisi.KarttakiAdSoyad = tamAd;
                        kisi.UniversiteAdi = SahteUniversiteler[Rastgele.Next(SahteUniversiteler.Length)];
                        kisi.SonGecerlilikTarihi = new DateTime(2027, 6, 30);
                        kisi.Aciklama = $"SAHTE KART! Üniversite adı '{kisi.UniversiteAdi}' yazıyor, bizim üniversitemiz değil.";
                    }
                }
            }

            return kisi;
        }
    }
}
