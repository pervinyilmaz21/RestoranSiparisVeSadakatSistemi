# P40 – Restoran Sipariş ve Sadakat Sistemi

Küçük restoranlar için menü, sipariş, ödeme ve puan tabanlı sadakat programını tek bir yerde yöneten Windows masaüstü uygulaması.

**Hazırlayan:** Pervin YILMAZ · Bilgisayar Uygulamaları I dersi projesi

## Özellikler

| Modül | Açıklama |
|---|---|
| Kullanıcı yönetimi | Kayıt, giriş, şifre sıfırlama; şifreler SHA256 ile özetlenerek saklanır |
| Roller | **Yönetici** ve **Müşteri**; her rol kendi panelini görür, yönetici ekranları kod içinde de korunur |
| Menü yönetimi | Kategori ve ürün ekleme/güncelleme; siparişte kullanılmış ürün silinmez, pasife alınır |
| Sipariş / sepet | Sepete ürün ekleme, sipariş tamamlama, sipariş durumu (Ödendi → Hazırlanıyor → Servis Edildi) |
| QR ile masa siparişi | Her masanın gizli anahtarlı QR kodu; QR okutularak masaya sipariş verilir |
| Sadakat puanı | Her 10 TL'ye 1 puan; **100 puan = 10 TL** indirim (en fazla sepetin %50'si) |
| Ödeme | Simüle edilmiş kart ödemesi (gerçek para çekilmez) |
| Bildirim | Sipariş sonrası müşteriye e-posta (Mailtrap test kutusu) |
| Yapay zekâ önerisi | Geçmiş siparişlere göre kişisel ürün ve kampanya önerisi (Google Gemini) |
| Satış raporu | Tarih aralığına göre ciro, en çok satanlar, sadakat metrikleri, grafikler ve CSV dışa aktarma |

## Teknolojiler

- C# – .NET Framework 4.7.2, Windows Forms
- Microsoft SQL Server Express
- Entity Framework 6.5.2 (Code First + Migrations)
- NuGet paketleri: EntityFramework 6.5.2, Newtonsoft.Json 13.0.4, ZXing.Net 0.16.11
- Visual Studio, Git & GitHub

## Kurulum

### 1. Gereksinimler
- Windows 10/11
- Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü)
- SQL Server Express (örnek adı: `SQLEXPRESS`)

