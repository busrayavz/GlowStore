# GlowStore — Kozmetik Mağazası Yönetim Otomasyonu

**GlowStore** (`GlowStoreDB`), Veri Tabanı Yönetim Sistemleri (VTYS) dersi final projesi kapsamında geliştirilmiş; **SQL Server (T-SQL)** veritabanı mimarisi ve **C# Windows Forms (.NET Framework 4.7.2)** masaüstü arayüzü ile tam entegre çalışan bir kozmetik mağazası yönetim ve satış otomasyonudur.

---

## Proje Özellikleri ve VTYS Gereksinimleri

- **İlişkisel Veritabanı Tasarımı (8 Tablo):** Tüm tablolar Foreign Key kısıtları ve `CHECK` / `UNIQUE` doğrulamalarıyla birbirine bağlıdır.
- **%100 Stored Procedure Mimarisi:** Tüm CRUD (Listeleme, Ekleme, Güncelleme, Silme), arama/filtreleme, stok güncelleme, işlem logu sorgulama, dashboard özeti ve raporlama işlemleri Stored Procedure'ler üzerinden yürütülür.
- **Transaction Yönetimi:** Satış kalemi ekleme, güncelleme ve silme prosedürleri `BEGIN TRANSACTION / COMMIT / ROLLBACK` bloklarıyla stok düşümü/iadesi ve fiş toplamı tutarlılığını atomik olarak sağlar.
- **Trigger (Tetikleyici) & Audit Log Desteği:** `trg_Urunler_KritikStokKontrol` tetikleyicisi kritik stok uyarılarını `KritikStokLog` ve `IslemLoglari` tablolarına kaydeder; `trg_Urunler_IslemLog` tetikleyicisi ile satış Stored Procedure'leri tüm ürün CRUD ve satış hareketlerini otomatik olarak `IslemLoglari` tablosuna işler.
- **Performans İndeksleme (Indexing):** Sık sorgulanan yabancı anahtar, ürün adı, satış tarihi ve işlem logu sütunları üzerinde 9 adet `NONCLUSTERED INDEX` tanımlıdır.
- **Özel Raporlama ve Analiz Merkezi:** En pahalı ürün, en çok ürün alan müşteriler, en çok satılan ürünler, kategori bazlı ciro, kritik stoktakiler, tarih aralıklı satış analizi, hiç satılmayan ürünler ve tedarikçi bazlı stok özeti raporları ile CSV dışa aktarım desteği.
- **Görsel Arayüz:** "Old Money" Derin Bordo & Şampanya (`#58111A`, `#4A1219`, `#F8F2EC`, `#FFFBF7`, `#C5A059`) renk paletiyle, yuvarlatılmış özel kontroller (`ModernControls.cs`), ürün görseli desteği (`ProductImages/`) ve tek pencere (`FormGetir`) mimarisiyle tasarlanmış modern Windows Forms arayüzü.

---

## Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| **Veritabanı** | Microsoft SQL Server (T-SQL) |
| **Veri Erişimi** | ADO.NET (`System.Data.SqlClient`), `System.Configuration.ConfigurationManager` |
| **Masaüstü Arayüz** | C# Windows Forms (.NET Framework 4.7.2) |
| **IDE & Araçlar** | Visual Studio, SQL Server Management Studio (SSMS) |

---

## Veritabanı Mimarisi ve ER Diyagramı

Veritabanında birbiriyle ilişkili **8 tablo** yer almaktadır:

1. **`Kategoriler`** — Kozmetik ürün kategorileri (`KategoriID` PK, `KategoriAdi` UNIQUE)
2. **`Tedarikciler`** — Ürün tedarikçi firma bilgileri (`TedarikciID` PK)
3. **`Urunler`** — Barkod (`UNIQUE`), fiyat, stok miktarı, kritik stok seviyesi ve ürün fotoğrafı dosya adı (`GorselYolu` `NVARCHAR(255) NULL`, `KategoriID` FK, `TedarikciID` FK)
4. **`Musteriler`** — Mağaza müşteri kayıtları (`MusteriID` PK)
5. **`Satislar`** — Satış fiş başlıkları ve toplam tutar (`MusteriID` FK)
6. **`SatisDetaylari`** — Satış fişi ürün kalemleri (`SatisID` FK, `UrunID` FK)
7. **`KritikStokLog`** — Trigger tarafından üretilen kritik stok uyarı geçmişi (`UrunID` FK `ON DELETE CASCADE`)
8. **`IslemLoglari`** — Ürün CRUD, satış hareketleri ve kritik stok olaylarının otomatik denetim (audit) kayıtları (`LogID` PK, `UrunID` FK `ON DELETE SET NULL`, `SatisID` FK `ON DELETE SET NULL`)

