USE GlowStoreDB;
GO


INSERT INTO Kategoriler (KategoriAdi, Aciklama) VALUES
(N'Cilt Bakımı', N'Serumlar, nemlendiriciler, tonikler ve yüz temizleyiciler'),
(N'Makyaj', N'Ruj, fondöten, maskara, allık ve far paletleri'),
(N'Parfüm', N'Kadın, erkek ve unisex parfümler'),
(N'Saç Bakımı', N'Şampuan, saç maskesi, bakım yağları ve serumlar'),
(N'Vücut Bakımı', N'Vücut losyonları, peelingler ve duş jelleri'),
(N'Güneş Koruyucu', N'Yüz ve vücut için yüksek korumalı güneş kremleri'),
(N'Makyaj Aksesuarları', N'Fırça setleri, süngerler ve makyaj çantaları'),
(N'Dudak Bakımı', N'Dudak balmları, yağları ve peeling ürünleri');


INSERT INTO Tedarikciler (TedarikciAdi, Telefon, Eposta, Adres) VALUES
(N'Luxe Kozmetik Dağıtım', N'02125551122', N'iletisim@luxekozmetik.com', N'Şişli, İstanbul'),
(N'Aura Beauty Tedarik', N'02324443322', N'satis@aurabeauty.com', N'Alsancak, İzmir'),
(N'Velvet Parfümeri A.Ş.', N'03123334455', N'info@velvetparfum.com', N'Çankaya, Ankara'),
(N'Botanica Doğal Bakım', N'02422226677', N'siparis@botanica.com', N'Muratpaşa, Antalya'),
(N'GlowLine İthalat Ltd.', N'02167778899', N'destek@glowline.com', N'Kadıköy, İstanbul'),
(N'PureSkin Dermokozmetik', N'02243332211', N'info@pureskin.com', N'Nilüfer, Bursa'),
(N'SilkTouch Aksesuar', N'02126665544', N'satis@silktouch.com', N'Beşiktaş, İstanbul'),
(N'Essence Kozmetik Grubu', N'02328889900', N'bayi@essencegrup.com', N'Bornova, İzmir');


INSERT INTO Urunler (Barkod, UrunAdi, KategoriID, TedarikciID, Fiyat, StokMiktari, KritikStokSeviyesi) VALUES
(N'869000100001', N'Hyaluronik Asit Nem Serumu 30ml', 1, 1, 450.00, 25, 10),
(N'869000100002', N'Velvet Matte Ruj - Warm Rose', 2, 2, 320.00, 8, 10),         -- Kritik stok
(N'869000100003', N'Vanilla Bloom Eau de Parfum 50ml', 3, 3, 1250.00, 15, 5),
(N'869000100004', N'C Vitamini Aydınlatıcı Serum 30ml', 1, 6, 580.00, 4, 10),    -- Kritik stok
(N'869000100005', N'Silk Finish Likit Fondöten 30ml', 2, 5, 690.00, 30, 10),
(N'869000100006', N'Volume Boost Siyah Maskara', 2, 2, 290.00, 18, 8),
(N'869000100007', N'Amber Oud Intense EDP 100ml', 3, 3, 2850.00, 6, 5),          -- En pahalı ürün
(N'869000100008', N'Argan Özlü Onarıcı Saç Maskesi 250ml', 4, 4, 380.00, 22, 10),
(N'869000100009', N'Keratin Saç Bakım Yağı 100ml', 4, 1, 520.00, 3, 8),          -- Kritik stok
(N'869000100010', N'Shea Butter Besleyici Vücut Losyonu', 5, 4, 275.00, 40, 10),
(N'869000100011', N'SPF 50+ Leke Karşıtı Yüz Güneş Kremi', 6, 6, 410.00, 12, 10),
(N'869000100012', N'Soft Peach Likit Allık', 2, 2, 350.00, 5, 10),               -- Kritik stok
(N'869000100013', N'Niacinamide Gözenek Sıkılaştırıcı Tonik 200ml', 1, 6, 340.00, 28, 10),
(N'869000100014', N'Retinol Gece Bakım Kremi 50ml', 1, 1, 720.00, 7, 10),        -- Kritik stok
(N'869000100015', N'Satin Glow Aydınlatıcı Palet', 2, 5, 490.00, 16, 8),
(N'869000100016', N'Waterproof Siyah Eyeliner', 2, 8, 240.00, 35, 10),
(N'869000100017', N'Nude Harmony 12li Far Paleti', 2, 5, 850.00, 14, 6),
(N'869000100018', N'Rose Musk Eau de Parfum 50ml', 3, 3, 1450.00, 9, 5),
(N'869000100019', N'Citrus Breeze Vücut Spreyi 150ml', 5, 8, 260.00, 32, 10),
(N'869000100020', N'Biotin Dökülme Karşıtı Şampuan 400ml', 4, 4, 310.00, 26, 10),
(N'869000100021', N'Kahve Özlü Vücut Peelingi 300ml', 5, 4, 295.00, 19, 10),
(N'869000100022', N'Aloe Vera Yatıştırıcı Güneş Sonrası Jel', 6, 6, 220.00, 24, 8),
(N'869000100023', N'Profesyonel 8li Makyaj Fırça Seti', 7, 7, 640.00, 4, 8),     -- Kritik stok
(N'869000100024', N'Dudak Peelingi & Balm İkili Set', 8, 8, 280.00, 20, 10),
(N'869000100025', N'Çift Fazlı Göz Makyaj Temizleyici 150ml', 1, 1, 210.00, 34, 10);

