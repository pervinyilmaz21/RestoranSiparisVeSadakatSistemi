using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using RestoranSiparisVeSadakatSistemi.Data;
using RestoranSiparisVeSadakatSistemi.Models;
using ZXing;
using ZXing.QrCode;

namespace RestoranSiparisVeSadakatSistemi.Services
{
    // Hafta 11: işlem sonucunu (başarılı mı + mesaj) taşıyan küçük sınıf
    public class IslemSonucu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; }
    }

    // Hafta 11: QR doğrulamasının sonucu
    public class QrDogrulamaSonucu
    {
        public bool Gecerli { get; set; }
        public int MasaID { get; set; }
        public int MasaNo { get; set; }
        public string Mesaj { get; set; }
    }

    // Hafta 11: Masa QR Sipariş Modülünün çekirdek mantığı ve iş kuralları
    public class MasaServisi
    {
        public const string QrOnEki = "RSS-MASA";      // QR metninin başı: bu restorana ait olduğunu gösterir
        public const string DurumBos = "Boş";
        public const string DurumDolu = "Dolu";

        // Sipariş durumları sırası: sadece ileri gidebilir
        public static readonly string[] SiparisDurumSirasi = { "Ödendi", "Hazırlanıyor", "Servis Edildi" };

        // ---------- QR ÜRETME / OKUMA ----------

        // Her masa için tahmin edilemeyen gizli anahtar üretir (32 karakter)
        public static string YeniAnahtarUret()
        {
            return Guid.NewGuid().ToString("N");
        }

        // QR'a yazılacak metin: RSS-MASA|MasaID|GizliAnahtar
        public static string QrMetniOlustur(Masa masa)
        {
            return QrOnEki + "|" + masa.MasaID + "|" + masa.QrAnahtari;
        }

        // Metinden QR kod resmi üretir (ZXing.Net)
        public static Bitmap QrResmiOlustur(string metin)
        {
            var yazici = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new QrCodeEncodingOptions
                {
                    Width = 300,
                    Height = 300,
                    Margin = 1,
                    CharacterSet = "UTF-8"
                }
            };
            return yazici.Write(metin);
        }

        // QR resmindeki metni okur; okunamazsa null döner
        public static string QrResmiOku(Bitmap resim)
        {
            var okuyucu = new BarcodeReader { AutoRotate = true };
            okuyucu.Options.TryHarder = true;
            okuyucu.Options.PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE };

            Result sonuc = okuyucu.Decode(resim);
            return sonuc?.Text;
        }

        // ---------- İŞ KURALLARI VE DOĞRULAMA ----------

        // Okunan QR metnini doğrular: biçim, masa var mı, aktif mi, gizli anahtar eşleşiyor mu
        public QrDogrulamaSonucu QrDogrula(string qrMetni)
        {
            var sonuc = new QrDogrulamaSonucu { Gecerli = false };

            if (string.IsNullOrWhiteSpace(qrMetni))
            {
                sonuc.Mesaj = "QR kod okunamadı.";
                return sonuc;
            }

            string[] parcalar = qrMetni.Trim().Split('|');
            int masaId;
            if (parcalar.Length != 3 || parcalar[0] != QrOnEki || !int.TryParse(parcalar[1], out masaId))
            {
                sonuc.Mesaj = "Bu QR kod restoranımıza ait değil.";
                return sonuc;
            }

            string anahtar = parcalar[2];

            using (var db = new AppDbContext())
            {
                Masa masa = db.Masalar.Find(masaId);

                if (masa == null)
                {
                    sonuc.Mesaj = "QR koddaki masa bulunamadı.";
                    return sonuc;
                }
                if (masa.QrAnahtari != anahtar)
                {
                    sonuc.Mesaj = "QR kod geçersiz veya eski. Lütfen masadaki güncel QR kodu okutun.";
                    return sonuc;
                }
                if (!masa.AktifMi)
                {
                    sonuc.Mesaj = "Masa " + masa.MasaNo + " şu anda siparişe kapalı.";
                    return sonuc;
                }

                sonuc.Gecerli = true;
                sonuc.MasaID = masa.MasaID;
                sonuc.MasaNo = masa.MasaNo;
                sonuc.Mesaj = "Masa " + masa.MasaNo + " doğrulandı.";
                return sonuc;
            }
        }

        // Sipariş kaydedilmeden hemen önce masanın hâlâ sipariş alabildiğini kontrol eder
        public IslemSonucu MasaSiparisAlabilirMi(int masaId)
        {
            using (var db = new AppDbContext())
            {
                Masa masa = db.Masalar.Find(masaId);
                if (masa == null)
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Masa bulunamadı." };
                }
                if (!masa.AktifMi)
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Masa " + masa.MasaNo + " şu anda siparişe kapalı." };
                }
                return new IslemSonucu { Basarili = true };
            }
        }

        // Yeni masa ekler: numara pozitif ve tekil olmalı, kapasite 1-20 arası
        public IslemSonucu MasaEkle(int masaNo, int kapasite)
        {
            if (masaNo <= 0)
            {
                return new IslemSonucu { Basarili = false, Mesaj = "Masa numarası 0'dan büyük olmalıdır." };
            }
            if (kapasite < 1 || kapasite > 20)
            {
                return new IslemSonucu { Basarili = false, Mesaj = "Kapasite 1 ile 20 arasında olmalıdır." };
            }

            using (var db = new AppDbContext())
            {
                if (db.Masalar.Any(m => m.MasaNo == masaNo))
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Masa " + masaNo + " zaten kayıtlı." };
                }

                db.Masalar.Add(new Masa
                {
                    MasaNo = masaNo,
                    Kapasite = kapasite,
                    QrAnahtari = YeniAnahtarUret(),
                    Durum = DurumBos,
                    AktifMi = true
                });
                db.SaveChanges();
            }
            return new IslemSonucu { Basarili = true, Mesaj = "Masa " + masaNo + " eklendi." };
        }

        // Gizli anahtarı değiştirir: eski QR kodlar artık geçersiz olur
        public IslemSonucu QrYenile(int masaId)
        {
            using (var db = new AppDbContext())
            {
                Masa masa = db.Masalar.Find(masaId);
                if (masa == null)
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Masa bulunamadı." };
                }
                masa.QrAnahtari = YeniAnahtarUret();
                db.SaveChanges();
                return new IslemSonucu { Basarili = true, Mesaj = "Masa " + masa.MasaNo + " için yeni QR oluşturuldu. Eski QR artık geçersiz." };
            }
        }

        // Masayı siparişe açar / kapatır
        public IslemSonucu AktiflikDegistir(int masaId)
        {
            using (var db = new AppDbContext())
            {
                Masa masa = db.Masalar.Find(masaId);
                if (masa == null)
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Masa bulunamadı." };
                }
                masa.AktifMi = !masa.AktifMi;
                db.SaveChanges();
                return new IslemSonucu
                {
                    Basarili = true,
                    Mesaj = "Masa " + masa.MasaNo + (masa.AktifMi ? " siparişe açıldı." : " siparişe kapatıldı.")
                };
            }
        }

        // Siparişin durumunu bir sonraki adıma taşır (Ödendi → Hazırlanıyor → Servis Edildi)
        // Sahiplik kontrolü: sipariş gerçekten seçili masaya ait olmalı
        public IslemSonucu SiparisDurumuIlerlet(int siparisId, int masaId)
        {
            using (var db = new AppDbContext())
            {
                Siparis siparis = db.Siparisler.Find(siparisId);
                if (siparis == null)
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Sipariş bulunamadı." };
                }
                if (siparis.MasaID != masaId)
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Bu sipariş seçili masaya ait değil." };
                }

                int sira = Array.IndexOf(SiparisDurumSirasi, siparis.Durum);
                if (sira < 0)
                {
                    // Bilinmeyen eski durum: akışın başına alınır
                    siparis.Durum = SiparisDurumSirasi[0];
                }
                else if (sira == SiparisDurumSirasi.Length - 1)
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Sipariş zaten servis edildi." };
                }
                else
                {
                    siparis.Durum = SiparisDurumSirasi[sira + 1];
                }

                db.SaveChanges();
                return new IslemSonucu { Basarili = true, Mesaj = "#" + siparis.SiparisID + " numaralı siparişin durumu: " + siparis.Durum };
            }
        }

        // Masayı boşaltır: servis edilmemiş siparişi varsa boşaltılamaz
        public IslemSonucu MasayiBosalt(int masaId)
        {
            using (var db = new AppDbContext())
            {
                Masa masa = db.Masalar.Find(masaId);
                if (masa == null)
                {
                    return new IslemSonucu { Basarili = false, Mesaj = "Masa bulunamadı." };
                }

                string servisEdildi = SiparisDurumSirasi[SiparisDurumSirasi.Length - 1];
                int bekleyen = db.Siparisler.Count(s => s.MasaID == masaId && s.Durum != servisEdildi);
                if (bekleyen > 0)
                {
                    return new IslemSonucu
                    {
                        Basarili = false,
                        Mesaj = "Masa " + masa.MasaNo + " boşaltılamaz: servis edilmemiş " + bekleyen + " sipariş var."
                    };
                }

                masa.Durum = DurumBos;
                db.SaveChanges();
                return new IslemSonucu { Basarili = true, Mesaj = "Masa " + masa.MasaNo + " boşaltıldı." };
            }
        }
    }
}