### 2. Projeyi açma
1. Depoyu klonlayın veya ZIP olarak indirin.
2. `RestoranSiparisVeSadakatSistemi.slnx` dosyasını Visual Studio ile açın.
3. **Build → Rebuild Solution**. NuGet paketleri ilk derlemede otomatik indirilir (gerekirse Solution'a sağ tık → *Restore NuGet Packages*).

### 3. Veritabanı
Bağlantı adresi `Data/AppDbContext.cs` içindedir:
```
Server=.\SQLEXPRESS;Database=RestoranSiparisDb;Trusted_Connection=True;
```
Uygulama ilk açıldığında veritabanını **otomatik oluşturur** ve tüm migration'ları uygular. İsterseniz Visual Studio'da *Package Manager Console* üzerinden elle de uygulayabilirsiniz:
```
Update-Database
```
SQL Server örneğinizin adı farklıysa bağlantı adresindeki `.\SQLEXPRESS` kısmını değiştirin.

### 4. Ortam değişkenleri (isteğe bağlı)
API anahtarları **kodda yer almaz**; Windows kullanıcı ortam değişkenlerinden okunur. Tanımlamak için: *Başlat → "ortam değişkenleri" → Hesabınız için ortam değişkenlerini düzenleyin → Yeni*. Tanımladıktan sonra Visual Studio'yu kapatıp yeniden açın.

| Değişken | Ne için | Tanımlı değilse |
|---|---|---|
| `GEMINI_API_KEY` | Yapay zekâ önerisi (Google AI Studio ücretsiz anahtarı) | Kural tabanlı yedek öneri gösterilir |
| `GEMINI_MODEL` | Kullanılacak model (varsayılan: `gemini-3.5-flash-lite`) | Varsayılan model kullanılır |
| `MAILTRAP_API_TOKEN` | E-posta bildirimi (Mailtrap Email Sandbox) | E-posta gönderilmez, sipariş yine kaydedilir |
| `MAILTRAP_INBOX_ID` | Mailtrap test kutusunun numarası | E-posta gönderilmez |

Uygulamanın temel işlevleri (sipariş, ödeme, puan, rapor) bu değişkenler olmadan da çalışır.

## Kullanım

### Varsayılan yönetici hesabı
Veritabanı oluşturulurken otomatik eklenir:

| E-posta | Şifre |
|---|---|
| `yonetici@restoran.test` | `Yonetici123!` |

> Gerçek kullanımda ilk girişten sonra bu şifrenin değiştirilmesi önerilir.

Müşteri hesabı için giriş ekranındaki **KAYIT OL** butonunu kullanın.

### Test kartları (simüle ödeme)
| Kart numarası | Sonuç |
|---|---|
| `4111 1111 1111 1111` | Ödeme başarılı |
| `4000 0000 0000 0002` | Ödeme reddedilir |
| `4000 0000 0000 0119` | Zaman aşımı |

### Örnek akış
1. Yönetici olarak giriş yapın → **Masa Yönetimi**'nden masa ekleyin ve QR kodunu kaydedin.
2. Çıkış yapıp müşteri olarak giriş yapın → **QR İLE SİPARİŞ VER** → kaydettiğiniz QR resmini seçin.
3. Sepete ürün ekleyin; puanınız yeterliyse **Puan kullan** ile indirim alın.
4. Test kartıyla siparişi tamamlayın → Müşteri Paneli'nde sipariş ve puan hareketlerini görün.
5. Yönetici olarak **Satış Raporu**'nu açın.

## Proje yapısı

```
RestoranSiparisVeSadakatSistemi/
├── Models/        Varlık sınıfları (Musteri, Urun, Kategori, Siparis, SiparisDetay, PuanHareket, Odeme, Masa)
├── Data/          AppDbContext (veritabanı bağlantısı ve ilişki ayarları)
├── Migrations/    Veritabanı şeması değişiklikleri ve başlangıç verisi (Seed)
├── Services/      İş kuralları (Oturum, Puan, Ödeme, Bildirim, Öneri, Masa/QR, Rapor)
├── *Form.cs       Ekranlar (Giriş, Kayıt, Ürün Yönetimi, Sipariş, Masa, Rapor, Müşteri Paneli, QR Sipariş)
└── Program.cs     Başlangıç; veritabanını son migration'a günceller
docs/
├── teknik-dokuman.md
└── ER-Diyagrami-Hafta3.pdf
```

Ayrıntılı mimari ve veritabanı açıklaması: [docs/teknik-dokuman.md](docs/teknik-dokuman.md)

İlk veri modeli (Hafta 3, dbdiagram.io): [docs/ER-Diyagrami-Hafta3.pdf](docs/ER-Diyagrami-Hafta3.pdf)

## Haftalık İlerleme
| Hafta | Konu | Yapılanlar |
|---|---|---|
| 3 | Kurulum ve Veri Modeli | Proje iskeleti, klasör yapısı, GitHub deposu, ER diyagramı |
| 4 | Veritabanı ve Veri Erişimi | Tablolar, ilişkiler, kısıtlar, örnek veri, CRUD işlemleri |
| 5 | Kullanıcı Yönetimi | Kayıt/giriş, parola hash'leme, şifre sıfırlama, rol tabanlı erişim |
| 6 | Menü Yönetimi | Kategori ve ürün modeli, fiyat, ürün uygunluğu, doğrulama |
| 7 | Sipariş ve Sadakat Puanı | Sipariş/sepet ekranı, sipariş detayları, puan hesaplama ve puan hareketleri |
| 8 | Vize: Ara Sürüm | Modüllerin uçtan uca birleştirilmesi, hata düzeltmeleri, otomatik veritabanı güncelleme, exe |
| 9 | Ödeme ve Bildirim | Simüle kart ödemesi (Odeme tablosu), Mailtrap ile e-posta bildirimi, API anahtarlarının ortam değişkenlerine taşınması |
| 10 | Yapay Zekâ Bileşeni | Gemini ile kişisel ürün ve kampanya önerisi, çıktı doğrulama, yedek öneri |
| 11 | Masa QR Sipariş | Masa tablosu, QR üretme/okuma (ZXing.Net), QR ile sipariş, masa ve sipariş durumları |
| 12 | Satış Raporu | Ciro ve sadakat metrikleri, grafikler, CSV dışa aktarma, veri tutarlılık kontrolü |
| 13 | Test ve Hata Ayıklama | Yönetici/müşteri rolleri ve panelleri, puanla indirim, uçtan uca test, 7 hata düzeltmesi |
| 14 | Dokümantasyon | README, teknik doküman, arayüz düzenlemeleri, Release sürümü |
| 15 | Final Sürüm | Son kontroller, v1.0 sürümü, demo ve sunum hazırlığı |

## Güvenlik ve gizlilik
- Şifreler düz metin olarak saklanmaz (SHA256 özet).
- API anahtarları kodda ve depoda yoktur; ortam değişkenlerinde tutulur.
- Yapay zekâya müşterinin adı veya e-postası gönderilmez; yalnızca menü ve ürün adetleri gönderilir.
- Ödeme simülasyondur; gerçek kart bilgisi girilmemelidir.

## Bilinen sınırlamalar
- Ödeme gerçek bir ödeme sağlayıcısına bağlı değildir.
- E-postalar gerçek adreslere değil Mailtrap test kutusuna gider.
- Hafta 13'te düzeltilen ürün silme hatasından önce silinmiş eski sipariş satırları geri getirilemez; bu yüzden eski tarihleri kapsayan satış raporunda veri uyarısı görülebilir.
