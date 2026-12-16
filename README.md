<h1 align="center">☕ Kafe Otomasyonu</h1>

<p align="center">
  <b>Bir kafenin kasa satışlarını, gün sonu Z-raporunu, stok ve zayi takibini, personelini ve satış analizlerini yöneten masaüstü uygulaması.</b>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-.NET_Framework_4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white&labelColor=2b3137" alt=".NET Framework 4.7.2">
  <img src="https://img.shields.io/badge/UI-Windows_Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white&labelColor=2b3137" alt="Windows Forms">
  <img src="https://img.shields.io/badge/DB-SQL_Server_Express-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white&labelColor=2b3137" alt="SQL Server">
  <img src="https://img.shields.io/badge/Grafik-MS_Chart-F2C811?style=for-the-badge&logo=databricks&logoColor=white&labelColor=2b3137" alt="MS Chart">
</p>

<p align="center">
  <img src="docs/images/02-ana-menu.jpg" alt="Ana menü" width="800">
  <br>
  <sub>Ana menü: günlük ciro, kritik stok uyarısı, kasa kapanış durumu ve tüm modüller tek ekranda.</sub>
</p>

---

## Bu proje ne yapar?

Bir kafede gün boyunca onlarca küçük satış yapılır: biri nakit öder, biri kartla. Tatlılar ve paketli ürünler stoktan düşer, bazı ürünler zayi olur. Akşam kasa sayılır ve sistemdeki ciroyla tutup tutmadığına bakılır.

**Kafe Otomasyonu** bu günlük akışı uçtan uca yönetir:

- **Hızlı kasa girişi:** Personel adını seçer, 4 haneli şifresini dokunmatik tuş takımıyla girer.
- **Dokunmatik satış ekranı:** Kategori → ürün → adet ile sepet oluşturma, nakit veya kredi kartı ile ödeme, para üstü hesabı.
- **Gün sonu Z-raporu:** Sistem cirosu ile fiziki kasa sayımı ve POS raporu karşılaştırılır, nakit ve kart farkları bulunur. Rapor PDF olarak kaydedilebilir.
- **Stok ve zayi:** Satılan ürünler stoktan otomatik düşer. Kritik stoklar kırmızıyla işaretlenir. Zayi kayıtları açıklamasıyla saklanır.
- **Satış iptali:** Tek ürün ya da tüm fiş, zorunlu iptal nedeniyle iptal edilir. Gerekirse stok geri eklenir.
- **Personel ve rol yönetimi:** Admin ve Personel rolleri, personel bazlı satış performansı.
- **Analiz:** Ciro, en çok satanlar, kategori dağılımı ve kritik stok grafikleri.

---

## Özellikler

| Modül | Form | Ne işe yarar |
|---|---|---|
| 🔐 **Giriş** | `FrmGiris` | Aktif personel listesi ve 4 haneli şifre ile hızlı kasa girişi. Oturum bilgisi `UserSession` içinde tutulur. |
| 🏠 **Ana Menü** | `FrmAnaMenu` | Aktif kullanıcı ve rolü, günlük ciro, kritik stok paneli, kasa kapanış durumu. Tüm modüllere geçiş. |
| 🛒 **Kasa / Satış** | `FrmSatis` | 14 kategori butonu, ürün butonları, 1–14 adet seçimi, sepet, para üstü, nakit / kredi kartı ödeme. |
| 🧾 **Kasa Kapanışı (Z-Raporu)** | `FrmKasaKapanis` | Devir float, giderler, kasa sayımı ve POS toplamıyla mutabakat. Nakit ve kart farkı hesabı. |
| 📄 **Geçmiş Kasa Raporları** | `FrmGecmisKasaRaporlari` | Tarih aralığına göre geçmiş Z-raporları. Seçilen rapor önizlenir ve PDF olarak kaydedilir. |
| 📦 **Stok – Ürün Yönetimi** | `FrmStokYonetimi` | Stok ekle / azalt / zayi düş, kritik stok vurgusu, tarih aralığına göre zayi geçmişi. |
| 📜 **Satış Geçmişi** | `FrmSatisGecmisi` | Tarih aralığında satılan ürünlerin özeti, nakit ve kredi kartı toplamları. |
| 🧑‍💼 **Personel Yönetimi** | `FrmPersonelYonetimi` | Personel ekleme, pasife alma, seçilen gün için toplam satış ve tatlı satışı. |
| ❌ **Satış İptal** | `FrmSatisIptal` | Fişleri tarihe göre listeleme, tek ürün ya da tüm satış iptali (nedeni zorunlu). |
| 📊 **Analiz** | `FrmAnaliz` | 3 sekmeli grafik ekranı: Genel Ciro & Zaman, Ürün & Stok, Personel & Sipariş özeti. |