### ER / Database Diyagramı

![GlowStoreDB ER Diyagramı](Gorseller/ER_Diyagrami.png)

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : "KategoriID"
    Tedarikciler ||--o{ Urunler : "TedarikciID"
    Urunler ||--o{ KritikStokLog : "UrunID (CASCADE)"
    Musteriler ||--o{ Satislar : "MusteriID"
    Satislar ||--o{ SatisDetaylari : "SatisID"
    Urunler ||--o{ SatisDetaylari : "UrunID"
    Urunler ||--o{ IslemLoglari : "UrunID (SET NULL)"
    Satislar ||--o{ IslemLoglari : "SatisID (SET NULL)"
    Urunler {
        int UrunID PK
        nvarchar Barkod
        nvarchar UrunAdi
        int KategoriID FK
        int TedarikciID FK
        decimal Fiyat
        int StokMiktari
        int KritikStokSeviyesi
        nvarchar GorselYolu
    }
    IslemLoglari {
        int LogID PK
        datetime Tarih
        nvarchar Kullanici
        nvarchar IslemTuru
        nvarchar TabloAdi
        nvarchar Aciklama
        int UrunID FK
        int SatisID FK
    }
```

### Stored Procedure, Trigger ve Index Yapısı

- **CRUD Prosedürleri (`SQL/03_Stored_Procedures.sql`):**
  - `sp_Kategoriler_{Listele|Ekle|Guncelle|Sil}`
  - `sp_Tedarikciler_{Listele|Ekle|Guncelle|Sil|Ara}`
  - `sp_Urunler_{Listele|Ekle|Guncelle|Sil|Ara|StokGuncelle}`
  - `sp_Musteriler_{Listele|Ekle|Guncelle|Sil|Ara}`
  - `sp_Satislar_{Listele|Ekle|Guncelle|Sil|Filtrele}`
  - `sp_SatisDetaylari_{Listele|Ekle|Guncelle|Sil}`
- **Trigger, Index ve Rapor Prosedürleri (`SQL/04_Trigger_Index_Raporlar.sql` & `SQL/06_IslemLoglari.sql`):**
  - **Triggerlar:** `dbo.trg_Urunler_KritikStokKontrol` (`AFTER INSERT, UPDATE` on `dbo.Urunler`) ve `dbo.trg_Urunler_IslemLog` (`AFTER INSERT, UPDATE, DELETE` on `dbo.Urunler`)
  - **Indexler:** `IX_Urunler_UrunAdi`, `IX_Urunler_KategoriID`, `IX_Urunler_TedarikciID`, `IX_Satislar_MusteriID`, `IX_Satislar_SatisTarihi`, `IX_SatisDetaylari_SatisID`, `IX_SatisDetaylari_UrunID`, `IX_IslemLoglari_Tarih`, `IX_IslemLoglari_IslemTuru`
  - **Özel Analiz, Log & Rapor Prosedürleri:** `sp_Dashboard_Ozet`, `sp_KritikStokLog_Listele`, `sp_LoglariListele`, `sp_Rapor_EnPahaliUrun`, `sp_Rapor_EnCokUrunAlanMusteri`, `sp_Rapor_KritikStoktakiUrunler`, `sp_Rapor_EnCokSatilanUrunler`, `sp_Rapor_KategoriBazliSatislar`, `sp_Rapor_TarihAraligiSatislar`, `sp_Rapor_HicSatilmayanUrunler`, `sp_Rapor_TedarikciBazliOzet`

---

## Uygulama Ekran Görüntüleri

### Ana Sayfa (Dashboard)
Toplam ürün, müşteri, kritik stok ve ciro kartları ile hızlı erişim ve özet tablolar:
![Ana Sayfa](Gorseller/Ekran_AnaSayfa.png)

### Ürün Yönetimi
Barkod, kategori ve tedarikçi bağlantılı ürün CRUD işlemleri; arama/filtreleme ve kritik stok satır vurgusu:
![Ürün Yönetimi](Gorseller/Ekran_Urunler.png)

### Kategori Yönetimi
Kategori ekleme, güncelleme, silme (Foreign Key korumalı) ve listeleme:
![Kategori Yönetimi](Gorseller/Ekran_Kategoriler.png)

### Satış ve Kasa (POS)
Müşteri bazlı fiş oluşturma, sepete ürün ekleme/güncelleme/çıkarma, transaction ile otomatik stok düşümü ve fiş toplamı hesaplama:
![Satış ve Kasa](Gorseller/Ekran_Satis.png)

### Stok Takibi ve Trigger Logları
Kritik stoktaki ürünler, hızlı stok girişi ve `trg_Urunler_KritikStokKontrol` tetikleyicisinin oluşturduğu uyarı logları:
![Stok Takibi](Gorseller/Ekran_StokTakibi.png)

### Raporlar ve Analiz Merkezi
8 farklı özel analiz raporu ve tek tıkla CSV dışa aktarım desteği:
![Raporlar](Gorseller/Ekran_Raporlar.png)

### İşlem Logları (Audit Log)
`IslemLoglari` tablosu ve `sp_LoglariListele` üzerinden ürün CRUD, satış işlemleri ve kritik stok uyarılarının tarih sırasıyla (en yeniden eskiye) takip edildiği, işlem türü (`Ekleme`, `Güncelleme`, `Silme`, `Satış`, `Kritik Stok`) rozetleriyle renklendirilmiş filtreleme ve arama ekranı.

---

## Kurulum ve Çalıştırma

### 1. Veritabanını Oluşturma
SQL Server Management Studio (SSMS) veya `sqlcmd` ile `SQL/` klasöründeki betikleri sırayla çalıştırın:
1. `SQL/01_Veritabani_ve_Tablolar.sql`
2. `SQL/02_Ornek_Veriler.sql`
3. `SQL/03_Stored_Procedures.sql`
4. `SQL/04_Trigger_Index_Raporlar.sql`
5. *(Mevcut veritabanını güncelliyorsanız)* `SQL/05_Urunler_GorselYolu_Guncelleme.sql`
6. `SQL/06_IslemLoglari.sql` *(İşlem logları tablosu, trigger güncellemeleri ve `sp_LoglariListele`)*

### 2. Bağlantı Ayarını Kontrol Etme
`GlowStore/GlowStore/App.config` dosyasındaki bağlantı cümlesini kendi SQL Server instance adınıza göre kontrol edin (varsayılan `localhost`):
```xml
<add name="GlowStoreBaglanti"
     connectionString="Data Source=localhost;Initial Catalog=GlowStoreDB;Integrated Security=True;TrustServerCertificate=True"
     providerName="System.Data.SqlClient" />
```

### 3. Uygulamayı Çalıştırma
1. `GlowStore/GlowStore.slnx` çözüm dosyasını Visual Studio ile açın.
2. NuGet paketlerini geri yükleyin (gerekirse) ve **Build / Start (`F5`)** ile uygulamayı başlatın.

---

## Proje Dizin Yapısı

```text
GlowStore/
├── Gorseller/                  # ER Diyagramı ve uygulama ekran görüntüleri
├── ProductImages/              # Ürün kataloğu fotoğrafları (urun1.jpeg - urun25.jpeg)
├── SQL/                        # Tablo DDL, örnek veri, SP, Trigger, Index, Rapor ve Log betikleri
├── GlowStore/                  # Visual Studio çözümü ve C# Windows Forms kaynak kodları
│   └── GlowStore/
│       ├── DbHelper.cs         # Merkezi ADO.NET Stored Procedure & hata yönetimi
│       ├── ImageHelper.cs      # Ürün görseli yükleme ve placeholder yardımcısı
│       ├── ModernControls.cs   # GDI+ yuvarlatılmış panel, buton, arama kutusu kontrolleri
│       ├── TemaHelper.cs       # Old Money Derin Bordo & Şampanya tema yardımcısı
│       ├── FrmAna.cs           # Ana çerçeve form ve modül yönlendirme
│       ├── FrmAnaSayfa.cs      # Dashboard KPI, grafik, ürün thumbnail ve özet tablolar
│       ├── FrmUrunler.cs       # Ürün vitrin/tablo görünümü, görsel seçimi ve CRUD ekranı
│       ├── FrmKategoriler.cs   # Kategori CRUD ekranı
│       ├── FrmTedarikciler.cs  # Tedarikçi CRUD ve arama ekranı
│       ├── FrmMusteriler.cs    # Müşteri CRUD ve arama ekranı
│       ├── FrmSatis.cs         # Satış fişi ve sepet (Master-Detail POS) ekranı
│       ├── FrmStokTakibi.cs    # Stok güncelleme ve Trigger log izleme ekranı
│       ├── FrmRaporlar.cs      # Analiz raporları ve CSV dışa aktarma ekranı
│       └── FrmLoglar.cs        # İşlem Logları (Audit Log) listeleme ve filtreleme ekranı
└── README.md                   # Proje dokümantasyonu
```
