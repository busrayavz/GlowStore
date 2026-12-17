USE GlowStoreDB;
GO

/* 1. IslemLoglari Tablosu (Foreign Key bütünlüğü korunarak Urunler ve Satislar ile ilişkili) */
IF OBJECT_ID(N'dbo.IslemLoglari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IslemLoglari (
        LogID INT IDENTITY(1,1) PRIMARY KEY,
        Tarih DATETIME NOT NULL DEFAULT GETDATE(),
        Kullanici NVARCHAR(50) NOT NULL DEFAULT N'Büşra Yavuz',
        IslemTuru NVARCHAR(20) NOT NULL,
        TabloAdi NVARCHAR(50) NOT NULL,
        Aciklama NVARCHAR(500) NOT NULL,
        UrunID INT NULL FOREIGN KEY REFERENCES dbo.Urunler(UrunID) ON DELETE SET NULL,
        SatisID INT NULL FOREIGN KEY REFERENCES dbo.Satislar(SatisID) ON DELETE SET NULL
    );
END
ELSE
BEGIN
    DECLARE @DefName NVARCHAR(128);
    SELECT @DefName = dc.name
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.IslemLoglari') AND c.name = N'Kullanici';

    IF @DefName IS NOT NULL
        EXEC(N'ALTER TABLE dbo.IslemLoglari DROP CONSTRAINT [' + @DefName + N']');

    ALTER TABLE dbo.IslemLoglari ADD CONSTRAINT DF_IslemLoglari_Kullanici DEFAULT N'Büşra Yavuz' FOR Kullanici;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_IslemLoglari_Tarih' AND object_id = OBJECT_ID('dbo.IslemLoglari'))
    CREATE NONCLUSTERED INDEX IX_IslemLoglari_Tarih ON dbo.IslemLoglari (Tarih DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_IslemLoglari_IslemTuru' AND object_id = OBJECT_ID('dbo.IslemLoglari'))
    CREATE NONCLUSTERED INDEX IX_IslemLoglari_IslemTuru ON dbo.IslemLoglari (IslemTuru);
GO

/* 2. Ürünler için Otomatik İşlem Logu Trigger'ı (Ekleme / Güncelleme / Silme) */
CREATE OR ALTER TRIGGER dbo.trg_Urunler_IslemLog
ON dbo.Urunler
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Ekleme
    INSERT INTO dbo.IslemLoglari (Kullanici, IslemTuru, TabloAdi, Aciklama, UrunID)
    SELECT
        N'Büşra Yavuz',
        N'Ekleme',
        N'Urunler',
        N'Yeni ürün eklendi: ' + i.UrunAdi + N' (Barkod: ' + i.Barkod + N', Fiyat: ' + CAST(i.Fiyat AS NVARCHAR(20)) + N' ₺, Stok: ' + CAST(i.StokMiktari AS NVARCHAR(20)) + N')',
        i.UrunID
    FROM inserted i
    LEFT JOIN deleted d ON i.UrunID = d.UrunID
    WHERE d.UrunID IS NULL;

    -- Silme
    INSERT INTO dbo.IslemLoglari (Kullanici, IslemTuru, TabloAdi, Aciklama, UrunID)
    SELECT
        N'Büşra Yavuz',
        N'Silme',
        N'Urunler',
        N'Ürün silindi: ' + d.UrunAdi + N' (Barkod: ' + d.Barkod + N')',
        NULL
    FROM deleted d
    LEFT JOIN inserted i ON d.UrunID = i.UrunID
    WHERE i.UrunID IS NULL;

    -- Güncelleme
    INSERT INTO dbo.IslemLoglari (Kullanici, IslemTuru, TabloAdi, Aciklama, UrunID)
    SELECT
        N'Büşra Yavuz',
        N'Güncelleme',
        N'Urunler',
        N'Ürün güncellendi: ' + i.UrunAdi + N' (Stok: ' + CAST(d.StokMiktari AS NVARCHAR(20)) + N' → ' + CAST(i.StokMiktari AS NVARCHAR(20)) + N', Fiyat: ' + CAST(i.Fiyat AS NVARCHAR(20)) + N' ₺)',
        i.UrunID
    FROM inserted i
    INNER JOIN deleted d ON i.UrunID = d.UrunID;
END;
GO

/* 3. Kritik Stok Trigger'ını hem KritikStokLog hem IslemLoglari'na yazacak şekilde güncelle */
CREATE OR ALTER TRIGGER dbo.trg_Urunler_KritikStokKontrol
ON dbo.Urunler
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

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

        INSERT INTO dbo.IslemLoglari (Kullanici, IslemTuru, TabloAdi, Aciklama, UrunID)
        SELECT
            N'Sistem (Trigger)',
            N'Kritik Stok',
            N'Urunler',
            N'Kritik stok uyarısı: ' + i.UrunAdi + N' (Mevcut: ' + CAST(i.StokMiktari AS NVARCHAR(20)) + N', Kritik Seviye: ' + CAST(i.KritikStokSeviyesi AS NVARCHAR(20)) + N')',
            i.UrunID
        FROM inserted i
        LEFT JOIN deleted d ON i.UrunID = d.UrunID
        WHERE i.StokMiktari <= i.KritikStokSeviyesi
          AND (d.UrunID IS NULL OR i.StokMiktari < d.StokMiktari);
    END;
END;
GO

/* 4. Sipariş / Satış Prosedürlerini Otomatik İşlem Logu ile Güncelle */
CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Ekle
    @MusteriID INT,
    @SatisTarihi DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @EklenenSatisID INT;
    DECLARE @MusteriAdSoyad NVARCHAR(101);

    BEGIN TRY
        INSERT INTO dbo.Satislar (MusteriID, SatisTarihi, ToplamTutar)
        VALUES (@MusteriID, ISNULL(@SatisTarihi, SYSDATETIME()), 0);

        SET @EklenenSatisID = SCOPE_IDENTITY();

        SELECT @MusteriAdSoyad = Ad + N' ' + Soyad
        FROM dbo.Musteriler
        WHERE MusteriID = @MusteriID;

        INSERT INTO dbo.IslemLoglari (Kullanici, IslemTuru, TabloAdi, Aciklama, SatisID)
        VALUES (
            N'Büşra Yavuz',
            N'Satış',
            N'Satislar',
            N'Yeni sipariş fişi #' + CAST(@EklenenSatisID AS NVARCHAR(20)) + N' başlatıldı (Müşteri: ' + ISNULL(@MusteriAdSoyad, N'-') + N')',
            @EklenenSatisID
        );

        SELECT @EklenenSatisID AS EklenenSatisID;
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

        IF @@ROWCOUNT > 0
        BEGIN
            INSERT INTO dbo.IslemLoglari (Kullanici, IslemTuru, TabloAdi, Aciklama, SatisID)
            VALUES (
                N'Büşra Yavuz',
                N'Silme',
                N'Satislar',
                N'Sipariş fişi #' + CAST(@SatisID AS NVARCHAR(20)) + N' silindi.',
                NULL
            );
        END;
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

CREATE OR ALTER PROCEDURE dbo.sp_SatisDetaylari_Ekle
    @SatisID INT,
    @UrunID INT,
    @Adet INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MevcutStok INT;
    DECLARE @BirimFiyat DECIMAL(10,2);
    DECLARE @UrunAdi NVARCHAR(150);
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
            @BirimFiyat = Fiyat,
            @UrunAdi = UrunAdi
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

        INSERT INTO dbo.IslemLoglari (Kullanici, IslemTuru, TabloAdi, Aciklama, UrunID, SatisID)
        VALUES (
            N'Büşra Yavuz',
            N'Satış',
            N'SatisDetaylari',
            N'Sipariş #' + CAST(@SatisID AS NVARCHAR(20)) + N' kalemi eklendi: ' + @UrunAdi + N' x' + CAST(@Adet AS NVARCHAR(20)) + N' (' + CAST(@HesaplananToplam AS NVARCHAR(30)) + N' ₺)',
            @UrunID,
            @SatisID
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

/* 5. İşlem Logları Listeleme ve Filtreleme Stored Procedure'ü */
CREATE OR ALTER PROCEDURE dbo.sp_LoglariListele
    @IslemTuru NVARCHAR(20) = NULL,
    @AramaMetni NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TemizTur NVARCHAR(20) = NULLIF(LTRIM(RTRIM(@IslemTuru)), N'');
    DECLARE @TemizArama NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@AramaMetni)), N'');

    IF @TemizTur = N'Tümü'
        SET @TemizTur = NULL;

    SELECT
        LogID,
        Tarih,
        Kullanici,
        IslemTuru,
        TabloAdi,
        Aciklama,
        UrunID,
        SatisID
    FROM dbo.IslemLoglari
    WHERE (@TemizTur IS NULL OR IslemTuru = @TemizTur)
      AND (
            @TemizArama IS NULL
            OR Aciklama LIKE N'%' + @TemizArama + N'%'
            OR TabloAdi LIKE N'%' + @TemizArama + N'%'
            OR Kullanici LIKE N'%' + @TemizArama + N'%'
            OR IslemTuru LIKE N'%' + @TemizArama + N'%'
          )
    ORDER BY Tarih DESC, LogID DESC;