### Roller

| Rol | Yetki |
|---|---|
| **Admin** | Tüm modüller. |
| **Personel** (kasa) | Satış, kapanış, stok, satış geçmişi, iptal ve analiz. **Personel Yönetimi** ve **Geçmiş Kasa Raporları (PDF)** kapalıdır. |

---

## Ekran Görüntüleri

### 🔐 Hızlı Kasa Girişi
<p align="center"><img src="docs/images/01-giris.jpg" alt="Giriş" width="450"></p>

Listeden personel seçilir ve 4 haneli şifre ekrandaki tuş takımıyla girilir. Listede yalnızca **aktif** personeller görünür. Pasife alınan personel giriş yapamaz.

### 🏠 Ana Menü
<p align="center"><img src="docs/images/02-ana-menu.jpg" alt="Ana menü" width="800"></p>

- **Günlük Ciro:** Bugünkü satışların toplamı.
- **Kritik Stok paneli:** Stoğu minimum sınırın altına düşen ürün varsa **kırmızı** olur, sayısını ve ilk ürünün adını yazar. Yoksa **yeşil** kalır.
- **Kasa Durumu:** Bugünün Z-raporu alındıysa yeşil olur. Alınmadıysa turuncu kalır. Saat 21:00'den sonra "Kasa Kapanışı Bekleniyor" uyarısı verir.

### 🛒 Kasa / Satış Ekranı
<p align="center"><img src="docs/images/03-satis.jpg" alt="Satış ekranı" width="800"></p>

1. Üstteki **1–14** butonlarıyla eklenecek **adet** seçilir (varsayılan 1).
2. Sağdan bir **kategori** seçilir: Sıcak/Soğuk Kahve, Çaylar, Tatlılar, Kahvaltı, Perakende, Kasa Önü...
3. Ortadaki **ürün** butonuna basılınca ürün sepete eklenir. Stoklu ürünlerde stok yetmiyorsa uyarı verilir.
4. **5 / 10 / 20 / 50 / 100** butonlarıyla müşteriden alınan nakit girilir ve **Para Üstü** anında hesaplanır.
5. **NAKİT** veya **KREDİ KARTI** ile satış kaydedilir.

Satış tek bir **veritabanı transaction'ı** içinde kaydedilir: fiş (`Satislar`), kalemler (`SatisDetaylari`) ve stok düşümü (`Urunler`) ya birlikte yazılır ya da hiçbiri yazılmaz.

### 🧾 Kasa Kapanışı (Z-Raporu)
<p align="center"><img src="docs/images/04-kasa-kapanisi.jpg" alt="Kasa kapanışı" width="650"></p>

Gün sonunda kasadaki para sayılır ve sistemle karşılaştırılır:

```
Giren Nakit       = Fiziki Kasa Sayımı - Dünkü Devir Float
Beklenen Nakit    = Sistem Nakit Cirosu - Günlük Nakit Giderler
Nakit Farkı       = Giren Nakit - Beklenen Nakit
Kredi Kartı Farkı = POS Z-Raporu Toplamı - Sistem Kredi Cirosu
Önerilen Banka    = Fiziki Kasa Sayımı - Yarınki Devir Float
```

| Renk | Anlamı |
|---|---|
| 🟢 Yeşil | Fark yok, kasa tuttu. |
| 🟡 Sarı | Kasa fazla. |
| 🔴 Kırmızı | Kasa eksik. |

Yarına bırakılacak **devir float** 400–700 TL aralığının dışındaysa turuncu uyarı çıkar. Fark varken açıklama boş bırakılırsa kayıttan önce onay istenir. Aynı gün için ikinci kez kapanış yapılırsa kayıt güncellenir.

