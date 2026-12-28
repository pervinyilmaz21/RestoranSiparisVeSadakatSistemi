using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using RestoranSiparisVeSadakatSistemi.Data;
using RestoranSiparisVeSadakatSistemi.Models;
using RestoranSiparisVeSadakatSistemi.Services;

namespace RestoranSiparisVeSadakatSistemi
{
    public partial class SiparisYonetimForm : Form
    {
        DataTable sepetTablosu = new DataTable();
        private readonly OdemeServisi odemeServisi = new OdemeServisi();
        private readonly BildirimServisi bildirimServisi = new BildirimServisi();
        private readonly OneriServisi oneriServisi = new OneriServisi();
        private OneriSonucu sonOneri;
        private readonly MasaServisi masaServisi = new MasaServisi(); // Hafta 11
        private readonly int? masaId;   // Hafta 11: QR ile açıldıysa siparişin bağlanacağı masa
        private readonly int masaNo;

        public SiparisYonetimForm()
        {
            InitializeComponent();
        }

        // Hafta 11: QR ile sipariş - masa QR'dan gelir, kullanıcı değiştiremez
        public SiparisYonetimForm(int masaId, int masaNo) : this()
        {
            this.masaId = masaId;
            this.masaNo = masaNo;
        }

        private void SiparisYonetimForm_Load(object sender, EventArgs e)
        {
            SepetTablosunuOlustur();
            UrunleriGetir();
            MusterileriGetir();
            GecmisSiparisleriGetir(); // Hafta 10: seçili müşterinin geçmiş siparişleri

            // Hafta 11: siparişin hangi masaya bağlanacağını göster
            if (masaId.HasValue)
            {
                lblMasa.Text = "Masa " + masaNo + " (QR ile sipariş)";
                this.Text = "Sipariş - Masa " + masaNo;
            }
            else
            {
                lblMasa.Text = "Masasız sipariş (kasa)";
            }

            PuanBilgisiniGuncelle(); // Hafta 13
        }

        private void SepetTablosunuOlustur()
        {
            sepetTablosu.Columns.Add("UrunID", typeof(int));
            sepetTablosu.Columns.Add("UrunAdi", typeof(string));
            sepetTablosu.Columns.Add("BirimFiyat", typeof(decimal));
            sepetTablosu.Columns.Add("Adet", typeof(int));
            sepetTablosu.Columns.Add("ToplamTutar", typeof(decimal));

            dgwSepet.DataSource = sepetTablosu;

            // Hafta 13: sepet değiştikçe kullanılabilir puan ve indirim yeniden hesaplanır
            sepetTablosu.RowChanged += (s, e) => PuanBilgisiniGuncelle();
            sepetTablosu.RowDeleted += (s, e) => PuanBilgisiniGuncelle();
            sepetTablosu.TableCleared += (s, e) => PuanBilgisiniGuncelle();
        }

        // Hafta 13: sepetin indirimsiz toplamı
        private decimal SepetToplami()
        {
            decimal toplam = 0;
            foreach (DataRow row in sepetTablosu.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }
                toplam += Convert.ToInt32(row["Adet"]) * Convert.ToDecimal(row["BirimFiyat"]);
            }
            return toplam;
        }

        // Hafta 13: seçili müşterinin puan bakiyesi
        private int SeciliMusteriPuani()
        {
            int musteriId;
            if (cmbMusteriler.SelectedValue == null || !int.TryParse(cmbMusteriler.SelectedValue.ToString(), out musteriId))
            {
                return 0;
            }
            using (var db = new AppDbContext())
            {
                return db.Musteriler.Where(m => m.MusteriID == musteriId).Select(m => m.Toplampuan).FirstOrDefault();
            }
        }

