using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using RestoranSiparisVeSadakatSistemi.Data;
using RestoranSiparisVeSadakatSistemi.Models;
using RestoranSiparisVeSadakatSistemi.Services;

namespace RestoranSiparisVeSadakatSistemi
{
    // Hafta 11: Personel ekranı - masa ekleme, QR üretme/kaydetme/yenileme, masa ve sipariş durumu
    public partial class MasaYonetimForm : Form
    {
        private readonly MasaServisi masaServisi = new MasaServisi();
        private Bitmap aktifQr;   // Ekranda gösterilen QR resmi

        public MasaYonetimForm()
        {
            InitializeComponent();
        }

        private void MasaYonetimForm_Load(object sender, EventArgs e)
        {
            if (!YetkiKontrolu.YoneticiMi(this)) return;   // Hafta 13: yalnızca yönetici

            try
            {
                MasalariListele(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Masalar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MasaYonetimForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            picQr.Image = null;
            aktifQr?.Dispose();
        }

        // Masaları tabloya getirir; istenirse aynı masayı tekrar seçili yapar
        private void MasalariListele(int? seciliMasaId)
        {
            using (var db = new AppDbContext())
            {
                var liste = db.Masalar
                    .OrderBy(m => m.MasaNo)
                    .Select(m => new
                    {
                        m.MasaID,
                        m.MasaNo,
                        m.Kapasite,
                        m.Durum,
                        Aktif = m.AktifMi
                    })
                    .ToList();

                dgwMasalar.DataSource = liste;
            }

            if (seciliMasaId.HasValue)
            {
                foreach (DataGridViewRow satir in dgwMasalar.Rows)
                {
                    if (Convert.ToInt32(satir.Cells["MasaID"].Value) == seciliMasaId.Value)
                    {
                        dgwMasalar.CurrentCell = satir.Cells["MasaNo"];
                        break;
                    }
                }
            }

            SeciliMasayiGoster();
        }

        private int? SeciliMasaId()
        {
            if (dgwMasalar.CurrentRow == null)
            {
                return null;
            }

            object deger = dgwMasalar.CurrentRow.Cells["MasaID"].Value;
            int id;
            if (deger != null && int.TryParse(deger.ToString(), out id))
            {
                return id;
            }
            return null;
        }

        // Seçili masanın QR kodunu ve siparişlerini gösterir
        private void SeciliMasayiGoster()
        {
            picQr.Image = null;
            aktifQr?.Dispose();
            aktifQr = null;
            lblQrBilgi.Text = "";
            dgwMasaSiparisleri.DataSource = null;

            int? masaId = SeciliMasaId();
            if (!masaId.HasValue)
            {
                return;
            }

            using (var db = new AppDbContext())
            {
                Masa masa = db.Masalar.Find(masaId.Value);
                if (masa == null)
                {
                    return;
                }

                // QR üretme: RSS-MASA|MasaID|GizliAnahtar metni QR resmine çevrilir
                aktifQr = MasaServisi.QrResmiOlustur(MasaServisi.QrMetniOlustur(masa));
                picQr.Image = aktifQr;
                lblQrBilgi.Text = "Masa " + masa.MasaNo + " QR kodu" + (masa.AktifMi ? "" : " (siparişe kapalı)");

                var siparisler = db.Siparisler
                    .Where(s => s.MasaID == masa.MasaID)
                    .OrderByDescending(s => s.Tarih)
                    .Select(s => new
                    {
                        s.SiparisID,
                        s.Tarih,
                        Musteri = s.Musteri.AdSoyad,
                        s.ToplamTutar,
                        s.Durum
                    })
                    .ToList();

                dgwMasaSiparisleri.DataSource = siparisler;
            }
        }

        private void dgwMasalar_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                SeciliMasayiGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Masa bilgisi gösterilemedi: " + ex.Message);
            }
        }

        private void Sonucu_Goster(IslemSonucu sonuc)
        {
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void btnMasaEkle_Click(object sender, EventArgs e)
        {
            try
            {
                IslemSonucu sonuc = masaServisi.MasaEkle((int)nudMasaNo.Value, (int)nudKapasite.Value);
                Sonucu_Goster(sonuc);
                if (sonuc.Basarili)
                {
                    MasalariListele(null);
                    nudMasaNo.Value = Math.Min(nudMasaNo.Maximum, nudMasaNo.Value + 1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Masa eklenemedi: " + ex.Message);
            }
        }

        private void btnAktiflik_Click(object sender, EventArgs e)
        {
            int? masaId = SeciliMasaId();
            if (!masaId.HasValue)
            {
                MessageBox.Show("Lütfen bir masa seçin!");
                return;
            }

            Sonucu_Goster(masaServisi.AktiflikDegistir(masaId.Value));
            MasalariListele(masaId);
        }

        private void btnQrYenile_Click(object sender, EventArgs e)
        {
            int? masaId = SeciliMasaId();
            if (!masaId.HasValue)
            {
                MessageBox.Show("Lütfen bir masa seçin!");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "QR yenilenirse masadaki eski QR kod artık çalışmaz. Devam edilsin mi?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
            {
                return;
            }

            Sonucu_Goster(masaServisi.QrYenile(masaId.Value));
            MasalariListele(masaId);
        }

        private void btnQrKaydet_Click(object sender, EventArgs e)
        {
            if (aktifQr == null || dgwMasalar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce bir masa seçin!");
                return;
            }

            string masaNo = dgwMasalar.CurrentRow.Cells["MasaNo"].Value.ToString();

            using (var kaydet = new SaveFileDialog())
            {
                kaydet.Filter = "PNG Resmi|*.png";
                kaydet.FileName = "Masa_" + masaNo + "_QR.png";
                kaydet.Title = "QR kodu kaydet (masaya basılacak)";

                if (kaydet.ShowDialog() == DialogResult.OK)
                {
                    aktifQr.Save(kaydet.FileName, ImageFormat.Png);
                    MessageBox.Show("QR kod kaydedildi:\n" + kaydet.FileName);
                }
            }
        }

        private void btnDurumIlerlet_Click(object sender, EventArgs e)
        {
            int? masaId = SeciliMasaId();
            if (!masaId.HasValue || dgwMasaSiparisleri.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir masa ve o masanın bir siparişini seçin!");
                return;
            }

            int siparisId = Convert.ToInt32(dgwMasaSiparisleri.CurrentRow.Cells["SiparisID"].Value);
            Sonucu_Goster(masaServisi.SiparisDurumuIlerlet(siparisId, masaId.Value));
            SeciliMasayiGoster();
        }

        private void btnMasayiBosalt_Click(object sender, EventArgs e)
        {
            int? masaId = SeciliMasaId();
            if (!masaId.HasValue)
            {
                MessageBox.Show("Lütfen bir masa seçin!");
                return;
            }

            Sonucu_Goster(masaServisi.MasayiBosalt(masaId.Value));
            MasalariListele(masaId);
        }
    }
}