END;
GO

/* 6. İlk kurulumda geçmiş verilerden örnek başlangıç logları (tablo boşsa) */
IF NOT EXISTS (SELECT 1 FROM dbo.IslemLoglari)
BEGIN
    INSERT INTO dbo.IslemLoglari (Tarih, Kullanici, IslemTuru, TabloAdi, Aciklama, UrunID, SatisID)
    SELECT TOP 5
        s.SatisTarihi,
        N'Büşra Yavuz',
        N'Satış',
        N'Satislar',
        N'Sipariş #' + CAST(s.SatisID AS NVARCHAR(20)) + N' tamamlandı — Müşteri: ' + m.Ad + N' ' + m.Soyad + N' (Tutar: ' + CAST(s.ToplamTutar AS NVARCHAR(30)) + N' ₺)',
        NULL,
        s.SatisID
    FROM dbo.Satislar s
    INNER JOIN dbo.Musteriler m ON s.MusteriID = m.MusteriID
    ORDER BY s.SatisID DESC;

    INSERT INTO dbo.IslemLoglari (Tarih, Kullanici, IslemTuru, TabloAdi, Aciklama, UrunID, SatisID)
    SELECT
        GETDATE(),
        N'Sistem (Trigger)',
        N'Kritik Stok',
        N'Urunler',
        N'Kritik stok uyarısı: ' + u.UrunAdi + N' (Mevcut: ' + CAST(u.StokMiktari AS NVARCHAR(20)) + N', Kritik Seviye: ' + CAST(u.KritikStokSeviyesi AS NVARCHAR(20)) + N')',
        u.UrunID,
        NULL
    FROM dbo.Urunler u
    WHERE u.StokMiktari <= u.KritikStokSeviyesi;
END;
GO
