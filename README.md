# Kafe & İşletme Otomasyon Sistemi

C# (`.NET Framework`), Windows Forms ve SQL Server (`T-SQL`) kullanılarak geliştirilmiş masaüstü satış, kasa kapanışı, stok ve analiz uygulamasıdır.

## Öne Çıkan Özellikler
- **Oturum ve Yetkilendirme:** Kullanıcı oturumu (`UserSession`) ve rol bazlı erişim kontrolü (`RolID`).
- **Ana Menü (`FrmAnaMenu`):** Aktif kullanıcı/rol bilgisi, günlük ciro, kritik stok uyarısı ve kasa durumu.
- **Satış ve Satış Geçmişi (`FrmSatisGecmisi`):** Satış kaydı, satış iptali, nakit/kart takibi ve geçmiş satış sorgulama.
- **Kasa Kapanışı ve Raporlar (`FrmGecmisKasaRaporlari`):** Gün sonu kapanış (Z-raporu), gider ve nakit/kart açık takibi ile PDF çıktısı.
- **Stok, Zayi ve Personel Yönetimi:** Kritik stok izleme, zayi işlemleri ve personel satış performansı.
- **Analiz Modülü (`FrmAnaliz`):** 3 sekmeli (*Genel Ciro & Zaman Grafikleri*, *Ürün & Stok Analizi*, *Personel & Sipariş Özeti*) ve `Chart` tabanlı görselleştirme.

## Kullanılan Teknolojiler
- **Dil & Çerçeve:** C#, .NET Framework, Windows Forms
- **Veritabanı:** Microsoft SQL Server (`T-SQL`), merkezi `VeriTabani` erişim katmanı
- **Grafik & Görselleştirme:** `System.Windows.Forms.DataVisualization.Charting` (`Chart`)

## Kurulum ve Çalıştırma
1. SQL Server üzerinde veritabanını ve tabloları oluşturun.
2. Bağlantı cümlesini (`VeriTabani` / yapılandırma) kendi SQL Server bilgilerinize göre güncelleyin.
3. Projede `System.Windows.Forms.DataVisualization` referansının ekli olduğunu doğrulayın.
4. Çözümü derleyip (`Build`) çalıştırın (`F5`).
