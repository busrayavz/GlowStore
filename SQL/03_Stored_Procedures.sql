USE GlowStoreDB;
GO


CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        KategoriID,
        KategoriAdi,
        Aciklama
    FROM dbo.Kategoriler
    ORDER BY KategoriID ASC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Ekle
    @KategoriAdi NVARCHAR(50),
    @Aciklama NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama)
    VALUES (@KategoriAdi, @Aciklama);
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Guncelle
    @KategoriID INT,
    @KategoriAdi NVARCHAR(50),
    @Aciklama NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Kategoriler
    SET
        KategoriAdi = @KategoriAdi,
        Aciklama = @Aciklama
    WHERE KategoriID = @KategoriID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Sil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM dbo.Kategoriler
        WHERE KategoriID = @KategoriID;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
        BEGIN
            RAISERROR(N'Bu kategoriye bağlı ürünler bulunduğu için kategori silinemez.', 16, 1);
            RETURN;
        END;
        THROW;
    END CATCH
END;
GO


CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TedarikciID,
        TedarikciAdi,
        Telefon,
        Eposta,
        Adres
    FROM dbo.Tedarikciler
    ORDER BY TedarikciID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Ekle
    @TedarikciAdi NVARCHAR(100),
    @Telefon NVARCHAR(15),
    @Eposta NVARCHAR(100) = NULL,
    @Adres NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Tedarikciler (TedarikciAdi, Telefon, Eposta, Adres)
    VALUES (@TedarikciAdi, @Telefon, @Eposta, @Adres);
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Guncelle
    @TedarikciID INT,
    @TedarikciAdi NVARCHAR(100),
    @Telefon NVARCHAR(15),
    @Eposta NVARCHAR(100) = NULL,
    @Adres NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Tedarikciler
    SET
        TedarikciAdi = @TedarikciAdi,
        Telefon = @Telefon,
        Eposta = @Eposta,
        Adres = @Adres
    WHERE TedarikciID = @TedarikciID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Sil
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM dbo.Tedarikciler
        WHERE TedarikciID = @TedarikciID;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
        BEGIN
            RAISERROR(N'Bu tedarikçiye bağlı ürün bulunduğu için tedarikçi silinemez.', 16, 1);
            RETURN;
        END;
        THROW;
    END CATCH
END;
GO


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

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Sil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM dbo.Urunler
        WHERE UrunID = @UrunID;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
        BEGIN
            RAISERROR(N'Bu ürüne ait satış kaydı bulunduğu için ürün silinemez.', 16, 1);
            RETURN;
        END;
        THROW;
    END CATCH
END;
GO


CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MusteriID,
        Ad,
        Soyad,
        Telefon,
        Eposta,
        KayitTarihi
    FROM dbo.Musteriler
    ORDER BY MusteriID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Ekle
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon NVARCHAR(15),
    @Eposta NVARCHAR(100) = NULL,
    @KayitTarihi DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Eposta, KayitTarihi)
    VALUES (@Ad, @Soyad, @Telefon, @Eposta, ISNULL(@KayitTarihi, SYSDATETIME()));
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Guncelle
    @MusteriID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon NVARCHAR(15),
    @Eposta NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Musteriler
    SET
        Ad = @Ad,
        Soyad = @Soyad,
        Telefon = @Telefon,
        Eposta = @Eposta
    WHERE MusteriID = @MusteriID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Sil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM dbo.Musteriler
        WHERE MusteriID = @MusteriID;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
        BEGIN
            RAISERROR(N'Bu müşteriye ait satış kaydı bulunduğu için müşteri silinemez.', 16, 1);
            RETURN;
        END;
        THROW;
    END CATCH
END;
GO


CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SatisID,
        s.MusteriID,
        m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
        s.SatisTarihi,
        s.ToplamTutar
    FROM dbo.Satislar s
    INNER JOIN dbo.Musteriler m ON s.MusteriID = m.MusteriID
    ORDER BY s.SatisID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Ekle
    @MusteriID INT,
    @SatisTarihi DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO dbo.Satislar (MusteriID, SatisTarihi, ToplamTutar)
        VALUES (@MusteriID, ISNULL(@SatisTarihi, SYSDATETIME()), 0);

        SELECT SCOPE_IDENTITY() AS EklenenSatisID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Guncelle
    @SatisID INT,
    @MusteriID INT,
    @SatisTarihi DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        UPDATE dbo.Satislar
        SET
            MusteriID = @MusteriID,
            SatisTarihi = @SatisTarihi
        WHERE SatisID = @SatisID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Sil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM dbo.Satislar
        WHERE SatisID = @SatisID;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
        BEGIN
            RAISERROR(N'Bu satışa ait satış detayları bulunduğu için satış silinemez.', 16, 1);
            RETURN;
        END;
        THROW;
    END CATCH
