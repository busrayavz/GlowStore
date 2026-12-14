USE GlowStoreDB;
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
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100),
    @Telefon NVARCHAR(30),
    @Eposta NVARCHAR(150),
    @KayitTarihi DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Musteriler
    (
        Ad,
        Soyad,
        Telefon,
        Eposta,
        KayitTarihi
    )
    VALUES
    (
        @Ad,
        @Soyad,
        @Telefon,
        @Eposta,
        ISNULL(@KayitTarihi, SYSDATETIME())
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Guncelle
    @MusteriID INT,
    @Ad NVARCHAR(100),
    @Soyad NVARCHAR(100),
    @Telefon NVARCHAR(30),
    @Eposta NVARCHAR(150)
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
    @TedarikciAdi NVARCHAR(150),
    @Telefon NVARCHAR(30),
    @Eposta NVARCHAR(150),
    @Adres NVARCHAR(250)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Tedarikciler
    (
        TedarikciAdi,
        Telefon,
        Eposta,
        Adres
    )
    VALUES
    (
        @TedarikciAdi,
        @Telefon,
        @Eposta,
        @Adres
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Guncelle
    @TedarikciID INT,
    @TedarikciAdi NVARCHAR(150),
    @Telefon NVARCHAR(30),
    @Eposta NVARCHAR(150),
    @Adres NVARCHAR(250)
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
    @SatisTarihi DATETIME2 = NULL,
    @ToplamTutar DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO dbo.Satislar
        (
            MusteriID,
            SatisTarihi,
            ToplamTutar
        )
        VALUES
        (
            @MusteriID,
            ISNULL(@SatisTarihi, SYSDATETIME()),
            @ToplamTutar
        );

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
    @SatisTarihi DATETIME2,
    @ToplamTutar DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        UPDATE dbo.Satislar
        SET
            MusteriID = @MusteriID,
            SatisTarihi = @SatisTarihi,
            ToplamTutar = @ToplamTutar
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
    @Adet INT,
    @BirimFiyat DECIMAL(10,2),
    @SatirToplami DECIMAL(10,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MevcutStok INT;
    DECLARE @HesaplananToplam DECIMAL(10,2) = ISNULL(@SatirToplami, @Adet * @BirimFiyat);

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Adet <= 0
        BEGIN
            RAISERROR(N'Satış adedi 0 veya negatif olamaz.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SELECT @MevcutStok = StokMiktari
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

        INSERT INTO dbo.SatisDetaylari
        (
            SatisID,
            UrunID,
            Adet,
            BirimFiyat,
            SatirToplami
        )
        VALUES
        (
            @SatisID,
            @UrunID,
            @Adet,
            @BirimFiyat,
            @HesaplananToplam
        );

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
    @Adet INT,
    @BirimFiyat DECIMAL(10,2),
    @SatirToplami DECIMAL(10,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        UPDATE dbo.SatisDetaylari
        SET
            SatisID = @SatisID,
            UrunID = @UrunID,
            Adet = @Adet,
            BirimFiyat = @BirimFiyat,
            SatirToplami = ISNULL(@SatirToplami, @Adet * @BirimFiyat)
        WHERE SatisDetayID = @SatisDetayID;
    END TRY
    BEGIN CATCH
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
    DECLARE @SatirToplami DECIMAL(10,2);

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