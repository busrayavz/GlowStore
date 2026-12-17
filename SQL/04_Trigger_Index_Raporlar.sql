USE GlowStoreDB;
GO

IF OBJECT_ID('dbo.KritikStokLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.KritikStokLog (
        LogID INT IDENTITY(1,1) PRIMARY KEY,
        UrunID INT NOT NULL FOREIGN KEY REFERENCES dbo.Urunler(UrunID) ON DELETE CASCADE,
        UrunAdi NVARCHAR(150) NOT NULL,
        MevcutStok INT NOT NULL,
        KritikSeviye INT NOT NULL,
        UyariTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END;
GO

CREATE OR ALTER TRIGGER dbo.trg_Urunler_KritikStokKontrol
ON dbo.Urunler
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Yeni eklenen ürün kritik stoktaysa veya StokMiktari azalıp kritik seviyeye düştüyse çalışır
    IF NOT EXISTS (SELECT 1 FROM deleted) OR UPDATE(StokMiktari)
    BEGIN
        INSERT INTO dbo.KritikStokLog (UrunID, UrunAdi, MevcutStok, KritikSeviye)
        SELECT
            i.UrunID,
            i.UrunAdi,
            i.StokMiktari,
            i.KritikStokSeviyesi
        FROM inserted i
        LEFT JOIN deleted d ON i.UrunID = d.UrunID
        WHERE i.StokMiktari <= i.KritikStokSeviyesi
          AND (d.UrunID IS NULL OR i.StokMiktari < d.StokMiktari);
    END;
END;
GO



   /* INDEXLER */


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Urunler_UrunAdi' AND object_id = OBJECT_ID('dbo.Urunler'))
    CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi ON dbo.Urunler (UrunAdi);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Urunler_KategoriID' AND object_id = OBJECT_ID('dbo.Urunler'))
    CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID ON dbo.Urunler (KategoriID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Urunler_TedarikciID' AND object_id = OBJECT_ID('dbo.Urunler'))
    CREATE NONCLUSTERED INDEX IX_Urunler_TedarikciID ON dbo.Urunler (TedarikciID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Satislar_MusteriID' AND object_id = OBJECT_ID('dbo.Satislar'))
    CREATE NONCLUSTERED INDEX IX_Satislar_MusteriID ON dbo.Satislar (MusteriID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Satislar_SatisTarihi' AND object_id = OBJECT_ID('dbo.Satislar'))
    CREATE NONCLUSTERED INDEX IX_Satislar_SatisTarihi ON dbo.Satislar (SatisTarihi);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_SatisDetaylari_SatisID' AND object_id = OBJECT_ID('dbo.SatisDetaylari'))
    CREATE NONCLUSTERED INDEX IX_SatisDetaylari_SatisID ON dbo.SatisDetaylari (SatisID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_SatisDetaylari_UrunID' AND object_id = OBJECT_ID('dbo.SatisDetaylari'))
    CREATE NONCLUSTERED INDEX IX_SatisDetaylari_UrunID ON dbo.SatisDetaylari (UrunID);
GO


/*BAZI ÖZEL SORGULAR*/

/* En Pahalı Ürün*/
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnPahaliUrun
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        u.UrunID,
        u.Barkod,
        u.UrunAdi,
        k.KategoriAdi,
        t.TedarikciAdi,
        u.Fiyat,
        u.StokMiktari
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.Tedarikciler t ON u.TedarikciID = t.TedarikciID
    ORDER BY u.Fiyat DESC;
END;
GO

/* En Çok Ürün Satın Alan Müşteri*/
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokUrunAlanMusteri
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        m.MusteriID,
        m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
        COUNT(DISTINCT s.SatisID) AS AlisverisSayisi,
        SUM(sd.Adet) AS ToplamAlinanUrunAdedi,
        SUM(sd.SatirToplami) AS ToplamHarcama
    FROM dbo.Musteriler m
    INNER JOIN dbo.Satislar s ON m.MusteriID = s.MusteriID
    INNER JOIN dbo.SatisDetaylari sd ON s.SatisID = sd.SatisID
    GROUP BY m.MusteriID, m.Ad, m.Soyad
    ORDER BY ToplamAlinanUrunAdedi DESC, ToplamHarcama DESC;
END;
GO

/* Kritik Stok Seviyesindeki Ürünler*/
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KritikStoktakiUrunler
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.UrunID,
        u.Barkod,
        u.UrunAdi,
        k.KategoriAdi,
        t.TedarikciAdi,
        u.StokMiktari,
        u.KritikStokSeviyesi
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.Tedarikciler t ON u.TedarikciID = t.TedarikciID
    WHERE u.StokMiktari <= u.KritikStokSeviyesi
    ORDER BY u.StokMiktari ASC;
END;
GO

/* En Çok Satılan Ürünler*/
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokSatilanUrunler
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 10
        u.UrunID,
        u.UrunAdi,
        k.KategoriAdi,
        SUM(sd.Adet) AS ToplamSatilanAdet,
        SUM(sd.SatirToplami) AS ToplamCiro
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.SatisDetaylari sd ON u.UrunID = sd.UrunID
    GROUP BY u.UrunID, u.UrunAdi, k.KategoriAdi
    ORDER BY ToplamSatilanAdet DESC;
END;
GO

/* Kategori Bazlı Satış Özeti*/
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KategoriBazliSatislar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        k.KategoriAdi,
        SUM(sd.Adet) AS ToplamSatilanAdet,
        SUM(sd.SatirToplami) AS ToplamCiro
    FROM dbo.Kategoriler k
    INNER JOIN dbo.Urunler u ON k.KategoriID = u.KategoriID
    INNER JOIN dbo.SatisDetaylari sd ON u.UrunID = sd.UrunID
    GROUP BY k.KategoriAdi
    ORDER BY ToplamCiro DESC;
END;
GO

/* Kritik Stok Trigger Logları */
CREATE OR ALTER PROCEDURE dbo.sp_KritikStokLog_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        LogID,
        UrunID,
        UrunAdi,
        MevcutStok,
        KritikSeviye,
        UyariTarihi
    FROM dbo.KritikStokLog
    ORDER BY LogID DESC;
END;
GO

/* Ana Sayfa Dashboard Özeti */
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_Ozet
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Bugun DATE = CAST(SYSDATETIME() AS DATE);

    SELECT
        (SELECT COUNT(*) FROM dbo.Kategoriler) AS ToplamKategori,
        (SELECT COUNT(*) FROM dbo.Tedarikciler) AS ToplamTedarikci,
        (SELECT COUNT(*) FROM dbo.Urunler) AS ToplamUrun,
        (SELECT ISNULL(SUM(StokMiktari), 0) FROM dbo.Urunler) AS ToplamStokAdedi,
        (SELECT COUNT(*) FROM dbo.Musteriler) AS ToplamMusteri,
        (SELECT COUNT(*) FROM dbo.Urunler WHERE StokMiktari <= KritikStokSeviyesi) AS KritikStokSayisi,
        (SELECT COUNT(*) FROM dbo.Satislar) AS ToplamSiparis,
        (SELECT COUNT(*) FROM dbo.Satislar WHERE CAST(SatisTarihi AS DATE) = @Bugun) AS BugunkuSatisSayisi,
        (SELECT ISNULL(SUM(ToplamTutar), 0) FROM dbo.Satislar WHERE CAST(SatisTarihi AS DATE) = @Bugun) AS BugunkuCiro,
        (SELECT ISNULL(SUM(ToplamTutar), 0) FROM dbo.Satislar) AS ToplamCiro;
END;
GO

/* Satış Grafiği (7G / 30G / 3A / 1Y) */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_SatisGrafigi
    @GunSayisi INT = 30
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Baslangic DATE = DATEADD(DAY, -@GunSayisi, CAST(SYSDATETIME() AS DATE));

    SELECT
        CAST(s.SatisTarihi AS DATE) AS SatisGunu,
        COUNT(*) AS SiparisSayisi,
        SUM(s.ToplamTutar) AS GunlukCiro
    FROM dbo.Satislar s
    WHERE CAST(s.SatisTarihi AS DATE) >= @Baslangic
    GROUP BY CAST(s.SatisTarihi AS DATE)
    ORDER BY SatisGunu ASC;
END;
GO

/* Kategori Bazlı Stok Dağılımı (Donut Grafik) */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KategoriStokDagilimi
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ToplamStok INT = (SELECT ISNULL(SUM(StokMiktari), 0) FROM dbo.Urunler);

    SELECT
        k.KategoriAdi,
        ISNULL(SUM(u.StokMiktari), 0) AS ToplamStok,
        CASE
            WHEN @ToplamStok = 0 THEN CAST(0 AS DECIMAL(5,1))
            ELSE CAST(ROUND(ISNULL(SUM(u.StokMiktari), 0) * 100.0 / @ToplamStok, 1) AS DECIMAL(5,1))
        END AS Yuzde
    FROM dbo.Kategoriler k
    LEFT JOIN dbo.Urunler u ON k.KategoriID = u.KategoriID
    GROUP BY k.KategoriAdi
    HAVING ISNULL(SUM(u.StokMiktari), 0) > 0
    ORDER BY ToplamStok DESC;
END;
GO

/* Tarih Aralığına Göre Satış Analizi */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_TarihAraligiSatislar
    @BaslangicTarihi DATE = NULL,
    @BitisTarihi DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH SatisOzet AS
    (
        SELECT
            s.SatisID,
            CAST(s.SatisTarihi AS DATE) AS SatisGunu,
            s.ToplamTutar,
            ISNULL((SELECT SUM(sd.Adet) FROM dbo.SatisDetaylari sd WHERE sd.SatisID = s.SatisID), 0) AS UrunAdedi
        FROM dbo.Satislar s
        WHERE (@BaslangicTarihi IS NULL OR CAST(s.SatisTarihi AS DATE) >= @BaslangicTarihi)
          AND (@BitisTarihi IS NULL OR CAST(s.SatisTarihi AS DATE) <= @BitisTarihi)
    )
    SELECT
        SatisGunu,
        COUNT(*) AS SatisSayisi,
        SUM(UrunAdedi) AS ToplamSatilanUrun,
        SUM(ToplamTutar) AS GunlukCiro
    FROM SatisOzet
    GROUP BY SatisGunu
    ORDER BY SatisGunu DESC;
END;
GO

/* Hiç Satılmayan Ürünler */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_HicSatilmayanUrunler
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.UrunID,
        u.Barkod,
        u.UrunAdi,
        k.KategoriAdi,
        t.TedarikciAdi,
        u.Fiyat,
        u.StokMiktari
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.Tedarikciler t ON u.TedarikciID = t.TedarikciID
    LEFT JOIN dbo.SatisDetaylari sd ON u.UrunID = sd.UrunID
    WHERE sd.SatisDetayID IS NULL
    ORDER BY u.StokMiktari DESC, u.UrunAdi ASC;
END;
GO

/* Tedarikçi Bazlı Ürün ve Stok Özeti */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_TedarikciBazliOzet
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.TedarikciID,
        t.TedarikciAdi,
        COUNT(u.UrunID) AS UrunCesidiSayisi,
        ISNULL(SUM(u.StokMiktari), 0) AS ToplamStokAdedi,
        ISNULL(SUM(u.StokMiktari * u.Fiyat), 0) AS ToplamStokDegeri
    FROM dbo.Tedarikciler t
    LEFT JOIN dbo.Urunler u ON t.TedarikciID = u.TedarikciID
    GROUP BY t.TedarikciID, t.TedarikciAdi
    ORDER BY ToplamStokDegeri DESC;
END;
GO