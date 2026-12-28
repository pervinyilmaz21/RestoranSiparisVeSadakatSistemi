using System;
using System.Collections.Generic;
using System.Linq;
using RestoranSiparisVeSadakatSistemi.Data;

namespace RestoranSiparisVeSadakatSistemi.Services
{
    // Hafta 12: Satış raporunun özet metrikleri
    public class RaporOzeti
    {
        public int SiparisSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
        public decimal OrtalamaSepet { get; set; }
        public int SatilanUrunAdedi { get; set; }
        public string EnCokSatanUrun { get; set; }
        public int MusteriSayisi { get; set; }
        public int TekrarEdenMusteri { get; set; }
        public decimal TekrarOrani { get; set; }
        public decimal SadikMusteriCiroPayi { get; set; }
        public int DagitilanPuan { get; set; }
        public int KullanilanPuan { get; set; }      // Hafta 13: siparişlerde harcanan puan
        public decimal ToplamIndirim { get; set; }   // Hafta 13: puanla yapılan indirim toplamı (TL)
        public decimal MasaCirosu { get; set; }
        public decimal KasaCirosu { get; set; }
    }

    public class UrunSatis
    {
        public string Urun { get; set; }
        public string Kategori { get; set; }
        public int Adet { get; set; }
        public decimal Ciro { get; set; }
    }

    public class GunlukCiro
    {
        public DateTime Gun { get; set; }
        public int SiparisSayisi { get; set; }
        public decimal Ciro { get; set; }
    }

    public class MusteriSadakat
    {
        public string Musteri { get; set; }
        public int SiparisSayisi { get; set; }
        public decimal Harcama { get; set; }
        public int KazanilanPuan { get; set; }
    }

    public class SatisRaporu
    {
        public DateTime Baslangic { get; set; }
        public DateTime Bitis { get; set; }
        public RaporOzeti Ozet { get; set; }
        public List<UrunSatis> Urunler { get; set; }
        public List<GunlukCiro> Gunler { get; set; }
        public List<MusteriSadakat> Musteriler { get; set; }
        public string OzetMetni { get; set; }
        public string VeriUyarisi { get; set; }
    }

