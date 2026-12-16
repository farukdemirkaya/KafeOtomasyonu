-- ============================================================
-- Kafe Otomasyonu - veritabanı şeması ve örnek veriler
-- Kullanım: SSMS'de 'KafeOtomasyonDB' adında boş bir veritabanı oluşturun,
-- bu dosyayı açın, üstten 'KafeOtomasyonDB' veritabanını seçin ve F5 ile çalıştırın.
-- ============================================================
SET NOCOUNT ON;
GO

CREATE TABLE [dbo].[DepoStoklari] (
    [DepoUrunID] int IDENTITY(1,1) NOT NULL,
    [UrunAdi] nvarchar(150) NOT NULL,
    [Kategori] nvarchar(100) NOT NULL CONSTRAINT [DF__DepoStokl__Kateg__6FE99F9F] DEFAULT (N'Sarf & Hammadde'),
    [Birim] nvarchar(30) NOT NULL CONSTRAINT [DF__DepoStokl__Birim__70DDC3D8] DEFAULT (N'Adet'),
    [StokMiktari] decimal(18,2) NOT NULL CONSTRAINT [DF__DepoStokl__StokM__71D1E811] DEFAULT ((0)),
    [MinStokSiniri] decimal(18,2) NOT NULL CONSTRAINT [DF__DepoStokl__MinSt__72C60C4A] DEFAULT ((0)),
    [SonSayimTarihi] datetime NULL,
    [AktifMi] bit NOT NULL CONSTRAINT [DF__DepoStokl__Aktif__73BA3083] DEFAULT ((1)),
    CONSTRAINT [PK__DepoStok__3E8ECC4D61CBEDB8] PRIMARY KEY CLUSTERED ([DepoUrunID])
);
GO

CREATE TABLE [dbo].[KasaKapanislari] (
    [KapanisID] int IDENTITY(1,1) NOT NULL,
    [KapanisGunu] date NOT NULL,
    [KayitZamani] datetime NOT NULL CONSTRAINT [DF__KasaKapan__Kayit__59063A47] DEFAULT (getdate()),
    [PersonelID] int NOT NULL,
    [DevirFloat] decimal(18,2) NOT NULL,
    [GunlukGiderler] decimal(18,2) NOT NULL,
    [FizikiNakitSayimi] decimal(18,2) NOT NULL,
    [PosZRaporuToplami] decimal(18,2) NOT NULL,
    [BankaYatirilacakTutar] decimal(18,2) NOT NULL,
    [SistemNakitCirosu] decimal(18,2) NOT NULL,
    [SistemKrediCirosu] decimal(18,2) NOT NULL,
    [NakitFark] decimal(18,2) NOT NULL,
    [KrediKartiFark] decimal(18,2) NOT NULL,
    [Aciklama] nvarchar(300) NULL,
    CONSTRAINT [PK__KasaKapa__355BC355B4B7B1BC] PRIMARY KEY CLUSTERED ([KapanisID])
);
GO

CREATE TABLE [dbo].[Kategoriler] (
    [KategoriID] int IDENTITY(1,1) NOT NULL,
    [KategoriAdi] nvarchar(50) NOT NULL,
    CONSTRAINT [PK__Kategori__1782CC92C371F3EC] PRIMARY KEY CLUSTERED ([KategoriID])
);
GO

CREATE TABLE [dbo].[OdemeTipleri] (
    [OdemeTipID] int IDENTITY(1,1) NOT NULL,
    [TipAdi] nvarchar(30) NOT NULL,
    CONSTRAINT [PK__OdemeTip__77FEB94C50BF9646] PRIMARY KEY CLUSTERED ([OdemeTipID])
);
GO

CREATE TABLE [dbo].[Personel] (
    [PersonelID] int IDENTITY(1,1) NOT NULL,
    [AdSoyad] nvarchar(100) NOT NULL,
    [Telefon] nvarchar(15) NULL,
    [Adres] nvarchar(250) NULL,
    [IseGirisTarihi] date NOT NULL CONSTRAINT [DF__Personel__IseGir__3B75D760] DEFAULT (getdate()),
    [RolID] int NOT NULL,
    [KullaniciAdi] nvarchar(50) NOT NULL,
    [SifreHash] nvarchar(255) NOT NULL,
    [AktifMi] bit NOT NULL CONSTRAINT [DF__Personel__AktifM__3C69FB99] DEFAULT ((1)),
    CONSTRAINT [PK__Personel__0F0C5751D496D8D6] PRIMARY KEY CLUSTERED ([PersonelID])
);
GO

CREATE TABLE [dbo].[Roller] (
    [RolID] int IDENTITY(1,1) NOT NULL,
    [RolAdi] nvarchar(30) NOT NULL,
    CONSTRAINT [PK__Roller__F92302D1EECAC620] PRIMARY KEY CLUSTERED ([RolID])
);
GO

CREATE TABLE [dbo].[SatisDetaylari] (
    [SatisDetayID] int IDENTITY(1,1) NOT NULL,
    [SatisID] int NOT NULL,
    [UrunID] int NOT NULL,
    [Miktar] int NOT NULL,
    [BirimFiyat] decimal(18,2) NOT NULL,
    [AraToplam] AS ([Miktar]*[BirimFiyat]),
    [IptalMi] bit NOT NULL CONSTRAINT [DF__SatisDeta__Iptal__01142BA1] DEFAULT ((0)),
    [IptalNedeni] nvarchar(250) NULL,
    [IptalTarihi] datetime NULL,
    CONSTRAINT [PK__SatisDet__89F9727878E505DE] PRIMARY KEY CLUSTERED ([SatisDetayID])
);
GO

