# Teknik Doküman – Restoran Sipariş ve Sadakat Sistemi

Pervin YILMAZ · Bilgisayar Uygulamaları I

## 1. Genel bakış
Uygulama, C# Windows Forms ile yazılmış bir masaüstü programıdır. Veriler SQL Server Express'te tutulur; veritabanına Entity Framework 6 (Code First) ile erişilir. Uygulama açılırken `Program.cs`, veritabanını `MigrateDatabaseToLatestVersion` ile en son migration'a günceller; veritabanı yoksa oluşturur ve varsayılan yönetici hesabını ekler.

## 2. Mimari (katmanlar)

```
Ekranlar (Forms)  →  Servisler (Services)  →  Veri erişimi (Data/AppDbContext)  →  SQL Server
                                   ↘  Dış servisler: Google Gemini (öneri), Mailtrap (e-posta)
```

| Katman | Görev | Örnek |
|---|---|---|
| **Models** | Tabloları temsil eden sınıflar | `Siparis`, `Urun`, `Musteri` |
| **Data** | Veritabanı bağlantısı, ilişki ve silme kuralları | `AppDbContext` |
| **Migrations** | Şema değişiklikleri ve başlangıç verisi | `Configuration.Seed` (yönetici hesabı) |
| **Services** | İş kuralları; ekrandan bağımsız | `PuanServisi`, `RaporServisi` |
| **Forms** | Kullanıcı arayüzü | `SiparisYonetimForm`, `MusteriPanelForm` |

Hesaplamalar servislerde tutulduğu için ekran kodu sade kalır ve kurallar tek yerden değiştirilebilir.

## 3. Veritabanı

### 3.1 Tablolar
| Tablo | Önemli alanlar | Açıklama |
|---|---|---|
| Musteri | MusteriID, AdSoyad, Eposta, SifreHash, **Rol**, Toplampuan | Kullanıcılar (Yönetici / Müşteri) |
| Kategori | KategoriID, KategoriAdi | Menü kategorileri |
| Urun | UrunID, KategoriID, UrunAdi, Fiyat, **AktifMi** | Menü ürünleri |
| Masa | MasaID, MasaNo (benzersiz), QrAnahtari, Durum, AktifMi | Restoran masaları |
| Siparis | SiparisID, MusteriID, MasaID, Tarih, ToplamTutar, Durum, KazanilanPuan, KullanilanPuan, IndirimTutari | Siparişler (masa boşsa kasa siparişi) |
| SiparisDetay | DetayID, SiparisID, UrunID, Adet, BirimFiyat | Siparişteki ürün satırları |
| PuanHareket | HareketID, MusteriID, SiparisID, Puan, Tarih | Kazanılan (+) ve harcanan (−) puanlar |
| Odeme | OdemeID, SiparisID, Tutar, Durum, IslemNo, HataMesaji | Ödeme denemeleri |

### 3.2 İlişkiler (ER diyagramı)

```mermaid
erDiagram
    MUSTERI ||--o{ SIPARIS : verir
    MUSTERI ||--o{ PUANHAREKET : sahiptir
    KATEGORI ||--o{ URUN : icerir
    MASA |o--o{ SIPARIS : "QR ile"
    SIPARIS ||--|{ SIPARISDETAY : icerir
    URUN ||--o{ SIPARISDETAY : "satılır"
    SIPARIS ||--o{ PUANHAREKET : "puan üretir"
    SIPARIS ||--o{ ODEME : "ödenir"
```

Bu diyagram veritabanının **güncel** hâlidir. Hafta 3'te dbdiagram.io ile hazırladığım ilk tasarım [ER-Diyagrami-Hafta3.pdf](ER-Diyagrami-Hafta3.pdf) dosyasındadır. İlk tasarımdan bu yana yapılan başlıca değişiklikler:
- **Musteri:** Ad ve Soyad tek alan oldu (AdSoyad); Eposta, SifreHash ve Rol eklendi (giriş, şifre güvenliği, roller).
- **Urun:** Aciklama ve AktifMi eklendi (menüde gösterme / pasife alma).
- **Siparis:** MasaID, Durum, KazanilanPuan, KullanilanPuan ve IndirimTutari eklendi.
- **Yeni tablolar:** Odeme (Hafta 9) ve Masa (Hafta 11).

