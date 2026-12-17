USE GlowStoreDB;
GO

/* 1. Urunler tablosuna GorselYolu sütununu ekle */
IF COL_LENGTH('dbo.Urunler', 'GorselYolu') IS NULL
BEGIN
    ALTER TABLE dbo.Urunler
    ADD GorselYolu NVARCHAR(255) NULL;
END;
GO

/* 2. Mevcut 25 ürün için ProductImages klasöründeki urun1.jpeg - urun25.jpeg görsellerini bağla */
UPDATE dbo.Urunler
SET GorselYolu = N'urun' + CAST(UrunID AS NVARCHAR(10)) + N'.jpeg'
WHERE UrunID BETWEEN 1 AND 25;
GO

/* 3. Urunler CRUD & Arama Stored Procedure'lerini GorselYolu ile güncelle */
CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.UrunID,
        u.Barkod,
        u.UrunAdi,
        u.KategoriID,
        k.KategoriAdi,
        u.TedarikciID,
        t.TedarikciAdi,
        u.Fiyat,
        u.StokMiktari,
        u.KritikStokSeviyesi,
        u.GorselYolu
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.Tedarikciler t ON u.TedarikciID = t.TedarikciID
    ORDER BY u.UrunID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Ekle
    @Barkod NVARCHAR(30),
    @UrunAdi NVARCHAR(150),
    @KategoriID INT,
    @TedarikciID INT,
    @Fiyat DECIMAL(10,2),
    @StokMiktari INT,
    @KritikStokSeviyesi INT = 10,
    @GorselYolu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Urunler
    (
        Barkod,
        UrunAdi,
        KategoriID,
        TedarikciID,
        Fiyat,
        StokMiktari,
        KritikStokSeviyesi,
        GorselYolu
    )
    VALUES
    (
        @Barkod,
        @UrunAdi,
        @KategoriID,
        @TedarikciID,
        @Fiyat,
        @StokMiktari,
        @KritikStokSeviyesi,
        @GorselYolu
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Guncelle
    @UrunID INT,
    @Barkod NVARCHAR(30),
    @UrunAdi NVARCHAR(150),
    @KategoriID INT,
    @TedarikciID INT,
    @Fiyat DECIMAL(10,2),
    @StokMiktari INT,
    @KritikStokSeviyesi INT,
    @GorselYolu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Urunler
    SET
        Barkod = @Barkod,
        UrunAdi = @UrunAdi,
        KategoriID = @KategoriID,
        TedarikciID = @TedarikciID,
        Fiyat = @Fiyat,
        StokMiktari = @StokMiktari,
        KritikStokSeviyesi = @KritikStokSeviyesi,
        GorselYolu = @GorselYolu
    WHERE UrunID = @UrunID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Ara
    @AramaMetni NVARCHAR(150) = NULL,
    @KategoriID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TemizArama NVARCHAR(150) = NULLIF(LTRIM(RTRIM(@AramaMetni)), N'');

    SELECT
        u.UrunID,
        u.Barkod,
        u.UrunAdi,
        u.KategoriID,
        k.KategoriAdi,
        u.TedarikciID,
        t.TedarikciAdi,
        u.Fiyat,
        u.StokMiktari,
        u.KritikStokSeviyesi,
        u.GorselYolu
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.Tedarikciler t ON u.TedarikciID = t.TedarikciID
    WHERE (@KategoriID IS NULL OR @KategoriID = 0 OR u.KategoriID = @KategoriID)
      AND (
            @TemizArama IS NULL
            OR u.UrunAdi LIKE N'%' + @TemizArama + N'%'
            OR u.Barkod LIKE N'%' + @TemizArama + N'%'
            OR k.KategoriAdi LIKE N'%' + @TemizArama + N'%'
            OR t.TedarikciAdi LIKE N'%' + @TemizArama + N'%'
          )
    ORDER BY u.UrunID DESC;
END;
GO

/* 4. En Çok Satılan Ürünler raporuna da GorselYolu ekle */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokSatilanUrunler
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 10
        u.UrunID,
        u.UrunAdi,
        k.KategoriAdi,
        u.GorselYolu,
        SUM(sd.Adet) AS ToplamSatilanAdet,
        SUM(sd.SatirToplami) AS ToplamCiro
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.SatisDetaylari sd ON u.UrunID = sd.UrunID
    GROUP BY u.UrunID, u.UrunAdi, k.KategoriAdi, u.GorselYolu
    ORDER BY ToplamSatilanAdet DESC;
END;
GO