CREATE TABLE [dbo].[Satislar] (
    [SatisID] int IDENTITY(1,1) NOT NULL,
    [SatisTarihi] datetime NOT NULL CONSTRAINT [DF__Satislar__SatisT__4D94879B] DEFAULT (getdate()),
    [PersonelID] int NOT NULL,
    [OdemeTipID] int NOT NULL,
    [ToplamTutar] decimal(18,2) NOT NULL,
    [SatisDurumu] nvarchar(20) NOT NULL CONSTRAINT [DF__Satislar__SatisD__4E88ABD4] DEFAULT ('Tamamlandı'),
    [IptalEdenAdminID] int NULL,
    [IptalTarihi] datetime NULL,
    CONSTRAINT [PK__Satislar__80CB4CFFBB814C60] PRIMARY KEY CLUSTERED ([SatisID])
);
GO

CREATE TABLE [dbo].[StokHareketleri] (
    [HareketID] int IDENTITY(1,1) NOT NULL,
    [UrunID] int NULL,
    [IslemTipi] nvarchar(20) NOT NULL,
    [Miktar] decimal(18,2) NOT NULL,
    [OncekiStok] decimal(18,2) NOT NULL,
    [SonrakiStok] decimal(18,2) NOT NULL,
    [Aciklama] nvarchar(300) NULL,
    [IslemTarihi] datetime NOT NULL CONSTRAINT [DF__StokHarek__Islem__5CD6CB2B] DEFAULT (getdate()),
    [DepoUrunID] int NULL,
    [KaynakTablo] nvarchar(30) NULL,
    CONSTRAINT [PK__StokHare__50654B067393E16F] PRIMARY KEY CLUSTERED ([HareketID])
);
GO

CREATE TABLE [dbo].[Urunler] (
    [UrunID] int IDENTITY(1,1) NOT NULL,
    [UrunAdi] nvarchar(100) NOT NULL,
    [KategoriID] int NOT NULL,
    [BirimFiyat] decimal(18,2) NOT NULL CONSTRAINT [DF__Urunler__BirimFi__4316F928] DEFAULT ((0)),
    [StokMiktari] decimal(18,2) NOT NULL CONSTRAINT [DF__Urunler__StokMik__440B1D61] DEFAULT ((0)),
    [MinStokSiniri] decimal(18,2) NOT NULL CONSTRAINT [DF__Urunler__MinStok__44FF419A] DEFAULT ((5)),
    [StokTakipTipi] tinyint NOT NULL CONSTRAINT [DF__Urunler__StokTak__45F365D3] DEFAULT ((1)),
    [SonSayimTarihi] datetime NULL,
    [SatistaMi] bit NOT NULL CONSTRAINT [DF__Urunler__Satista__46E78A0C] DEFAULT ((1)),
    CONSTRAINT [PK__Urunler__623D364B8D24FE5F] PRIMARY KEY CLUSTERED ([UrunID])
);
GO

-- DepoStoklari: 7 kayıt
SET IDENTITY_INSERT [dbo].[DepoStoklari] ON;
INSERT INTO [dbo].[DepoStoklari] ([DepoUrunID], [UrunAdi], [Kategori], [Birim], [StokMiktari], [MinStokSiniri], [SonSayimTarihi], [AktifMi]) VALUES (1, N'Yulaf Sütü', N'Hammadde', N'Kutu', 3.00, 4.00, '2026-12-12T18:11:24.810', 1);
INSERT INTO [dbo].[DepoStoklari] ([DepoUrunID], [UrunAdi], [Kategori], [Birim], [StokMiktari], [MinStokSiniri], [SonSayimTarihi], [AktifMi]) VALUES (2, N'Espresso Çekirdeği', N'Hammadde', N'Kg', 6.50, 2.00, '2026-12-06T20:36:51.680', 1);
INSERT INTO [dbo].[DepoStoklari] ([DepoUrunID], [UrunAdi], [Kategori], [Birim], [StokMiktari], [MinStokSiniri], [SonSayimTarihi], [AktifMi]) VALUES (3, N'Badem Sütü', N'Hammadde', N'Kutu', 7.00, 3.00, '2026-12-06T22:02:24.190', 1);
INSERT INTO [dbo].[DepoStoklari] ([DepoUrunID], [UrunAdi], [Kategori], [Birim], [StokMiktari], [MinStokSiniri], [SonSayimTarihi], [AktifMi]) VALUES (4, N'Karamel Şurubu', N'Hammadde', N'Şişe', 5.00, 2.00, '2026-12-06T20:36:51.680', 1);
INSERT INTO [dbo].[DepoStoklari] ([DepoUrunID], [UrunAdi], [Kategori], [Birim], [StokMiktari], [MinStokSiniri], [SonSayimTarihi], [AktifMi]) VALUES (5, N'Karton Bardak 8 oz', N'Sarf', N'Paket', 20.00, 8.00, '2026-12-06T20:36:51.680', 1);
INSERT INTO [dbo].[DepoStoklari] ([DepoUrunID], [UrunAdi], [Kategori], [Birim], [StokMiktari], [MinStokSiniri], [SonSayimTarihi], [AktifMi]) VALUES (6, N'Karton Bardak 12 oz', N'Sarf', N'Paket', 6.00, 5.00, '2026-12-07T02:09:49.220', 1);
INSERT INTO [dbo].[DepoStoklari] ([DepoUrunID], [UrunAdi], [Kategori], [Birim], [StokMiktari], [MinStokSiniri], [SonSayimTarihi], [AktifMi]) VALUES (7, N'Karton Bardak 16 oz', N'Sarf', N'Paket', 6.00, 5.00, '2026-12-06T22:18:34.737', 1);
SET IDENTITY_INSERT [dbo].[DepoStoklari] OFF;
GO