UPDATE dbo.Urunler
SET GorselYolu = N'urun' + CAST(UrunID AS NVARCHAR(10)) + N'.jpeg'
WHERE UrunID BETWEEN 1 AND 25;


INSERT INTO Musteriler (Ad, Soyad, Telefon, Eposta, KayitTarihi) VALUES
(N'Selin', N'Yılmaz', N'05321112233', N'selin.yilmaz@mail.com', '2026-09-01 10:00:00'),
(N'Deniz', N'Kaya', N'05442223344', N'deniz.kaya@mail.com', '2026-09-15 11:30:00'),
(N'Zeynep', N'Demir', N'05353334455', N'zeynep.demir@mail.com', '2026-09-28 14:00:00'),
(N'Ece', N'Şahin', N'05054445566', N'ece.sahin@mail.com', '2026-10-10 09:45:00'),
(N'Melis', N'Çelik', N'05305556677', N'melis.celik@mail.com', '2026-10-20 16:20:00'),
(N'Beren', N'Aydın', N'05426667788', N'beren.aydin@mail.com', '2026-10-25 12:10:00'),
(N'Kaan', N'Öztürk', N'05337778899', N'kaan.ozturk@mail.com', '2026-11-10 13:00:00'),
(N'İpek', N'Arslan', N'05078889900', N'ipek.arslan@mail.com', '2026-11-15 15:30:00'),
(N'Defne', N'Koç', N'05369990011', N'defne.koc@mail.com', '2026-11-25 10:15:00'),
(N'Ceren', N'Kurt', N'05451110022', N'ceren.kurt@mail.com', '2026-12-03 17:00:00'),
(N'Buse', N'Özdemir', N'05382221133', N'buse.ozdemir@mail.com', '2026-12-10 11:40:00'),
(N'Emre', N'Yıldız', N'05063332244', N'emre.yildiz@mail.com', '2026-12-12 14:25:00'),
(N'Duru', N'Aksoy', N'05394443355', N'duru.aksoy@mail.com', '2026-12-13 12:00:00'),
(N'Sude', N'Polat', N'05415554466', N'sude.polat@mail.com', '2026-12-14 16:10:00'),
(N'Mert', N'Korkmaz', N'05346665577', N'mert.korkmaz@mail.com', '2026-12-14 18:30:00');


INSERT INTO Satislar (MusteriID, SatisTarihi, ToplamTutar) VALUES
(1,  '2026-09-12 13:15:00', 1220.00),
(2,  '2026-09-25 16:40:00', 1770.00),
(3,  '2026-10-04 11:20:00', 1510.00),
(1,  '2026-10-15 15:05:00', 3570.00),
(4,  '2026-10-21 17:30:00', 1380.00),
(5,  '2026-10-29 14:10:00', 1120.00),
(6,  '2026-11-03 12:45:00', 1490.00),
(1,  '2026-11-11 18:00:00', 2240.00),
(7,  '2026-11-18 10:50:00', 2010.00),
(8,  '2026-11-24 16:20:00', 1040.00),
(9,  '2026-12-01 13:35:00', 1190.00),
(2,  '2026-12-05 15:45:00', 1680.00),
(10, '2026-12-09 17:15:00', 2230.00),
(1,  SYSDATETIME(),         2150.00), -- Bugünkü satış 1
(11, SYSDATETIME(),          920.00); -- Bugünkü satış 2


INSERT INTO SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat, SatirToplami) VALUES
(1,  1,  2, 450.00,  900.00),
(1,  2,  1, 320.00,  320.00),
(2,  3,  1, 1250.00, 1250.00),
(2,  19, 2, 260.00,  520.00),
(3,  5,  1, 690.00,  690.00),
(3,  6,  2, 290.00,  580.00),
(3,  16, 1, 240.00,  240.00),
(4,  7,  1, 2850.00, 2850.00),
(4,  14, 1, 720.00,  720.00),
(5,  8,  2, 380.00,  760.00),
(5,  20, 2, 310.00,  620.00),
(6,  10, 3, 275.00,  825.00),
(6,  21, 1, 295.00,  295.00),
(7,  17, 1, 850.00,  850.00),
(7,  23, 1, 640.00,  640.00),
(8,  1,  3, 450.00,  1350.00),
(8,  13, 2, 340.00,  680.00),
(8,  25, 1, 210.00,  210.00),
(9,  18, 1, 1450.00, 1450.00),
(9,  24, 2, 280.00,  560.00),
(10, 11, 2, 410.00,  820.00),
(10, 22, 1, 220.00,  220.00),
(11, 12, 2, 350.00,  700.00),
(11, 15, 1, 490.00,  490.00),
(12, 4,  2, 580.00,  1160.00),
(12, 9,  1, 520.00,  520.00),
(13, 1,  2, 450.00,  900.00),
(13, 5,  1, 690.00,  690.00),
(13, 2,  2, 320.00,  640.00),
(14, 1,  2, 450.00,  900.00),
(14, 3,  1, 1250.00, 1250.00),
(15, 6,  1, 290.00,  290.00),
(15, 12, 1, 350.00,  350.00),
(15, 24, 1, 280.00,  280.00);
GO