        // Hafta 13: puan bakiyesi, bu sepette kullanılabilecek puan ve indirim bilgisini gösterir
        private void PuanBilgisiniGuncelle()
        {
            if (lblPuanBakiye == null)
            {
                return;
            }

            int bakiye = SeciliMusteriPuani();
            decimal araToplam = SepetToplami();
            int kullanilabilir = PuanServisi.KullanilabilirPuan(bakiye, araToplam);

            lblPuanBakiye.Text = "Puan: " + bakiye + " (100 puan = 10 TL) | Bu sepette en fazla " +
                                 PuanServisi.IndirimTutari(kullanilabilir).ToString("N2") + " TL";

            int kullanilacak = chkPuanKullan.Checked ? kullanilabilir : 0;
            decimal indirim = PuanServisi.IndirimTutari(kullanilacak);
            lblIndirim.Text = "İndirim: " + indirim.ToString("N2") + " TL | Ödenecek: " + (araToplam - indirim).ToString("N2") + " TL";
        }

        private void chkPuanKullan_CheckedChanged(object sender, EventArgs e)
        {
            PuanBilgisiniGuncelle();
        }

        private void UrunleriGetir()
        {
            using (var db = new AppDbContext()) 
            {
                
                // Hafta 13 (hata düzeltme): pasif ürünler sipariş ekranında görünüyordu, artık sadece aktif ürünler listelenir
                dgwUrunler.DataSource = db.Urunler.Where(u => u.AktifMi).Select(u => new {
                    u.UrunID,
                    u.UrunAdi,
                    u.Fiyat,
                    u.KategoriID
                }).ToList();
            }
        }

        private void MusterileriGetir()
        {
            using (var db = new AppDbContext())
            {
                // Hafta 13: yönetici tüm müşterileri seçebilir (kasa), müşteri yalnızca kendini görür
                if (Oturum.YoneticiMi)
                {
                    cmbMusteriler.DataSource = db.Musteriler.ToList();
                }
                else
                {
                    int benimId = Oturum.MusteriID;
                    cmbMusteriler.DataSource = db.Musteriler.Where(m => m.MusteriID == benimId).ToList();
                    cmbMusteriler.Enabled = false;
                }
                cmbMusteriler.DisplayMember = "AdSoyad";
                cmbMusteriler.ValueMember = "MusteriID";
            }
        }

        // Hafta 10: seçili müşterinin geçmiş siparişlerini tabloda gösterir
        private void GecmisSiparisleriGetir()
        {
            if (cmbMusteriler.SelectedValue == null)
            {
                dgwGecmisSiparisler.DataSource = null;
                return;
            }

            int musteriId;
            if (!int.TryParse(cmbMusteriler.SelectedValue.ToString(), out musteriId))
            {
                return; // ComboBox dolarken değer henüz müşteri nesnesi olabilir
            }

            using (var db = new AppDbContext())
            {
                var gecmis = (from d in db.SiparisDetaylari
                              join s in db.Siparisler on d.SiparisID equals s.SiparisID
                              join u in db.Urunler on d.UrunID equals u.UrunID
                              where s.MusteriID == musteriId
                              orderby s.Tarih descending
                              select new
                              {
                                  SiparisNo = s.SiparisID,
                                  s.Tarih,
                                  Urun = u.UrunAdi,
                                  d.Adet,
                                  d.BirimFiyat,
                                  Tutar = d.Adet * d.BirimFiyat,
                                  Masa = (int?)s.Masa.MasaNo,
                                  s.Durum
                              }).ToList();

                dgwGecmisSiparisler.DataSource = gecmis;
            }
        }