-- KasaKapanislari: 5 kayıt
SET IDENTITY_INSERT [dbo].[KasaKapanislari] ON;
INSERT INTO [dbo].[KasaKapanislari] ([KapanisID], [KapanisGunu], [KayitZamani], [PersonelID], [DevirFloat], [GunlukGiderler], [FizikiNakitSayimi], [PosZRaporuToplami], [BankaYatirilacakTutar], [SistemNakitCirosu], [SistemKrediCirosu], [NakitFark], [KrediKartiFark], [Aciklama]) VALUES (1, '2026-11-25T00:00:00.000', '2026-11-25T18:07:44.820', 3, 400.00, 50.00, 1000.00, 1000.00, 600.00, 125.00, 230.00, 925.00, 770.00, N'Deneme Kasası');
INSERT INTO [dbo].[KasaKapanislari] ([KapanisID], [KapanisGunu], [KayitZamani], [PersonelID], [DevirFloat], [GunlukGiderler], [FizikiNakitSayimi], [PosZRaporuToplami], [BankaYatirilacakTutar], [SistemNakitCirosu], [SistemKrediCirosu], [NakitFark], [KrediKartiFark], [Aciklama]) VALUES (2, '2026-11-30T00:00:00.000', '2026-11-30T17:59:41.567', 3, 450.00, 100.00, 2000.00, 2000.00, 1550.00, 310.00, 0.00, 1390.00, 2000.00, NULL);
INSERT INTO [dbo].[KasaKapanislari] ([KapanisID], [KapanisGunu], [KayitZamani], [PersonelID], [DevirFloat], [GunlukGiderler], [FizikiNakitSayimi], [PosZRaporuToplami], [BankaYatirilacakTutar], [SistemNakitCirosu], [SistemKrediCirosu], [NakitFark], [KrediKartiFark], [Aciklama]) VALUES (3, '2026-12-07T00:00:00.000', '2026-12-07T13:57:34.173', 3, 400.00, 100.00, 2000.00, 2000.00, 1600.00, 780.00, 555.00, 870.00, 1445.00, NULL);
INSERT INTO [dbo].[KasaKapanislari] ([KapanisID], [KapanisGunu], [KayitZamani], [PersonelID], [DevirFloat], [GunlukGiderler], [FizikiNakitSayimi], [PosZRaporuToplami], [BankaYatirilacakTutar], [SistemNakitCirosu], [SistemKrediCirosu], [NakitFark], [KrediKartiFark], [Aciklama]) VALUES (4, '2026-12-08T00:00:00.000', '2026-12-08T14:47:29.023', 3, 400.00, 0.00, 100.00, 200.00, 0.00, 205.00, 450.00, -505.00, -250.00, NULL);
INSERT INTO [dbo].[KasaKapanislari] ([KapanisID], [KapanisGunu], [KayitZamani], [PersonelID], [DevirFloat], [GunlukGiderler], [FizikiNakitSayimi], [PosZRaporuToplami], [BankaYatirilacakTutar], [SistemNakitCirosu], [SistemKrediCirosu], [NakitFark], [KrediKartiFark], [Aciklama]) VALUES (5, '2026-12-11T00:00:00.000', '2026-12-11T14:36:37.870', 5, 500.00, 0.00, 400.00, 310.00, 0.00, 0.00, 310.00, 0.00, 0.00, NULL);
SET IDENTITY_INSERT [dbo].[KasaKapanislari] OFF;
GO

-- Kategoriler: 15 kayıt
SET IDENTITY_INSERT [dbo].[Kategoriler] ON;
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (13, N'Atıştırmalıklar');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (7, N'Cezve Kahveleri');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (6, N'Çaylar');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (15, N'Extra');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (11, N'Kahvaltılar');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (14, N'Kasa Önü');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (10, N'Özel Demlemeler');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (9, N'Özel İçecekler');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (12, N'Perakende');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (4, N'Sarf & Hammadde (Periyodik)');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (1, N'Sıcak İçecekler');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (16, N'Sıcak Kahveler');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (2, N'Soğuk İçecekler');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (8, N'Soğuk Kahveler');
INSERT INTO [dbo].[Kategoriler] ([KategoriID], [KategoriAdi]) VALUES (3, N'Tatlılar & Unlu Mamuller');
SET IDENTITY_INSERT [dbo].[Kategoriler] OFF;
GO

-- OdemeTipleri: 2 kayıt
SET IDENTITY_INSERT [dbo].[OdemeTipleri] ON;
INSERT INTO [dbo].[OdemeTipleri] ([OdemeTipID], [TipAdi]) VALUES (2, N'Kredi Kartı');
INSERT INTO [dbo].[OdemeTipleri] ([OdemeTipID], [TipAdi]) VALUES (1, N'Nakit');
SET IDENTITY_INSERT [dbo].[OdemeTipleri] OFF;
GO

