
CREATE DATABASE GlowStoreDB;
GO

USE GlowStoreDB;
GO


CREATE TABLE Kategoriler (
    KategoriID INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAdi NVARCHAR(50) NOT NULL UNIQUE,
    Aciklama NVARCHAR(200) NULL
);


CREATE TABLE Tedarikciler (
    TedarikciID INT IDENTITY(1,1) PRIMARY KEY,
    TedarikciAdi NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(15) NOT NULL,
    Eposta NVARCHAR(100) NULL,
    Adres NVARCHAR(250) NULL
);


CREATE TABLE Urunler (
    UrunID INT IDENTITY(1,1) PRIMARY KEY,
    Barkod NVARCHAR(30) NOT NULL UNIQUE,
    UrunAdi NVARCHAR(150) NOT NULL,
    KategoriID INT NOT NULL FOREIGN KEY REFERENCES Kategoriler(KategoriID),
    TedarikciID INT NOT NULL FOREIGN KEY REFERENCES Tedarikciler(TedarikciID),
    Fiyat DECIMAL(10,2) NOT NULL CHECK (Fiyat >= 0),
    StokMiktari INT NOT NULL CHECK (StokMiktari >= 0),
    KritikStokSeviyesi INT NOT NULL DEFAULT 10 CHECK (KritikStokSeviyesi >= 0)
);


CREATE TABLE Musteriler (
    MusteriID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Telefon NVARCHAR(15) NOT NULL,
    Eposta NVARCHAR(100) NULL,
    KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);


CREATE TABLE Satislar (
    SatisID INT IDENTITY(1,1) PRIMARY KEY,
    MusteriID INT NOT NULL FOREIGN KEY REFERENCES Musteriler(MusteriID),
    SatisTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    ToplamTutar DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (ToplamTutar >= 0)
);

/*Satış Detayları Tablosu (Satislar ve Urunler ile ilişkili)*/
CREATE TABLE SatisDetaylari (
    SatisDetayID INT IDENTITY(1,1) PRIMARY KEY,
    SatisID INT NOT NULL FOREIGN KEY REFERENCES Satislar(SatisID),
    UrunID INT NOT NULL FOREIGN KEY REFERENCES Urunler(UrunID),
    Adet INT NOT NULL CHECK (Adet > 0),
    BirimFiyat DECIMAL(10,2) NOT NULL CHECK (BirimFiyat >= 0),
    SatirToplami DECIMAL(12,2) NOT NULL CHECK (SatirToplami >= 0)
);
GO