### 📄 Z-Raporu (PDF)
<p align="center"><img src="docs/images/05-z-raporu-pdf.jpg" alt="Z-raporu PDF" width="650"></p>

**Geçmiş Kasa Raporları** ekranında bir kapanış seçilip **PDF Göster** ile açılır. Raporda kasa ve sayım bilgileri, sistem cirosu, mutabakat farkları (eksikler kırmızı) ve açıklama notu yer alır. Önizlemeden yazdırılabilir ya da *Microsoft Print to PDF* ile PDF olarak kaydedilebilir.

### 🗂️ Geçmiş Kasa Raporları
<p align="center"><img src="docs/images/06-gecmis-kasa-raporlari.jpg" alt="Geçmiş kasa raporları" width="700"></p>

Başlangıç ve bitiş tarihi seçilip **ARA** ile o dönemin kapanışları listelenir. Her satırda bankaya yatan tutar, nakit açık, kart açık ve kapanışı yapan personel görünür.

### 📦 Stok – Ürün Yönetimi
<p align="center"><img src="docs/images/07-stok-yonetimi.jpg" alt="Stok yönetimi" width="700"></p>

- Liste, **sayılarak takip edilen ürünleri** (Tatlılar, Perakende, Kasa Önü) ve **depo malzemelerini** (`DepoStoklari`) birlikte gösterir.
- Mevcut stoğu minimum stoğa eşit ya da altında olan satırlar **kırmızı** vurgulanır.
- Bir kalem seçilip miktar girilir, sonra **Stok Ekle**, **Stok Azalt** ya da **Zayi Düş** kullanılır. Mevcut stoktan fazla düşülemez.
- Her hareket önceki ve sonraki stokla birlikte `StokHareketleri` tablosuna kaydedilir. Zayiler sağ altta tarih aralığıyla listelenir.

### 📜 Satış Geçmişi
<p align="center"><img src="docs/images/08-satis-gecmisi.jpg" alt="Satış geçmişi" width="600"></p>

Seçilen tarih aralığında hangi üründen kaç adet satıldığı ve toplam tutarı listelenir. Altta **nakit** ve **kredi kartı** toplamları ayrı ayrı gösterilir. İptal edilen satışlar hesaba katılmaz.

### 🧑‍💼 Personel Yönetimi
<p align="center"><img src="docs/images/09-personel-yonetimi.jpg" alt="Personel yönetimi" width="750"></p>

- Ad soyad, rol, kullanıcı adı, şifre ve telefonla yeni personel eklenir. Aynı kullanıcı adı ikinci kez eklenemez.
- **Pasife Al** ile işten ayrılan personel silinmeden girişten kaldırılır.
- Bir personel ve bir gün seçildiğinde o kişinin **toplam satışı** ve **tatlı satışı** (tutar ve adet) görünür.

### ❌ Satış İptal
<p align="center"><img src="docs/images/10-satis-iptal.jpg" alt="Satış iptal" width="450"></p>

1. Tarih seçilip **Listele** ile o günün fişleri getirilir.
2. Bir fiş seçilince ürünleri alt tabloda listelenir.
3. **İptal nedeni** yazılır (zorunlu).
4. **Seçili Ürünü İptal Et** ile tek kalem, **Tüm Satışı İptal Et** ile fişin tamamı iptal edilir.

Tatlı, Perakende ve Kasa Önü ürünlerinde "stok geri eklensin mi?" diye sorulur. Ürün müşteriye verilmediyse stoğa geri döner. Fişin toplam tutarı otomatik güncellenir.

### 📊 Analiz
<p align="center"><img src="docs/images/11-analiz.jpg" alt="Analiz" width="800"></p>

Tarih aralığı ya da **Bugün** / **Bu Ay** kısayollarıyla filtrelenen üç sekme:

- **Genel Ciro & Zaman Grafikleri**
- **Ürün & Stok Analizi:** En çok satan ürünler, ürün hız analizi, kategori bazlı ciro dağılımı, kritik stoklar.
- **Personel & Sipariş Özeti**

---

## Nasıl Çalışır?