-- Personel: 5 kayıt
SET IDENTITY_INSERT [dbo].[Personel] ON;
INSERT INTO [dbo].[Personel] ([PersonelID], [AdSoyad], [Telefon], [Adres], [IseGirisTarihi], [RolID], [KullaniciAdi], [SifreHash], [AktifMi]) VALUES (1, N'Sistem Yöneticisi', N'05000000000', N'Ankara', '2026-11-12T00:00:00.000', 1, N'admin', N'1234', 1);
INSERT INTO [dbo].[Personel] ([PersonelID], [AdSoyad], [Telefon], [Adres], [IseGirisTarihi], [RolID], [KullaniciAdi], [SifreHash], [AktifMi]) VALUES (2, N'Kasa Personeli', N'05000000001', N'Ankara', '2026-11-12T00:00:00.000', 2, N'kasa1', N'1234', 0);
INSERT INTO [dbo].[Personel] ([PersonelID], [AdSoyad], [Telefon], [Adres], [IseGirisTarihi], [RolID], [KullaniciAdi], [SifreHash], [AktifMi]) VALUES (3, N'Ömer Faruk', N'05551112233', N'Ankara / Kızılay', '2026-11-12T00:00:00.000', 1, N'omer', N'1234', 1);
INSERT INTO [dbo].[Personel] ([PersonelID], [AdSoyad], [Telefon], [Adres], [IseGirisTarihi], [RolID], [KullaniciAdi], [SifreHash], [AktifMi]) VALUES (4, N'Ahmet Yılmaz', N'05442223344', N'Ankara / Tunalı', '2026-11-12T00:00:00.000', 2, N'ahmet', N'1234', 1);
INSERT INTO [dbo].[Personel] ([PersonelID], [AdSoyad], [Telefon], [Adres], [IseGirisTarihi], [RolID], [KullaniciAdi], [SifreHash], [AktifMi]) VALUES (5, N'Hakan Gür', N'0999999999', NULL, '2026-12-07T00:00:00.000', 2, N'Hakan', N'4321', 1);
SET IDENTITY_INSERT [dbo].[Personel] OFF;
GO

-- Roller: 2 kayıt
SET IDENTITY_INSERT [dbo].[Roller] ON;
INSERT INTO [dbo].[Roller] ([RolID], [RolAdi]) VALUES (1, N'Admin');
INSERT INTO [dbo].[Roller] ([RolID], [RolAdi]) VALUES (2, N'Personel');
SET IDENTITY_INSERT [dbo].[Roller] OFF;
GO