        private void cmbMusteriler_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GecmisSiparisleriGetir();
                PuanBilgisiniGuncelle(); // Hafta 13
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geçmiş siparişler yüklenemedi: " + ex.Message);
            }
        }

       
        

        private void btnSepetiTemizle_Click(object sender, EventArgs e)
        {
            sepetTablosu.Rows.Clear();
            numericUpDownAdet.Value = 1;
            MessageBox.Show("Sepet temizlendi.");

        }

        private async void btnSiparisiTamamla_Click_1(object sender, EventArgs e)
        {
            // ---- 1) Kontroller ----
            if (cmbMusteriler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir müşteri seçin!");
                return;
            }
            if (sepetTablosu.Rows.Count == 0)
            {
                MessageBox.Show("Sepetiniz boş!");
                return;
            }
            if (!mskKartNo.MaskCompleted) // Hafta 9: kart numarası 16 hane girilmeli
            {
                MessageBox.Show("Lütfen 16 haneli kart numarasını girin!");
                return;
            }
            // Hafta 13: müşteri yalnızca kendi adına sipariş verebilir (yönetici herkes adına)
            int siparisMusteriId = Convert.ToInt32(cmbMusteriler.SelectedValue);
            if (!YetkiServisi.SiparisVerebilirMi(Oturum.Rol, Oturum.MusteriID, siparisMusteriId))
            {
                MessageBox.Show("Bu müşteri adına sipariş verme yetkiniz yok.", "Yetkisiz işlem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (masaId.HasValue) // Hafta 11: ödemeden önce masa hâlâ sipariş alabiliyor mu?
            {
                IslemSonucu masaKontrol = masaServisi.MasaSiparisAlabilirMi(masaId.Value);
                if (!masaKontrol.Basarili)
                {
                    MessageBox.Show(masaKontrol.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // ---- 2) Toplam tutarı hesapla (ödemeden önce lazım) ----
            decimal araToplam = SepetToplami();

            // Hafta 13: puanla indirim (100 puan = 10 TL, en fazla sepetin %50'si)
            int kullanilanPuan = chkPuanKullan.Checked ? PuanServisi.KullanilabilirPuan(SeciliMusteriPuani(), araToplam) : 0;
            decimal indirimTutari = PuanServisi.IndirimTutari(kullanilanPuan);
            decimal genelToplam = araToplam - indirimTutari;   // Ödenecek (net) tutar

            btnSiparisiTamamla.Enabled = false; // Ödeme sürerken tekrar basılmasın
            try
            {
                // ---- 3) Ödemeyi al (Hafta 9) ----
                OdemeSonucu odeme;
                try
                {
                    odeme = await odemeServisi.OdemeYapAsync(genelToplam, mskKartNo.Text);
                }
                catch (TimeoutException ex)
                {
                    MessageBox.Show("Ödeme alınamadı: " + ex.Message + " Lütfen tekrar deneyin.");
                    return;
                }

                if (!odeme.Basarili)
                {
                    MessageBox.Show("Ödeme başarısız: " + odeme.HataMesaji);
                    return; // Ödeme yoksa veritabanına hiçbir şey kaydedilmez
                }

                // ---- 4) Ödeme başarılı: sipariş, detaylar, puan ve ödemeyi kaydet ----
                int siparisNo;
                int kazanilanPuan;
                int toplamPuan;
                string musteriAd;
                string musteriEposta;

                using (var db = new AppDbContext())
                {
                    Siparis yeniSiparis = new Siparis();
                    yeniSiparis.MusteriID = Convert.ToInt32(cmbMusteriler.SelectedValue);
                    yeniSiparis.Tarih = DateTime.Now;
                    yeniSiparis.Durum = "Ödendi"; // Hafta 9: ödeme alındı

                    if (masaId.HasValue)
                    {
                        yeniSiparis.MasaID = masaId.Value;          // Hafta 11: sipariş QR'daki masaya bağlanır
                        Masa masa = db.Masalar.Find(masaId.Value);
                        if (masa != null)
                        {
                            masa.Durum = MasaServisi.DurumDolu;     // Aynı SaveChanges ile masa "Dolu" olur
                        }
                    }
                    yeniSiparis.SiparisDetaylari = new System.Collections.Generic.List<SiparisDetay>();

                    foreach (DataRow row in sepetTablosu.Rows)
                    {
                        SiparisDetay detay = new SiparisDetay
                        {
                            UrunID = Convert.ToInt32(row["UrunID"]),
                            Adet = Convert.ToInt32(row["Adet"]),
                            BirimFiyat = Convert.ToDecimal(row["BirimFiyat"])
                        };
                        yeniSiparis.SiparisDetaylari.Add(detay);
                    }

                    yeniSiparis.ToplamTutar = genelToplam;          // Ödenen (indirimli) tutar
                    yeniSiparis.IndirimTutari = indirimTutari;      // Hafta 13
                    yeniSiparis.KullanilanPuan = kullanilanPuan;    // Hafta 13

                    kazanilanPuan = PuanServisi.KazanilanPuan(genelToplam);   // Hafta 13: puan, ödenen tutar üzerinden
                    yeniSiparis.KazanilanPuan = kazanilanPuan;

                    int musteriId = Convert.ToInt32(cmbMusteriler.SelectedValue);
                    var musteri = db.Musteriler.Find(musteriId);
                    if (musteri != null)
                    {
                        // Hafta 13: harcanan puan bakiyeden düşülür ve eksi puan hareketi olarak kaydedilir
                        if (kullanilanPuan > 0)
                        {
                            musteri.Toplampuan -= kullanilanPuan;
                            db.PuanHareketleri.Add(new PuanHareket
                            {
                                MusteriID = musteri.MusteriID,
                                Siparis = yeniSiparis,
                                Puan = -kullanilanPuan,
                                Tarih = DateTime.Now
                            });
                        }

                        musteri.Toplampuan += kazanilanPuan;

                        PuanHareket puanHareketi = new PuanHareket
                        {
                            MusteriID = musteri.MusteriID,
                            Siparis = yeniSiparis, // ID yerine nesne: EF önce siparişi kaydedip oluşan SiparisID'yi buraya yazar
                            Puan = kazanilanPuan,
                            Tarih = DateTime.Now
                        };
                        db.PuanHareketleri.Add(puanHareketi);
                    }

                    // Hafta 9: ödeme kaydı (kart numarası kaydedilmez)
                    Odeme odemeKaydi = new Odeme
                    {
                        Siparis = yeniSiparis,
                        Tutar = genelToplam,
                        Durum = "Basarili",
                        IslemNo = odeme.IslemNo,
                        Tarih = DateTime.Now
                    };
                    db.Odemeler.Add(odemeKaydi);

                    db.Siparisler.Add(yeniSiparis);
                    db.SaveChanges(); // Hepsi tek seferde kaydedilir

                    siparisNo = yeniSiparis.SiparisID;
                    musteriAd = musteri?.AdSoyad;
                    musteriEposta = musteri?.Eposta;
                    toplamPuan = musteri?.Toplampuan ?? 0;
                }

                sepetTablosu.Rows.Clear();
                mskKartNo.Clear();
                chkPuanKullan.Checked = false;   // Hafta 13
                PuanBilgisiniGuncelle();          // Hafta 13: yeni bakiye görünsün
                GecmisSiparisleriGetir(); // Hafta 10: yeni sipariş geçmişte hemen görünsün

                // ---- 5) Müşteriye bildirim gönder (Mailtrap API) ----
                string konu = "Siparişiniz alındı - #" + siparisNo;
                string metin =
                    $"Merhaba {musteriAd},\n\n" +
                    $"#{siparisNo} numaralı siparişiniz alındı ve ödemeniz onaylandı.\n" +
                    (indirimTutari > 0 ? $"Ara toplam: {araToplam:N2} TL\nPuan indirimi: -{indirimTutari:N2} TL ({kullanilanPuan} puan)\n" : "") +
                    $"Tutar: {genelToplam:N2} TL\n" +
                    $"İşlem No: {odeme.IslemNo}\n" +
                    (masaId.HasValue ? $"Masa: {masaNo}\n" : "") +
                    $"Sipariş durumu: Ödendi\n" +
                    $"Kazandığınız puan: {kazanilanPuan}\n" +
                    $"Toplam puanınız: {toplamPuan}\n\n" +
                    "Afiyet olsun!";

                BildirimSonucu bildirim = await bildirimServisi.EpostaGonderAsync(musteriEposta, musteriAd, konu, metin);

                if (bildirim.Basarili)
                {
                    MessageBox.Show($"Sipariş oluşturuldu, ödeme alındı (İşlem No: {odeme.IslemNo}) ve müşteriye bildirim gönderildi.");
                }
                else
                {
                    // Bildirim gitmese de sipariş ve ödeme geçerlidir
                    MessageBox.Show("Sipariş oluşturuldu ve ödeme alındı, ancak bildirim gönderilemedi:\n" + bildirim.Mesaj,
                                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            finally
            {
                btnSiparisiTamamla.Enabled = true;
            }
        }

        private void btnSepeteEkle_Click_1(object sender, EventArgs e)
        {
            if (dgwUrunler.SelectedRows.Count > 0)
            {
                int urunId = Convert.ToInt32(dgwUrunler.SelectedRows[0].Cells["UrunID"].Value);
                string urunAdi = dgwUrunler.SelectedRows[0].Cells["UrunAdi"].Value.ToString();
                decimal fiyat = Convert.ToDecimal(dgwUrunler.SelectedRows[0].Cells["Fiyat"].Value);
                int adet = Convert.ToInt32(numericUpDownAdet.Value); 

                if (adet <= 0) // Hafta 8: adet seçilmeden sepete eklenmesin
                {
                    MessageBox.Show("Lütfen 0'dan büyük bir adet girin!");
                    return;
                }

                decimal toplamTutar = fiyat * adet;

                
                sepetTablosu.Rows.Add(urunId, urunAdi, fiyat, adet, toplamTutar);
            }
            else
            {
                MessageBox.Show("Lütfen sepete eklemek için bir ürün seçin!");
            }
        }

        private async void btnOneriAl_Click(object sender, EventArgs e)
        {
            if (cmbMusteriler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen önce bir müşteri seçin!");
                return;
            }

            int musteriId = Convert.ToInt32(cmbMusteriler.SelectedValue);

            btnOneriAl.Enabled = false;
            btnOneriAl.Text = "Hazırlanıyor...";
            lstOneriler.Items.Clear();
            lblKampanya.Text = "";
            lblOneriBilgi.Text = "";

            try
            {
                sonOneri = await oneriServisi.OneriAlAsync(musteriId);

                for (int i = 0; i < sonOneri.Urunler.Count; i++)
                {
                    lstOneriler.Items.Add(sonOneri.Urunler[i] + " – " + sonOneri.Nedenler[i]);
                }

                lblKampanya.Text = "Kampanya: " + sonOneri.Kampanya;

                if (sonOneri.YapayZekaMi)
                {
                    lblOneriBilgi.Text = "Kaynak: Yapay zekâ (Gemini). " + sonOneri.Bilgi;
                }
                else
                {
                    lblOneriBilgi.Text = "Kaynak: Yedek öneri. " + sonOneri.Bilgi;
                }

                if (lstOneriler.Items.Count > 0)
                {
                    lstOneriler.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öneri alınırken hata oluştu: " + ex.Message);
            }
            finally
            {
                btnOneriAl.Enabled = true;
                btnOneriAl.Text = "Öneri Al";
            }
        }

        private void btnOneriyiSepeteEkle_Click(object sender, EventArgs e)
        {
            if (sonOneri == null || lstOneriler.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen listeden bir öneri seçin!");
                return;
            }

            string urunAdi = sonOneri.Urunler[lstOneriler.SelectedIndex];
            int adet = Convert.ToInt32(numericUpDownAdet.Value);

            if (adet <= 0)
            {
                MessageBox.Show("Adet en az 1 olmalıdır!");
                return;
            }

            using (var db = new AppDbContext())
            {
                var urun = db.Urunler.FirstOrDefault(u => u.UrunAdi == urunAdi && u.AktifMi);

                if (urun == null)
                {
                    MessageBox.Show("Bu ürün artık menüde bulunmuyor.");
                    return;
                }

                sepetTablosu.Rows.Add(urun.UrunID, urun.UrunAdi, urun.Fiyat, adet, urun.Fiyat * adet);
            }
        }
    }
}