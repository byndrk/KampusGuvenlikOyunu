# Kampüs Güvenlik Kontrol Oyunu

Üniversite kampüs kapısında görev yapan bir güvenlik görevlisinin, giren kişilerin öğrenci kartlarını kontrol ettiği **metin tabanlı** C# Windows Forms (.NET 8) oyunudur.

## Proje Özellikleri
- **Kullanıcı Kayıt ve Giriş Sistemi:** Yeni görevli kaydı oluşturma ve kullanıcı adı/şifre ile giriş yapma (SQLite).
- **2 Farklı Seviye ve Puan Sistemi:**
  - **Seviye 1 (Kart Kontrolü):** Öğrenci kartı olanlar geçirilir, kartı olmayanlar reddedilir.
  - **Seviye 2 (Sahte Kart Kontrolü):** Karttaki ad-soyad uyumluluğu, son geçerlilik tarihi ve üniversite adı kontrol edilerek sahte/süresi geçmiş kartlar tespit edilir.
  - **Puanlama:** Doğru karar `+10` puan, yanlış karar `-5` puan.
- **SQLite Veritabanı:** `kampus_guvenlik.db` dosyası uygulama ilk açıldığında otomatik olarak oluşturulur (`Kullanicilar` ve `OyunSkorlari` tabloları).
- **5 Farklı Form ve Formlar Arası Veri Alışverişi:**
  1. `FormGiris`: Giriş ekranı (Kayıt formundan yeni kullanıcı adını alır, Ana Menüye kullanıcı bilgilerini gönderir).
  2. `FormKayit`: Yeni görevli kayıt ekranı.
  3. `FormAnaMenu`: Menü çubuğu (`MenuStrip`), seviye seçimi ve oyun sonu özeti.
  4. `FormOyun`: Metin tabanlı kapı güvenlik kontrol ekranı.
  5. `FormIstatistik`: Skor tablosu (`DataGridView`), puan sütun grafiği (`Chart`) ve dosyalama işlemleri.
- **Menü Kullanımı:** Ana menüde `MenuStrip` ile Oyun, İstatistikler ve Yardım menüleri.
- **Grafik (Chart) Kullanımı:** `WinForms.DataVisualization` ile oyunlara göre puan gelişim grafiği.
- **Dosyalama İşlemleri:** Vardiya raporunu `.txt` dosyasına kaydetme, dosyadan rapor okuma ve otomatik `vardiya_gunlugu.txt` kaydı.

## Çalıştırma (Windows / Visual Studio)
1. `KampusGuvenlikOyunu.sln` dosyasını **Visual Studio 2022** ile açın.
2. NuGet paketlerinin geri yüklenmesini bekleyin (`Microsoft.Data.Sqlite`, `WinForms.DataVisualization`).
3. **Start (F5)** ile çalıştırın.
4. Hazır demo hesap: Kullanıcı adı `admin`, şifre `1234` (veya "Kayıt Ol" ile yeni hesap oluşturabilirsiniz).