END;
GO


CREATE OR ALTER PROCEDURE dbo.sp_SatisDetaylari_Listele
    @SatisID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sd.SatisDetayID,
        sd.SatisID,
        sd.UrunID,
        u.UrunAdi,
        sd.Adet,
        sd.BirimFiyat,
        sd.SatirToplami
    FROM dbo.SatisDetaylari sd
    INNER JOIN dbo.Urunler u ON sd.UrunID = u.UrunID
    WHERE (@SatisID IS NULL OR sd.SatisID = @SatisID)
    ORDER BY sd.SatisDetayID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisDetaylari_Ekle
    @SatisID INT,
    @UrunID INT,
    @Adet INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MevcutStok INT;
    DECLARE @BirimFiyat DECIMAL(10,2);
    DECLARE @HesaplananToplam DECIMAL(12,2);

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Adet <= 0
        BEGIN
            RAISERROR(N'Satış adedi 0 veya negatif olamaz.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SELECT
            @MevcutStok = StokMiktari,
            @BirimFiyat = Fiyat
        FROM dbo.Urunler
        WHERE UrunID = @UrunID;

        IF @MevcutStok IS NULL
        BEGIN
            RAISERROR(N'Belirtilen ürün bulunamadı.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF @MevcutStok < @Adet
        BEGIN
            RAISERROR(N'Yetersiz stok! Mevcut stok miktarı yetersiz.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SET @HesaplananToplam = @Adet * @BirimFiyat;

        INSERT INTO dbo.SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat, SatirToplami)
        VALUES (@SatisID, @UrunID, @Adet, @BirimFiyat, @HesaplananToplam);

        UPDATE dbo.Urunler
        SET StokMiktari = StokMiktari - @Adet
        WHERE UrunID = @UrunID;

        UPDATE dbo.Satislar
        SET ToplamTutar = ToplamTutar + @HesaplananToplam
        WHERE SatisID = @SatisID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisDetaylari_Guncelle
    @SatisDetayID INT,
    @SatisID INT,
    @UrunID INT,
    @Adet INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @EskiSatisID INT;
    DECLARE @EskiUrunID INT;
    DECLARE @EskiAdet INT;
    DECLARE @EskiSatirToplami DECIMAL(12,2);
    DECLARE @MevcutStok INT;
    DECLARE @BirimFiyat DECIMAL(10,2);
    DECLARE @YeniToplam DECIMAL(12,2);

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Adet <= 0
        BEGIN
            RAISERROR(N'Satış adedi 0 veya negatif olamaz.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SELECT
            @EskiSatisID = SatisID,
            @EskiUrunID = UrunID,
            @EskiAdet = Adet,
            @EskiSatirToplami = SatirToplami
        FROM dbo.SatisDetaylari
        WHERE SatisDetayID = @SatisDetayID;

        IF @EskiSatisID IS NULL
        BEGIN
            RAISERROR(N'Güncellenecek satış detayı bulunamadı.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        UPDATE dbo.Urunler
        SET StokMiktari = StokMiktari + @EskiAdet
        WHERE UrunID = @EskiUrunID;

        UPDATE dbo.Satislar
        SET ToplamTutar = CASE
            WHEN ToplamTutar - @EskiSatirToplami < 0 THEN 0
            ELSE ToplamTutar - @EskiSatirToplami
        END
        WHERE SatisID = @EskiSatisID;

        SELECT
            @MevcutStok = StokMiktari,
            @BirimFiyat = Fiyat
        FROM dbo.Urunler
        WHERE UrunID = @UrunID;

       IF @MevcutStok IS NULL
        BEGIN
            RAISERROR(N'Belirtilen ürün bulunamadı.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF @MevcutStok < @Adet
        BEGIN
            RAISERROR(N'Yetersiz stok! Güncelleme yapılamadı.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SET @YeniToplam = @Adet * @BirimFiyat;

        UPDATE dbo.SatisDetaylari
        SET
            SatisID = @SatisID,
            UrunID = @UrunID,
            Adet = @Adet,
            BirimFiyat = @BirimFiyat,
            SatirToplami = @YeniToplam
        WHERE SatisDetayID = @SatisDetayID;

        UPDATE dbo.Urunler
        SET StokMiktari = StokMiktari - @Adet
        WHERE UrunID = @UrunID;

        UPDATE dbo.Satislar
        SET ToplamTutar = ToplamTutar + @YeniToplam
        WHERE SatisID = @SatisID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

      
       

CREATE OR ALTER PROCEDURE dbo.sp_SatisDetaylari_Sil
    @SatisDetayID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SatisID INT;
    DECLARE @UrunID INT;
    DECLARE @Adet INT;
    DECLARE @SatirToplami DECIMAL(12,2);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT
            @SatisID = SatisID,
            @UrunID = UrunID,
            @Adet = Adet,
            @SatirToplami = SatirToplami
        FROM dbo.SatisDetaylari
        WHERE SatisDetayID = @SatisDetayID;

        IF @SatisID IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        DELETE FROM dbo.SatisDetaylari
        WHERE SatisDetayID = @SatisDetayID;

        UPDATE dbo.Urunler
        SET StokMiktari = StokMiktari + @Adet
        WHERE UrunID = @UrunID;

        UPDATE dbo.Satislar
        SET ToplamTutar = CASE
            WHEN ToplamTutar - @SatirToplami < 0 THEN 0
            ELSE ToplamTutar - @SatirToplami
        END
        WHERE SatisID = @SatisID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

/* ARAMA, FİLTRELEME VE HIZLI STOK PROSEDÜRLERİ */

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

CREATE OR ALTER PROCEDURE dbo.sp_Urunler_StokGuncelle
    @UrunID INT,
    @EklenecekAdet INT,
    @YeniKritikSeviye INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MevcutStok INT;

    SELECT @MevcutStok = StokMiktari
    FROM dbo.Urunler
    WHERE UrunID = @UrunID;

    IF @MevcutStok IS NULL
    BEGIN
        RAISERROR(N'Stok güncellenecek ürün bulunamadı.', 16, 1);
        RETURN;
    END;

    IF (@MevcutStok + @EklenecekAdet) < 0
    BEGIN
        RAISERROR(N'Stok miktarı 0''ın altına düşemez.', 16, 1);
        RETURN;
    END;

    IF @YeniKritikSeviye IS NOT NULL AND @YeniKritikSeviye < 0
    BEGIN
        RAISERROR(N'Kritik stok seviyesi negatif olamaz.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.Urunler
    SET
        StokMiktari = StokMiktari + @EklenecekAdet,
        KritikStokSeviyesi = ISNULL(@YeniKritikSeviye, KritikStokSeviyesi)
    WHERE UrunID = @UrunID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Ara
    @AramaMetni NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TemizArama NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@AramaMetni)), N'');

    SELECT
        TedarikciID,
        TedarikciAdi,
        Telefon,
        Eposta,
        Adres
    FROM dbo.Tedarikciler
    WHERE @TemizArama IS NULL
       OR TedarikciAdi LIKE N'%' + @TemizArama + N'%'
       OR Telefon LIKE N'%' + @TemizArama + N'%'
       OR ISNULL(Eposta, N'') LIKE N'%' + @TemizArama + N'%'
       OR ISNULL(Adres, N'') LIKE N'%' + @TemizArama + N'%'
    ORDER BY TedarikciID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Ara
    @AramaMetni NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TemizArama NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@AramaMetni)), N'');

    SELECT
        MusteriID,
        Ad,
        Soyad,
        Telefon,
        Eposta,
        KayitTarihi
    FROM dbo.Musteriler
    WHERE @TemizArama IS NULL
       OR Ad LIKE N'%' + @TemizArama + N'%'
       OR Soyad LIKE N'%' + @TemizArama + N'%'
       OR (Ad + N' ' + Soyad) LIKE N'%' + @TemizArama + N'%'
       OR Telefon LIKE N'%' + @TemizArama + N'%'
       OR ISNULL(Eposta, N'') LIKE N'%' + @TemizArama + N'%'
    ORDER BY MusteriID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Filtrele
    @BaslangicTarihi DATE = NULL,
    @BitisTarihi DATE = NULL,
    @MusteriID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SatisID,
        s.MusteriID,
        m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
        s.SatisTarihi,
        s.ToplamTutar
    FROM dbo.Satislar s
    INNER JOIN dbo.Musteriler m ON s.MusteriID = m.MusteriID
    WHERE (@MusteriID IS NULL OR @MusteriID = 0 OR s.MusteriID = @MusteriID)
      AND (@BaslangicTarihi IS NULL OR CAST(s.SatisTarihi AS DATE) >= @BaslangicTarihi)
      AND (@BitisTarihi IS NULL OR CAST(s.SatisTarihi AS DATE) <= @BitisTarihi)
    ORDER BY s.SatisID DESC;
END;
GO