### 3.3 Veri bütünlüğü kuralları
- `SiparisDetay → Urun` ve `PuanHareket → Siparis` ilişkilerinde **zincirleme silme kapalıdır**. Böylece bir ürün silinince geçmiş satışlar kaybolmaz (Hafta 13 hata düzeltmesi).
- Siparişte kullanılmış ürün uygulamada silinmez, `AktifMi = false` yapılır; pasif ürünler sipariş ekranında listelenmez.
- Masa numarası benzersizdir (`[Index(IsUnique = true)]`).
- Para alanları `decimal(18,2)`.

### 3.4 Migration geçmişi
| Migration | Değişiklik |
|---|---|
| IlkKurulum | Temel tablolar |
| KullaniciGuncelleme | Kullanıcı alanları |
| MenuVeUrunEkleme, UrunAlanlariGuncelleme | Kategori/ürün alanları |
| SiparisModelGuncelleme, MusteriModelGuncelleme | Sipariş ve müşteri alanları |
| OdemeTablosu | Odeme tablosu |
| MasaTablosu | Masa tablosu, siparişe masa bağlantısı |
| Hafta13_UrunKorumaVePuanIndirimi | Zincirleme silmenin kaldırılması, puan indirimi alanları |

## 4. Servisler ve iş kuralları

| Servis | Sorumluluk |
|---|---|
| `Oturum`, `YetkiServisi` | Giriş yapan kullanıcı ve rolü; yöneticilik ve "kendi adına sipariş" kontrolü |
| `PuanServisi` | Puan kazanma ve harcama kuralları |
| `OdemeServisi` | Simüle kart ödemesi (test kartlarına göre başarılı / reddedildi / zaman aşımı) |
| `BildirimServisi` | Mailtrap API ile sipariş e-postası |
| `OneriServisi` | Gemini ile kişisel öneri; çıktı doğrulama ve kural tabanlı yedek |
| `MasaServisi` | Masa ekleme, QR üretme/okuma/doğrulama, sipariş durumu ilerletme |
| `RaporServisi` | Tarih aralığına göre toplulaştırma ve veri tutarlılığı kontrolü |

### 4.1 Sadakat puanı
- Kazanma: ödenen (indirimli) tutarın her **10 TL**'si için 1 puan.
- Harcama: **100 puan = 10 TL**, 100'ün katları hâlinde.
- Sınır: indirim sepet tutarının en fazla **%50**'si olabilir; 100 puanın altındaki bakiye kullanılamaz.
- Her işlem `PuanHareket` tablosuna (+ veya −) yazılır.

### 4.2 Roller ve yetki
| Ekran | Yönetici | Müşteri |
|---|---|---|
| Ürün Yönetimi, Masa Yönetimi, Satış Raporu | ✔ | ✘ (açılırsa uyarı verip kapanır) |
| Sipariş ekranı | Tüm müşteriler adına | Yalnızca kendi adına |
| Müşteri Paneli (siparişlerim, puanlarım, öneri) | – | ✔ |

### 4.3 QR ile sipariş
QR metni `RSS-MASA|MasaID|GizliAnahtar` biçimindedir. Okunan metin veritabanındaki masa ve anahtarla karşılaştırılır; pasif masa, yanlış biçim veya eşleşmeyen anahtar reddedilir. QR yenilenince eski QR geçersiz olur.

### 4.4 Yapay zekâ önerisi
- Gemini'ye yalnızca **menü** ve müşterinin **ürün adetleri** gönderilir (ad, e-posta, telefon gönderilmez).
- Gelen cevap doğrulanır: yalnızca menüdeki ürünler kabul edilir, en fazla 3 öneri; kampanya metninde yüzde indirim, bedava veya hediye vaadi varsa reddedilir.
- Anahtar yoksa veya servis hata verirse kural tabanlı yedek öneri gösterilir.

## 5. Güvenlik
- Şifreler SHA256 ile özetlenir (`SifreYardimcisi`).
- API anahtarları ortam değişkenlerindedir (`GEMINI_API_KEY`, `MAILTRAP_API_TOKEN`, `MAILTRAP_INBOX_ID`); kodda ve GitHub'da yoktur.
- Yetki kontrolü yalnızca buton gizleme değildir; ekran açılırken ve sipariş kaydedilirken kodda tekrar yapılır.

## 6. Test
Hafta 13'te uygulama elle, uçtan uca test edildi (11 senaryo: roller, ürün pasife alma, QR sipariş, puanla indirim, ödeme, puan hareketleri, rapor, yapay zekâ önerisi). Bulunan 7 hata düzeltildi; ayrıntılar Hafta 13 test raporundadır.