-- SatisDetaylari: 44 kayıt
SET IDENTITY_INSERT [dbo].[SatisDetaylari] ON;
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (1, 1, 2, 2, 95.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (2, 1, 5, 1, 80.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (3, 6, 136, 1, 80.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (4, 7, 40, 1, 95.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (5, 8, 103, 1, 90.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (6, 9, 78, 1, 85.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (7, 9, 80, 1, 95.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (8, 10, 78, 1, 85.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (9, 10, 80, 1, 95.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (10, 11, 183, 1, 25.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (11, 12, 188, 1, 65.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (12, 13, 65, 1, 20.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (13, 14, 65, 1, 20.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (14, 15, 175, 1, 125.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (15, 16, 173, 1, 130.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (16, 17, 25, 1, 100.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (17, 18, 143, 2, 155.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (18, 19, 140, 1, 65.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (19, 20, 91, 3, 110.00, 1, N'begnemdiler', '2026-12-07T15:23:06.337');
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (20, 20, 151, 2, 90.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (21, 21, 159, 1, 135.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (22, 21, 154, 1, 165.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (23, 21, 94, 1, 85.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (24, 22, 79, 1, 85.00, 1, N'denem', '2026-12-07T15:10:53.200');
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (25, 22, 80, 1, 95.00, 1, N'denem', '2026-12-07T15:10:53.200');
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (26, 23, 149, 1, 85.00, 1, N'bozulmuş iade', '2026-12-07T15:09:16.807');
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (27, 21, 94, 1, 85.00, 1, N'ekşi', '2026-12-07T15:43:05.867');
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (28, 20, 151, 1, 90.00, 1, N'bozuk', '2026-12-07T15:44:26.363');
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (29, 24, 202, 1, 260.00, 1, N'yanlış tuşlama', '2026-12-07T16:03:37.513');
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (30, 25, 87, 1, 100.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (31, 26, 91, 1, 110.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (32, 27, 146, 2, 110.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (33, 28, 173, 1, 130.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (34, 29, 148, 1, 95.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (35, 30, 76, 1, 100.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (36, 30, 80, 1, 95.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (37, 31, 151, 1, 90.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (38, 32, 173, 1, 130.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (39, 32, 151, 1, 90.00, 1, N'müşteri begenmedi', '2026-12-11T23:44:31.500');
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (40, 33, 143, 1, 155.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (41, 34, 173, 1, 130.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (42, 34, 178, 1, 115.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (43, 34, 151, 1, 90.00, 0, NULL, NULL);
INSERT INTO [dbo].[SatisDetaylari] ([SatisDetayID], [SatisID], [UrunID], [Miktar], [BirimFiyat], [IptalMi], [IptalNedeni], [IptalTarihi]) VALUES (44, 35, 173, 1, 130.00, 0, NULL, NULL);
SET IDENTITY_INSERT [dbo].[SatisDetaylari] OFF;
GO

-- Satislar: 31 kayıt
SET IDENTITY_INSERT [dbo].[Satislar] ON;
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (1, '2026-11-12T21:27:23.497', 1, 1, 270.00, N'Tamamlandı', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (6, '2026-11-24T17:55:22.257', 1, 2, 80.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (7, '2026-11-24T17:57:15.587', 1, 2, 95.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (8, '2026-11-24T17:59:42.817', 1, 1, 90.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (9, '2026-11-24T18:04:12.793', 1, 1, 180.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (10, '2026-11-24T21:08:21.433', 1, 2, 180.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (11, '2026-11-24T22:05:18.003', 1, 2, 25.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (12, '2026-11-24T22:05:26.040', 1, 1, 65.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (13, '2026-11-24T22:05:33.420', 1, 1, 20.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (14, '2026-11-24T22:05:39.700', 1, 2, 20.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (15, '2026-11-25T15:41:55.533', 1, 1, 125.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (16, '2026-11-25T15:42:04.110', 1, 2, 130.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (17, '2026-11-25T15:50:04.647', 1, 2, 100.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (18, '2026-11-30T17:24:39.527', 1, 1, 310.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (19, '2026-12-06T22:21:21.337', 1, 2, 65.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (20, '2026-12-07T03:32:29.313', 1, 1, 180.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (21, '2026-12-07T03:32:49.493', 1, 2, 385.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (22, '2026-12-07T13:54:03.300', 1, 1, 0.00, N'İptal', NULL, '2026-12-07T15:10:53.207');
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (23, '2026-12-07T13:54:10.850', 1, 2, 0.00, N'İptal', NULL, '2026-12-07T15:09:16.827');
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (24, '2026-12-07T16:02:30.550', 1, 1, 0.00, N'İptal', NULL, '2026-12-07T16:03:37.540');
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (25, '2026-12-08T14:22:16.353', 1, 2, 100.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (26, '2026-12-08T14:22:20.537', 1, 1, 110.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (27, '2026-12-08T14:22:31.517', 1, 2, 220.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (28, '2026-12-08T14:34:16.423', 5, 2, 130.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (29, '2026-12-08T14:34:25.780', 5, 1, 95.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (30, '2026-12-08T15:49:24.093', 3, 2, 195.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (31, '2026-12-11T14:03:02.497', 3, 2, 90.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (32, '2026-12-11T14:28:15.030', 5, 2, 130.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (33, '2026-12-11T23:38:41.760', 3, 1, 155.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (34, '2026-12-12T19:30:52.663', 3, 1, 335.00, N'1', NULL, NULL);
INSERT INTO [dbo].[Satislar] ([SatisID], [SatisTarihi], [PersonelID], [OdemeTipID], [ToplamTutar], [SatisDurumu], [IptalEdenAdminID], [IptalTarihi]) VALUES (35, '2026-12-15T15:48:57.553', 3, 2, 130.00, N'1', NULL, NULL);
SET IDENTITY_INSERT [dbo].[Satislar] OFF;
GO

-- StokHareketleri: 23 kayıt
SET IDENTITY_INSERT [dbo].[StokHareketleri] ON;
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (1, 14, N'Ekle', 5.00, 150.00, 155.00, N'Manuel stok girişi', '2026-12-03T00:13:27.083', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (2, 14, N'Azalt', 5.00, 155.00, 150.00, N'Manuel stok çıkışı', '2026-12-03T00:14:02.223', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (3, 210, N'Zayi', 5.00, 12.00, 7.00, N'delik bardak', '2026-12-03T00:14:31.037', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (4, 145, N'Azalt', 5.00, 14.00, 9.00, N'Manuel stok çıkışı', '2026-12-06T21:06:08.033', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (5, 12, N'Zayi', 1.00, 3.00, 2.00, N'düştü', '2026-12-06T21:06:32.337', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (6, 208, N'Azalt', 5.00, 15.00, 10.00, N'Manuel stok çıkışı', '2026-12-06T21:11:19.057', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (7, 143, N'Ekle', 5.00, 10.00, 15.00, N'Manuel stok girişi', '2026-12-06T21:11:49.317', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (8, 209, N'Zayi', 1.00, 10.00, 9.00, N'kırıldı', '2026-12-06T21:12:14.943', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (9, 143, N'Ekle', 5.00, 15.00, 20.00, N'Manuel stok girişi', '2026-12-06T21:13:12.883', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (10, 208, N'Azalt', 5.00, 10.00, 5.00, N'Manuel stok çıkışı', '2026-12-06T21:13:27.513', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (11, 12, N'Ekle', 5.00, 2.00, 7.00, N'Manuel stok girişi', '2026-12-06T21:56:21.550', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (14, 189, N'Zayi', 1.00, 25.00, 24.00, N'a', '2026-12-06T21:57:54.347', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (15, 189, N'Azalt', 1.00, 24.00, 23.00, N'Manuel stok çıkışı', '2026-12-06T22:00:42.973', NULL, NULL);
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (19, NULL, N'Ekle', 1.00, 5.00, 6.00, N'[Depo #7 - Karton Bardak 16 oz] Manuel stok girişi', '2026-12-06T22:18:34.753', 7, N'DepoStoklari');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (20, 54, N'Ekle', 1.00, 8.00, 9.00, N'Manuel stok girişi', '2026-12-06T22:20:13.627', NULL, N'Urunler');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (21, 53, N'Zayi', 1.00, 10.00, 9.00, N'kurtlandı', '2026-12-06T22:58:41.693', NULL, N'Urunler');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (22, NULL, N'Ekle', 6.00, 0.00, 6.00, N'[Depo #6 - Karton Bardak 12 oz] Manuel stok girişi', '2026-12-07T02:09:49.227', 6, N'DepoStoklari');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (23, 53, N'Ekle', 1.00, 9.00, 10.00, N'Manuel stok girişi', '2026-12-11T14:33:42.183', NULL, N'Urunler');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (24, 53, N'Azalt', 1.00, 10.00, 9.00, N'Manuel stok çıkışı', '2026-12-11T14:34:09.710', NULL, N'Urunler');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (25, 53, N'Zayi', 1.00, 9.00, 8.00, N'Paketleme', '2026-12-11T14:34:30.960', NULL, N'Urunler');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (26, 52, N'Ekle', 5.00, 15.00, 20.00, N'Manuel stok girişi', '2026-12-11T23:40:29.203', NULL, N'Urunler');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (27, 208, N'Zayi', 1.00, 5.00, 4.00, N'yırtıldı', '2026-12-11T23:41:26.320', NULL, N'Urunler');
INSERT INTO [dbo].[StokHareketleri] ([HareketID], [UrunID], [IslemTipi], [Miktar], [OncekiStok], [SonrakiStok], [Aciklama], [IslemTarihi], [DepoUrunID], [KaynakTablo]) VALUES (28, NULL, N'Azalt', 3.00, 6.00, 3.00, N'[Depo #1 - Yulaf Sütü] Manuel stok çıkışı', '2026-12-12T18:11:24.817', 1, N'DepoStoklari');
SET IDENTITY_INSERT [dbo].[StokHareketleri] OFF;
GO

-- Urunler: 179 kayıt
SET IDENTITY_INSERT [dbo].[Urunler] ON;
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (1, N'Americano', 1, 85.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (2, N'Latte', 1, 95.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (3, N'Ice Latte', 2, 105.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (4, N'San Sebastian Cheesecake', 3, 160.00, 15.00, 5.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (5, N'Kruvasan', 3, 90.00, 20.00, 6.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (6, N'Espresso Çekirdeği (Kg)', 4, 0.00, 12.50, 3.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (8, N'Filtre Kahve', 1, 75.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (10, N'Ice Americano', 2, 90.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (11, N'San Sebastian', 3, 160.00, 12.00, 4.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (12, N'Brownie', 3, 110.00, 7.00, 5.00, 1, '2026-12-06T21:56:21.540', 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (13, N'Kahve Çekirdeği (Kg)', 4, 0.00, 10.00, 2.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (15, N'Mocha', 1, 105.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (16, N'Cappuccino', 1, 95.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (17, N'Cheesecake', 3, 145.00, 8.00, 3.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (18, N'Ev Yapımı Limonata', 2, 85.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (19, N'Hibiscus Soğuk Çay', 2, 80.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (20, N'Şeftali Ice Tea', 2, 75.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (21, N'Soda Limon', 2, 50.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (22, N'Soğuk Su', 2, 20.00, 30.00, 10.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (23, N'Tiramisu', 3, 140.00, 9.00, 3.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (24, N'Ice Mocha', 8, 115.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (25, N'Cold Brew', 8, 100.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (26, N'Caramel Frappe', 8, 120.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (27, N'Klasik Türk Kahvesi', 7, 65.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (28, N'Damla Sakızlı Türk Kahvesi', 7, 75.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (29, N'Dibek Kahvesi', 7, 75.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (30, N'Menengiç Kahvesi', 7, 75.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (31, N'Sütlü Türk Kahvesi', 7, 70.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (32, N'İnce Belli Çay', 6, 30.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (33, N'Fincan Çay', 6, 45.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (34, N'Ihlamur', 6, 65.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (35, N'Adaçayı', 6, 65.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (36, N'Yeşil Çay', 6, 60.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (37, N'White Chocolate Mocha', 9, 115.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (38, N'Salted Caramel Latte', 9, 115.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (39, N'Matcha Latte', 9, 120.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (40, N'Sıcak Çikolata', 9, 95.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (41, N'Sahlep', 9, 100.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (42, N'V60 Ethiopia', 10, 130.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (43, N'Chemex Colombia', 10, 135.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (44, N'Aeropress Kenya', 10, 125.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (45, N'Syphon Blend', 10, 140.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (46, N'French Press', 10, 95.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (47, N'Kahvaltı Tabağı', 11, 240.00, 15.00, 4.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (48, N'Serpme Kahvaltı (2 Kişilik)', 11, 480.00, 10.00, 3.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (49, N'Granola Bowl', 11, 135.00, 12.00, 3.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (50, N'Avokadolu Toast', 11, 150.00, 12.00, 3.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (51, N'Simit Tabak', 11, 110.00, 20.00, 5.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (52, N'250g Paket Filtre Kahve', 12, 260.00, 20.00, 4.00, 1, '2026-12-11T23:40:29.193', 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (53, N'500g Paket Espresso Çekirdek', 12, 490.00, 8.00, 3.00, 1, '2026-12-11T14:34:30.950', 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (54, N'Cam Termos', 12, 380.00, 9.00, 2.00, 1, '2026-12-06T22:20:13.607', 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (55, N'Seramik Kupa', 12, 175.00, 14.00, 4.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (56, N'V60 Cam Server', 12, 420.00, 6.00, 2.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (57, N'Karışık Tost', 13, 125.00, 18.00, 5.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (58, N'Beyaz Peynirli Sandviç', 13, 115.00, 14.00, 4.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (59, N'Patates Kızartması', 13, 95.00, 25.00, 6.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (60, N'Çıtır Tavuk Sepeti', 13, 165.00, 12.00, 3.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (61, N'Kurabiye Tabağı', 13, 85.00, 16.00, 4.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (62, N'Bitter Çikolata Bar', 14, 45.00, 25.00, 6.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (63, N'Fındıklı Gofret', 14, 35.00, 30.00, 8.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (64, N'Naneli Şeker', 14, 25.00, 40.00, 10.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (65, N'Sakız', 14, 20.00, 40.00, 10.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (66, N'Protein Bar', 14, 70.00, 20.00, 5.00, 1, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (67, N'Ekstra Espresso Shot', 15, 30.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (68, N'Laktozsuz Süt', 15, 20.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (69, N'Yulaf Sütü', 15, 30.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (70, N'Karamel Şurup', 15, 20.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (71, N'Krem Şanti', 15, 20.00, 0.00, 0.00, 2, NULL, 0);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (73, N'Beyaz Sıcak Çikolata', 1, 100.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (74, N'Chai Tea Latte', 1, 105.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (76, N'Salep', 1, 100.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (77, N'Vanilyalı Süt', 1, 80.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (78, N'Karamelli Sıcak Süt', 1, 85.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (79, N'Ballı Tarçınlı Süt', 1, 85.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (80, N'Elmalı Tarçınlı Sıcak İçecek', 1, 95.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (81, N'Winter Tea', 1, 95.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (82, N'Espresso', 16, 70.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (83, N'Doppio', 16, 80.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (87, N'Flat White', 16, 100.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (89, N'Caramel Macchiato', 16, 110.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (91, N'White Mocha', 16, 110.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (92, N'Ice Chai Tea Latte', 2, 110.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (93, N'Ice Matcha Latte', 2, 125.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (94, N'Limonata', 2, 85.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (95, N'Çilekli Limonata', 2, 95.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (96, N'Mango Limonata', 2, 95.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (97, N'Passion Fruit Cooler', 2, 105.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (98, N'Berry Cooler', 2, 105.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (99, N'Virgin Mojito', 2, 100.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (100, N'Tropical Mocktail', 2, 110.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (101, N'Frozen Strawberry', 2, 115.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (102, N'Iced Espresso', 8, 80.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (103, N'Iced Americano', 8, 90.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (104, N'Iced Latte', 8, 105.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (105, N'Iced Cappuccino', 8, 105.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (106, N'Iced Mocha', 8, 115.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (107, N'Iced Caramel Macchiato', 8, 120.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (109, N'Iced White Mocha', 8, 120.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (110, N'Frappé', 8, 115.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (111, N'Affogato', 8, 125.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (112, N'V60', 10, 130.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (113, N'Chemex', 10, 135.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (114, N'Syphon', 10, 140.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (115, N'Aeropress', 10, 125.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (116, N'Kalita Wave', 10, 135.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (118, N'Cold Drip', 10, 140.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (119, N'Moka Pot', 10, 105.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (120, N'Clever Dripper', 10, 125.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (121, N'Origami Dripper', 10, 135.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (122, N'Türk Çayı', 6, 30.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (123, N'Earl Grey', 6, 55.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (125, N'Yasemin Çayı', 6, 65.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (126, N'Beyaz Çay', 6, 70.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (127, N'Papatya Çayı', 6, 60.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (130, N'Nane Limon', 6, 60.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (131, N'Kuşburnu Çayı', 6, 60.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (132, N'Türk Kahvesi', 7, 65.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (136, N'Osmanlı Kahvesi', 7, 80.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (138, N'Kakuleli Türk Kahvesi', 7, 80.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (139, N'Çikolatalı Türk Kahvesi', 7, 75.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (140, N'Orta Kavrulmuş Türk Kahvesi', 7, 65.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (141, N'Çifte Kavrulmuş Türk Kahvesi', 7, 70.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (143, N'New York Cheesecake', 3, 155.00, 19.00, 3.00, 1, '2026-12-06T21:13:12.873', 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (146, N'Mozaik Pasta', 3, 110.00, 10.00, 3.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (147, N'Havuçlu Kek', 3, 95.00, 15.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (148, N'Limonlu Kek', 3, 95.00, 14.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (149, N'Cookie', 3, 85.00, 19.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (151, N'Muffin', 3, 90.00, 10.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (152, N'Serpme Kahvaltı', 11, 480.00, 10.00, 2.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (154, N'Menemen', 11, 165.00, 19.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (155, N'Kaşarlı Tost', 11, 110.00, 25.00, 6.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (157, N'Bazlama Tost', 11, 140.00, 20.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (158, N'Avokado Toast', 11, 155.00, 12.00, 3.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (159, N'Omlet', 11, 135.00, 19.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (160, N'Sucuklu Yumurta', 11, 160.00, 20.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (161, N'Simit Tabağı', 11, 115.00, 20.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (163, N'Soğan Halkası', 13, 100.00, 20.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (164, N'Nugget', 13, 120.00, 20.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (165, N'Çıtır Tavuk', 13, 165.00, 15.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (166, N'Mozzarella Stick', 13, 130.00, 15.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (167, N'Karışık Kuruyemiş', 13, 110.00, 25.00, 6.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (168, N'Cips Sepeti', 13, 85.00, 25.00, 6.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (169, N'Peynir Topları', 13, 125.00, 15.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (170, N'Mini Sandviç', 13, 120.00, 18.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (171, N'Nachos', 13, 145.00, 15.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (172, N'Lotus Latte', 9, 125.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (173, N'Oreo Shake', 9, 130.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (174, N'Bubble Tea', 9, 120.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (175, N'Nutella Latte', 9, 125.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (177, N'Red Velvet Latte', 9, 120.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (178, N'Pink Latte', 9, 115.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (179, N'Blue Butterfly Latte', 9, 120.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (180, N'Peanut Butter Shake', 9, 130.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (181, N'Unicorn Drink', 9, 125.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (182, N'Su', 14, 20.00, 50.00, 15.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (183, N'Soda', 14, 25.00, 39.00, 10.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (184, N'Meyveli Soda', 14, 30.00, 35.00, 10.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (186, N'Çikolata Bar', 14, 45.00, 30.00, 8.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (188, N'Kurabiye Paket', 14, 65.00, 19.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (189, N'Draje', 14, 55.00, 23.00, 6.00, 1, '2026-12-06T22:00:42.970', 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (190, N'Kraker', 14, 35.00, 30.00, 8.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (191, N'Meyve Suyu', 14, 40.00, 30.00, 8.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (192, N'Espresso Shot', 15, 30.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (194, N'Badem Sütü', 15, 30.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (196, N'Soya Sütü', 15, 30.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (197, N'Karamel Şurubu', 15, 20.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (198, N'Vanilya Şurubu', 15, 20.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (199, N'Fındık Şurubu', 15, 20.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (200, N'Krema', 15, 20.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (201, N'Bal', 15, 15.00, 0.00, 0.00, 2, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (202, N'Çekirdek Kahve 250gr', 12, 260.00, 15.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (203, N'Çekirdek Kahve 500gr', 12, 490.00, 10.00, 3.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (204, N'Öğütülmüş Filtre Kahve 250gr', 12, 250.00, 15.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (205, N'Türk Kahvesi 250gr', 12, 220.00, 15.00, 4.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (206, N'Cold Brew Konsantresi', 12, 310.00, 10.00, 3.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (207, N'V60 Filtre Kâğıdı', 12, 140.00, 20.00, 5.00, 1, NULL, 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (208, N'Chemex Filtre Kâğıdı', 12, 165.00, 4.00, 4.00, 1, '2026-12-11T23:41:26.310', 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (210, N'Termos Bardak', 12, 420.00, 7.00, 3.00, 1, '2026-12-03T00:14:31.033', 1);
INSERT INTO [dbo].[Urunler] ([UrunID], [UrunAdi], [KategoriID], [BirimFiyat], [StokMiktari], [MinStokSiniri], [StokTakipTipi], [SonSayimTarihi], [SatistaMi]) VALUES (211, N'Kahve Kupası', 12, 175.00, 18.00, 4.00, 1, NULL, 1);
SET IDENTITY_INSERT [dbo].[Urunler] OFF;
GO

-- İlişkiler (Foreign Key)
ALTER TABLE [dbo].[KasaKapanislari] ADD CONSTRAINT [FK_KasaKapanislari_Personel] FOREIGN KEY ([PersonelID]) REFERENCES [dbo].[Personel] ([PersonelID]);
ALTER TABLE [dbo].[Personel] ADD CONSTRAINT [FK_Personel_Roller] FOREIGN KEY ([RolID]) REFERENCES [dbo].[Roller] ([RolID]);
ALTER TABLE [dbo].[SatisDetaylari] ADD CONSTRAINT [FK_SatisDetaylari_Satislar] FOREIGN KEY ([SatisID]) REFERENCES [dbo].[Satislar] ([SatisID]) ON DELETE CASCADE;
ALTER TABLE [dbo].[SatisDetaylari] ADD CONSTRAINT [FK_SatisDetaylari_Urunler] FOREIGN KEY ([UrunID]) REFERENCES [dbo].[Urunler] ([UrunID]);
ALTER TABLE [dbo].[Satislar] ADD CONSTRAINT [FK_Satislar_Admin] FOREIGN KEY ([IptalEdenAdminID]) REFERENCES [dbo].[Personel] ([PersonelID]);
ALTER TABLE [dbo].[Satislar] ADD CONSTRAINT [FK_Satislar_OdemeTipleri] FOREIGN KEY ([OdemeTipID]) REFERENCES [dbo].[OdemeTipleri] ([OdemeTipID]);
ALTER TABLE [dbo].[Satislar] ADD CONSTRAINT [FK_Satislar_Personel] FOREIGN KEY ([PersonelID]) REFERENCES [dbo].[Personel] ([PersonelID]);
ALTER TABLE [dbo].[Urunler] ADD CONSTRAINT [FK_Urunler_Kategoriler] FOREIGN KEY ([KategoriID]) REFERENCES [dbo].[Kategoriler] ([KategoriID]);
GO