```mermaid
flowchart LR
    A[Hızlı Kasa Girişi<br>personel + 4 haneli şifre] --> B[Ana Menü]
    B --> C[Satış Ekranı<br>sepet + ödeme]
    C -->|transaction| D[(SQL Server)]
    C -->|stoklu ürünler| E[Stok düşümü]
    B --> F[Satış İptal<br>nedeni zorunlu]
    F -->|isteğe bağlı| E
    B --> G[Kasa Kapanışı<br>Z-Raporu]
    G --> H[Geçmiş Kasa Raporları<br>PDF]
    D --> I[Satış Geçmişi & Analiz]
```

### Veritabanı yapısı

Uygulama `KafeOtomasyonDB` adlı bir SQL Server veritabanı kullanır:

```mermaid
erDiagram
    Roller ||--o{ Personel : "rolü"
    Personel ||--o{ Satislar : "satışı yapar"
    OdemeTipleri ||--o{ Satislar : "ödeme tipi"
    Satislar ||--|{ SatisDetaylari : "kalemleri"
    Urunler ||--o{ SatisDetaylari : "satılır"
    Kategoriler ||--o{ Urunler : "kategorisi"
    Personel ||--o{ KasaKapanislari : "kapanışı yapar"
```

| Tablo | Açıklama | Önemli kolonlar |
|---|---|---|
| `Personel` | Çalışanlar | `AdSoyad`, `KullaniciAdi`, `SifreHash`, `RolID`, `AktifMi` |
| `Roller` | 1 = Admin, 2 = Personel | `RolID`, `RolAdi` |
| `Kategoriler` | 15 menü kategorisi | `KategoriID`, `KategoriAdi` |
| `Urunler` | Menüdeki ürünler | `UrunAdi`, `KategoriID`, `BirimFiyat`, `StokMiktari`, `MinStokSiniri`, `StokTakipTipi`, `SatistaMi` |
| `DepoStoklari` | Hammadde ve sarf malzemeleri | `UrunAdi`, `Birim`, `StokMiktari`, `MinStokSiniri`, `SonSayimTarihi` |
| `Satislar` | Fiş başlığı | `SatisTarihi`, `PersonelID`, `OdemeTipID`, `ToplamTutar`, `SatisDurumu`, `IptalEdenAdminID` |
| `SatisDetaylari` | Fiş kalemleri | `SatisID`, `UrunID`, `Miktar`, `BirimFiyat`, `AraToplam`, `IptalMi`, `IptalNedeni` |
| `OdemeTipleri` | 1 = Nakit, 2 = Kredi Kartı | `OdemeTipID`, `TipAdi` |
| `StokHareketleri` | Stok ekleme, azaltma ve zayi logu | `IslemTipi`, `Miktar`, `OncekiStok`, `SonrakiStok`, `Aciklama`, `IslemTarihi` |
| `KasaKapanislari` | Gün sonu Z-raporları | `KapanisGunu`, `DevirFloat`, `FizikiNakitSayimi`, `PosZRaporuToplami`, `NakitFark`, `KrediKartiFark` |

> `StokTakipTipi = 1` olan ürünler (tatlı, paketli ürün gibi) **adetle** takip edilir ve satışta stoktan düşer. `2` olanlar (hazırlanan içecekler gibi) stok takibine girmez.

---

## Kurulum

### Gereksinimler

- Windows 10/11
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (“.NET masaüstü geliştirme” iş yükü)
- .NET Framework 4.7.2
- [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) + SQL Server Management Studio (SSMS)

### Adımlar

**1. Projeyi indir**

```bash
git clone https://github.com/farukdemirkaya/KafeOtomasyonu.git
```

**2. Veritabanını kur**

Repodaki [`database/KafeOtomasyonDB.sql`](database/KafeOtomasyonDB.sql) betiği tüm tabloları, ilişkileri ve örnek verileri (179 ürün, kategoriler, personel, satışlar, kasa kapanışları) kurar.

1. SSMS'de **Databases → New Database...** ile `KafeOtomasyonDB` adında boş bir veritabanı oluşturun.
2. **File → Open → File...** ile `database/KafeOtomasyonDB.sql` dosyasını açın.
3. Üstteki listeden `KafeOtomasyonDB`'yi seçin ve **Execute** (F5) yapın.