    // Hafta 12: Satış ve sadakat istatistiklerini hesaplayan servis (toplulaştırma)
    public class RaporServisi
    {
        public SatisRaporu RaporHazirla(DateTime baslangic, DateTime bitis)
        {
            DateTime bas = baslangic.Date;
            DateTime bitSonraki = bitis.Date.AddDays(1);   // Bitiş gününün tamamı dahil olsun

            using (var db = new AppDbContext())
            {
                // 1) Tarih aralığındaki siparişler
                var siparisler = db.Siparisler
                    .Where(s => s.Tarih >= bas && s.Tarih < bitSonraki)
                    .Select(s => new
                    {
                        s.SiparisID,
                        s.MusteriID,
                        MusteriAdi = s.Musteri.AdSoyad,
                        s.Tarih,
                        s.ToplamTutar,
                        s.KazanilanPuan,
                        s.KullanilanPuan,
                        s.IndirimTutari,
                        s.MasaID
                    })
                    .ToList();

                // 2) Bu siparişlerin ürün satırları
                var detaylar = (from d in db.SiparisDetaylari
                                join s in db.Siparisler on d.SiparisID equals s.SiparisID
                                join u in db.Urunler on d.UrunID equals u.UrunID
                                join k in db.Kategoriler on u.KategoriID equals k.KategoriID
                                where s.Tarih >= bas && s.Tarih < bitSonraki
                                select new { u.UrunAdi, k.KategoriAdi, d.Adet, d.BirimFiyat })
                                .ToList();

                var rapor = new SatisRaporu
                {
                    Baslangic = bas,
                    Bitis = bitis.Date,
                    Ozet = new RaporOzeti()
                };

                // 3) Ürün bazında toplulaştırma
                rapor.Urunler = detaylar
                    .GroupBy(d => new { d.UrunAdi, d.KategoriAdi })
                    .Select(g => new UrunSatis
                    {
                        Urun = g.Key.UrunAdi,
                        Kategori = g.Key.KategoriAdi,
                        Adet = g.Sum(x => x.Adet),
                        Ciro = g.Sum(x => x.Adet * x.BirimFiyat)
                    })
                    .OrderByDescending(x => x.Adet)
                    .ThenByDescending(x => x.Ciro)
                    .ToList();

                // 4) Gün bazında toplulaştırma
                var gunlukVeri = siparisler
                    .GroupBy(s => s.Tarih.Date)
                    .ToDictionary(g => g.Key, g => new GunlukCiro
                    {
                        Gun = g.Key,
                        SiparisSayisi = g.Count(),
                        Ciro = g.Sum(x => x.ToplamTutar)
                    });

                // Satış olmayan günler 0 olarak eklenir (grafik yanıltıcı olmasın)
                rapor.Gunler = new List<GunlukCiro>();
                if ((bitSonraki - bas).TotalDays <= 92)
                {
                    for (DateTime gun = bas; gun < bitSonraki; gun = gun.AddDays(1))
                    {
                        GunlukCiro kayit;
                        rapor.Gunler.Add(gunlukVeri.TryGetValue(gun, out kayit)
                            ? kayit
                            : new GunlukCiro { Gun = gun, SiparisSayisi = 0, Ciro = 0 });
                    }
                }
                else
                {
                    rapor.Gunler = gunlukVeri.Values.OrderBy(g => g.Gun).ToList();
                }

                // 5) Müşteri bazında toplulaştırma (sadakat)
                rapor.Musteriler = siparisler
                    .Where(s => s.MusteriID.HasValue)
                    .GroupBy(s => new { s.MusteriID, s.MusteriAdi })
                    .Select(g => new MusteriSadakat
                    {
                        Musteri = g.Key.MusteriAdi ?? ("Müşteri #" + g.Key.MusteriID),
                        SiparisSayisi = g.Count(),
                        Harcama = g.Sum(x => x.ToplamTutar),
                        KazanilanPuan = g.Sum(x => x.KazanilanPuan)
                    })
                    .OrderByDescending(m => m.SiparisSayisi)
                    .ThenByDescending(m => m.Harcama)
                    .ToList();

                // 6) Özet metrikler
                RaporOzeti o = rapor.Ozet;
                o.SiparisSayisi = siparisler.Count;
                o.ToplamCiro = siparisler.Sum(s => s.ToplamTutar);
                o.OrtalamaSepet = o.SiparisSayisi > 0 ? Math.Round(o.ToplamCiro / o.SiparisSayisi, 2) : 0;
                o.SatilanUrunAdedi = detaylar.Sum(d => d.Adet);
                o.EnCokSatanUrun = rapor.Urunler.Count > 0 ? rapor.Urunler[0].Urun : "-";
                o.DagitilanPuan = siparisler.Sum(s => s.KazanilanPuan);
                o.KullanilanPuan = siparisler.Sum(s => s.KullanilanPuan);
                o.ToplamIndirim = siparisler.Sum(s => s.IndirimTutari);
                o.MasaCirosu = siparisler.Where(s => s.MasaID.HasValue).Sum(s => s.ToplamTutar);
                o.KasaCirosu = o.ToplamCiro - o.MasaCirosu;

                o.MusteriSayisi = rapor.Musteriler.Count;
                List<MusteriSadakat> tekrarEdenler = rapor.Musteriler.Where(m => m.SiparisSayisi >= 2).ToList();
                o.TekrarEdenMusteri = tekrarEdenler.Count;
                o.TekrarOrani = o.MusteriSayisi > 0
                    ? Math.Round(100m * o.TekrarEdenMusteri / o.MusteriSayisi, 1) : 0;
                o.SadikMusteriCiroPayi = o.ToplamCiro > 0
                    ? Math.Round(100m * tekrarEdenler.Sum(m => m.Harcama) / o.ToplamCiro, 1) : 0;

                // 7) Veri kontrolü: sipariş tutarları ile ürün satırları tutuyor mu?
                decimal detayCirosu = rapor.Urunler.Sum(u => u.Ciro);
                int misafirSiparis = siparisler.Count(s => !s.MusteriID.HasValue);
                var uyarilar = new List<string>();
                // Hafta 13: puanla indirim yapılan siparişlerde ödenen tutar = ürün satırları - indirim
                decimal beklenenCiro = detayCirosu - o.ToplamIndirim;
                if (Math.Abs(beklenenCiro - o.ToplamCiro) > 0.01m)
                {
                    uyarilar.Add("Sipariş tutarları toplamı (" + o.ToplamCiro.ToString("N2") +
                                 " TL) ile ürün satırları toplamı - indirim (" + beklenenCiro.ToString("N2") +
                                 " TL) farklı; bazı eski siparişlerin ürün detayı eksik olabilir.");
                }
                if (misafirSiparis > 0)
                {
                    uyarilar.Add(misafirSiparis + " sipariş müşterisiz olduğu için sadakat hesabına katılmadı.");
                }
                rapor.VeriUyarisi = string.Join(" ", uyarilar);

                rapor.OzetMetni = OzetMetniOlustur(rapor);
                return rapor;
            }
        }

        // Rapordan kısa bir özet cümlesi üretir
        private static string OzetMetniOlustur(SatisRaporu r)
        {
            RaporOzeti o = r.Ozet;
            if (o.SiparisSayisi == 0)
            {
                return "Seçilen tarih aralığında sipariş bulunmuyor.";
            }

            GunlukCiro enIyiGun = r.Gunler.OrderByDescending(g => g.Ciro).First();

            return r.Baslangic.ToString("dd.MM.yyyy") + " - " + r.Bitis.ToString("dd.MM.yyyy") +
                   " arasında " + o.SiparisSayisi + " sipariş ile " + o.ToplamCiro.ToString("N2") +
                   " TL ciro elde edildi. En çok satan ürün \"" + o.EnCokSatanUrun + "\"; en yüksek ciro " +
                   enIyiGun.Gun.ToString("dd.MM.yyyy") + " günü (" + enIyiGun.Ciro.ToString("N2") + " TL). " +
                   "Müşterilerin %" + o.TekrarOrani + "'i tekrar sipariş verdi ve cironun %" +
                   o.SadikMusteriCiroPayi + "'i bu sadık müşterilerden geldi.";
        }
    }
}