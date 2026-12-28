using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using RestoranSiparisVeSadakatSistemi.Services;

namespace RestoranSiparisVeSadakatSistemi
{
    // Hafta 12: Satış Raporu ekranı - özet, tablolar, grafikler, CSV dışa aktarma
    public partial class RaporForm : Form
    {
        private readonly RaporServisi raporServisi = new RaporServisi();
        private SatisRaporu sonRapor;   // Ekrandaki rapor (dışa aktarım için)

        public RaporForm()
        {
            InitializeComponent();
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            if (!YetkiKontrolu.YoneticiMi(this)) return;   // Hafta 13: ciro ve raporlar yalnızca yönetici içindir

            // Varsayılan aralık: 2 ay önceki ayın başından bugüne
            DateTime bugun = DateTime.Today;
            dtpBaslangic.Value = new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-2);
            dtpBitis.Value = bugun;

            GrafikleriHazirla();
            Raporla();
        }

        private void btnRaporla_Click(object sender, EventArgs e)
        {
            Raporla();
        }

        private void Raporla()
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden sonra olamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                sonRapor = raporServisi.RaporHazirla(dtpBaslangic.Value, dtpBitis.Value);
                RaporuGoster(sonRapor);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor hazırlanamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RaporuGoster(SatisRaporu r)
        {
            RaporOzeti o = r.Ozet;

            lblOzet.Text =
                "Sipariş sayısı: " + o.SiparisSayisi + Environment.NewLine +
                "Toplam ciro: " + o.ToplamCiro.ToString("N2") + " TL" + Environment.NewLine +
                "Ortalama sepet tutarı: " + o.OrtalamaSepet.ToString("N2") + " TL" + Environment.NewLine +
                "Satılan ürün adedi: " + o.SatilanUrunAdedi + Environment.NewLine +
                "En çok satan ürün: " + o.EnCokSatanUrun + Environment.NewLine +
                "Masa (QR) / Kasa cirosu: " + o.MasaCirosu.ToString("N2") + " / " + o.KasaCirosu.ToString("N2") + " TL" + Environment.NewLine +
                "Sipariş veren müşteri: " + o.MusteriSayisi + "   Tekrar eden: " + o.TekrarEdenMusteri +
                " (%" + o.TekrarOrani + ")" + Environment.NewLine +
                "Sadık müşterilerin ciro payı: %" + o.SadikMusteriCiroPayi + Environment.NewLine +
                "Dağıtılan / kullanılan puan: " + o.DagitilanPuan + " / " + o.KullanilanPuan +
                " (indirim: " + o.ToplamIndirim.ToString("N2") + " TL)";

            lblOzetMetni.Text = r.OzetMetni;
            lblUyari.Text = r.VeriUyarisi;

            dgwUrunSatis.DataSource = r.Urunler
                .Select(u => new { u.Urun, u.Kategori, u.Adet, u.Ciro })
                .ToList();
            dgwMusteriSadakat.DataSource = r.Musteriler
                .Select(m => new { m.Musteri, Siparis = m.SiparisSayisi, m.Harcama, Puan = m.KazanilanPuan })
                .ToList();

            if (dgwUrunSatis.Columns["Ciro"] != null)
            {
                dgwUrunSatis.Columns["Ciro"].DefaultCellStyle.Format = "N2";
            }
            if (dgwMusteriSadakat.Columns["Harcama"] != null)
            {
                dgwMusteriSadakat.Columns["Harcama"].DefaultCellStyle.Format = "N2";
            }

            GrafikleriDoldur(r);
        }

        // Grafiklerin başlık, eksen ve seri ayarları
        private void GrafikleriHazirla()
        {
            // Günlük ciro grafiği (sütun)
            chartGunlukCiro.ChartAreas.Clear();
            chartGunlukCiro.Series.Clear();
            chartGunlukCiro.Titles.Clear();
            chartGunlukCiro.Legends.Clear();

            var alan1 = new ChartArea("Alan");
            alan1.AxisX.Title = "Gün";
            alan1.AxisY.Title = "Ciro (TL)";
            alan1.AxisX.LabelStyle.Format = "dd.MM";
            alan1.AxisX.MajorGrid.Enabled = false;
            alan1.AxisY.LabelStyle.Format = "N0";
            chartGunlukCiro.ChartAreas.Add(alan1);
            chartGunlukCiro.Titles.Add("Günlük Ciro (TL)");
            chartGunlukCiro.Series.Add(new Series("Ciro")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.Date,
                LabelFormat = "N0"
            });

            // En çok satan ürünler grafiği (yatay çubuk)
            chartUrunler.ChartAreas.Clear();
            chartUrunler.Series.Clear();
            chartUrunler.Titles.Clear();
            chartUrunler.Legends.Clear();