Komut satırından da kurabilirsiniz:

```powershell
sqlcmd -S "localhost\SQLEXPRESS" -E -Q "CREATE DATABASE KafeOtomasyonDB"
sqlcmd -S "localhost\SQLEXPRESS" -E -d KafeOtomasyonDB -f 65001 -i database\KafeOtomasyonDB.sql
```

**3. Bağlantı cümlesini düzenle**

[`KafeOtomasyonu/Core/VeriTabani.cs`](KafeOtomasyonu/Core/VeriTabani.cs) içindeki sunucu adını kendi bilgisayarınıza göre değiştirin:

```csharp
private readonly string baglantiCumlesi = @"Server=BILGISAYAR_ADINIZ\SQLEXPRESS; Database=KafeOtomasyonDB; Integrated Security=True;";
```

> 💡 Sunucu adınızı SSMS'e bağlanırken “Server name” alanında görebilirsiniz.

**4. Çalıştır**

`KafeOtomasyonu.sln` dosyasını Visual Studio ile açın ve **F5**'e basın. Uygulama giriş ekranıyla açılır. Örnek verideki personellerden biriyle giriş yapabilir ya da `Personel` tablosuna kendi kullanıcınızı ekleyebilirsiniz.

---

## Proje Yapısı

```
KafeOtomasyonu/
├── KafeOtomasyonu.sln              # Visual Studio çözüm dosyası
├── README.md
├── database/
│   └── KafeOtomasyonDB.sql         # Veritabanı şeması + örnek veriler
├── docs/images/                    # README ekran görüntüleri
└── KafeOtomasyonu/
    ├── Program.cs                  # Giriş noktası → giriş ekranı
    ├── Core/
    │   ├── VeriTabani.cs           # Merkezi DB sınıfı
    │   ├── UserSession.cs          # Oturumdaki kullanıcı ve rolü (AdminMi)
    │   └── UIHelper.cs             # Ortak DataGridView stili
    ├── FrmGiris.cs                 # Hızlı kasa girişi
    ├── FrmAnaMenu.cs               # Ana menü ve özet paneller
    ├── FrmSatis.cs                 # Dokunmatik satış ekranı
    ├── FrmKasaKapanis.cs           # Z-raporu ve mutabakat
    ├── FrmGecmisKasaRaporlari.cs   # Geçmiş Z-raporları ve PDF
    ├── FrmStokYonetimi.cs          # Stok, depo ve zayi
    ├── FrmSatisGecmisi.cs          # Satış özeti
    ├── FrmPersonelYonetimi.cs      # Personel ve performans
    └── FrmSatisIptal.cs            # Ürün ve fiş iptali
```

### `VeriTabani` sınıfı

| Metot | Görevi |
|---|---|
| `VeriGetir(string sorgu)` | SELECT çalıştırıp `DataTable` döndürür. |
| `VeriGetir(string sorgu, SqlParameter[] p)` | Parametreli (SQL injection'a karşı güvenli) SELECT. |
| `KomutCalistir(string sorgu, params SqlParameter[] p)` | INSERT / UPDATE / DELETE çalıştırır, başarılıysa `true` döner. |
| `BaglantiOlustur()` | Transaction gereken işlemler (satış, iptal) için bağlantı verir. |

---

## Teknolojiler

| Katman | Teknoloji |
|---|---|
| Dil | C# |
| Arayüz | Windows Forms |
| Çatı | .NET Framework 4.7.2 |
| Veritabanı | Microsoft SQL Server Express (T-SQL) |
| Veri erişimi | ADO.NET (`System.Data.SqlClient`), transaction |
| Grafikler | `System.Windows.Forms.DataVisualization.Charting` |
| Raporlama | `PrintDocument` + Microsoft Print to PDF |
| Geliştirme ortamı | Visual Studio 2022 |

---

<p align="center">
  <sub>Geliştiren: <a href="https://github.com/farukdemirkaya">Ömer Faruk Demirkaya</a> · Beğendiyseniz ⭐ vermeyi unutmayın!</sub>
</p>