            var alan2 = new ChartArea("Alan");
            alan2.AxisX.Title = "Ürün";
            alan2.AxisY.Title = "Satılan adet";
            alan2.AxisX.Interval = 1;
            alan2.AxisX.MajorGrid.Enabled = false;
            chartUrunler.ChartAreas.Add(alan2);
            chartUrunler.Titles.Add("En Çok Satan 5 Ürün (adet)");
            chartUrunler.Series.Add(new Series("Adet")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true
            });
        }

        private void GrafikleriDoldur(SatisRaporu r)
        {
            Series ciroSerisi = chartGunlukCiro.Series["Ciro"];
            ciroSerisi.Points.Clear();
            ciroSerisi.IsValueShownAsLabel = r.Gunler.Count <= 15;   // Çok gün varsa etiketler üst üste binmesin
            foreach (GunlukCiro g in r.Gunler)
            {
                ciroSerisi.Points.AddXY(g.Gun, g.Ciro);
            }

            Series adetSerisi = chartUrunler.Series["Adet"];
            adetSerisi.Points.Clear();
            // Yatay çubukta ilk nokta en altta çizilir; en çok satan üstte görünsün diye ters sırayla eklenir
            foreach (UrunSatis u in r.Urunler.Take(5).Reverse())
            {
                adetSerisi.Points.AddXY(u.Urun, u.Adet);
            }
        }

        // Raporu Excel'de açılabilen CSV dosyasına aktarır
        private void btnCsvAktar_Click(object sender, EventArgs e)
        {
            if (sonRapor == null)
            {
                MessageBox.Show("Önce raporu oluşturun!");
                return;
            }

            using (var kaydet = new SaveFileDialog())
            {
                kaydet.Filter = "CSV Dosyası (Excel)|*.csv";
                kaydet.FileName = "SatisRaporu_" + sonRapor.Baslangic.ToString("yyyyMMdd") + "_" +
                                  sonRapor.Bitis.ToString("yyyyMMdd") + ".csv";
                kaydet.Title = "Satış raporunu dışa aktar";

                if (kaydet.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    File.WriteAllText(kaydet.FileName, CsvOlustur(sonRapor), Encoding.GetEncoding(1254)); // Türkçe Windows kodlaması (eski Excel sürümleri için)
                    MessageBox.Show("Rapor kaydedildi:\n" + kaydet.FileName, "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi (dosya Excel'de açık olabilir): " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string CsvOlustur(SatisRaporu r)
        {
            RaporOzeti o = r.Ozet;
            var sb = new StringBuilder();

            sb.AppendLine("Satış Raporu;" + r.Baslangic.ToString("dd.MM.yyyy") + " - " + r.Bitis.ToString("dd.MM.yyyy"));
            sb.AppendLine();
            sb.AppendLine("ÖZET");
            sb.AppendLine("Metrik;Değer");
            sb.AppendLine("Sipariş sayısı;" + o.SiparisSayisi);
            sb.AppendLine("Toplam ciro (TL);" + o.ToplamCiro.ToString("0.00"));
            sb.AppendLine("Ortalama sepet (TL);" + o.OrtalamaSepet.ToString("0.00"));
            sb.AppendLine("Satılan ürün adedi;" + o.SatilanUrunAdedi);
            sb.AppendLine("En çok satan ürün;" + Alan(o.EnCokSatanUrun));
            sb.AppendLine("Masa (QR) cirosu (TL);" + o.MasaCirosu.ToString("0.00"));
            sb.AppendLine("Kasa cirosu (TL);" + o.KasaCirosu.ToString("0.00"));
            sb.AppendLine("Sipariş veren müşteri;" + o.MusteriSayisi);
            sb.AppendLine("Tekrar eden müşteri;" + o.TekrarEdenMusteri);
            sb.AppendLine("Tekrar oranı (%);" + o.TekrarOrani);
            sb.AppendLine("Sadık müşteri ciro payı (%);" + o.SadikMusteriCiroPayi);
            sb.AppendLine("Dağıtılan puan;" + o.DagitilanPuan);
            sb.AppendLine("Kullanılan puan;" + o.KullanilanPuan);
            sb.AppendLine("Puanla indirim (TL);" + o.ToplamIndirim.ToString("0.00"));
            sb.AppendLine("Özet;" + Alan(r.OzetMetni));
            if (!string.IsNullOrEmpty(r.VeriUyarisi))
            {
                sb.AppendLine("Veri uyarısı;" + Alan(r.VeriUyarisi));
            }

            sb.AppendLine();
            sb.AppendLine("ÜRÜN SATIŞLARI");
            sb.AppendLine("Ürün;Kategori;Adet;Ciro (TL)");
            foreach (UrunSatis u in r.Urunler)
            {
                sb.AppendLine(Alan(u.Urun) + ";" + Alan(u.Kategori) + ";" + u.Adet + ";" + u.Ciro.ToString("0.00"));
            }

            sb.AppendLine();
            sb.AppendLine("GÜNLÜK CİRO");
            sb.AppendLine("Gün;Sipariş sayısı;Ciro (TL)");
            foreach (GunlukCiro g in r.Gunler)
            {
                sb.AppendLine(g.Gun.ToString("dd.MM.yyyy") + ";" + g.SiparisSayisi + ";" + g.Ciro.ToString("0.00"));
            }

            sb.AppendLine();
            sb.AppendLine("MÜŞTERİ SADAKATİ");
            sb.AppendLine("Müşteri;Sipariş sayısı;Harcama (TL);Kazanılan puan");
            foreach (MusteriSadakat m in r.Musteriler)
            {
                sb.AppendLine(Alan(m.Musteri) + ";" + m.SiparisSayisi + ";" + m.Harcama.ToString("0.00") + ";" + m.KazanilanPuan);
            }

            return sb.ToString();
        }

        // CSV alanı: noktalı virgül veya tırnak varsa tırnak içine alınır
        private static string Alan(string deger)
        {
            if (string.IsNullOrEmpty(deger))
            {
                return "";
            }
            if (deger.Contains(";") || deger.Contains("\"") || deger.Contains("\n"))
            {
                return "\"" + deger.Replace("\"", "\"\"") + "\"";
            }
            return deger;
        }
    }
}