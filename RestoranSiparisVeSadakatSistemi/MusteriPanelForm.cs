using System;
using System.Linq;
using System.Windows.Forms;
using RestoranSiparisVeSadakatSistemi.Data;
using RestoranSiparisVeSadakatSistemi.Services;

namespace RestoranSiparisVeSadakatSistemi
{
    // Hafta 13: Müşteri paneli - QR ile sipariş, kendi siparişleri, puan bakiyesi ve hareketleri, kişisel öneri.
    // Müşteri burada yalnızca kendi bilgilerini görür; ciro, rapor, ürün ve masa yönetimi bu panelde yoktur.
    public partial class MusteriPanelForm : Form
    {
        private readonly OneriServisi oneriServisi = new OneriServisi();

        public MusteriPanelForm()
        {
            InitializeComponent();
        }

        private void MusteriPanelForm_Load(object sender, EventArgs e)
        {
            if (!Oturum.AcikMi)
            {
                MessageBox.Show("Lütfen önce giriş yapın.");
                BeginInvoke(new Action(Close));
                return;
            }

            lblHosgeldin.Text = "Hoş geldiniz, " + Oturum.AdSoyad;
            this.Text = "Müşteri Paneli - " + Oturum.AdSoyad;

            try
            {
                BilgileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilgiler yüklenemedi: " + ex.Message);
            }
        }

        // Puan bakiyesi, siparişlerim ve puan hareketlerim (yalnızca oturumdaki müşteri)
        private void BilgileriYukle()
        {
            int benimId = Oturum.MusteriID;

            using (var db = new AppDbContext())
            {
                int bakiye = db.Musteriler.Where(m => m.MusteriID == benimId).Select(m => m.Toplampuan).FirstOrDefault();
                int harcanabilir = (bakiye / PuanServisi.HarcamaBirimi) * PuanServisi.HarcamaBirimi;
                lblPuan.Text = "Puan bakiyeniz: " + bakiye + "  (" + PuanServisi.IndirimTutari(harcanabilir).ToString("N2") +
                               " TL indirime denk; siparişte \"Puan kullan\" ile harcayabilirsiniz)";

                dgwSiparislerim.DataSource = db.Siparisler
                    .Where(s => s.MusteriID == benimId)
                    .OrderByDescending(s => s.Tarih)
                    .Select(s => new
                    {
                        SiparisNo = s.SiparisID,
                        s.Tarih,
                        Masa = (int?)s.Masa.MasaNo,
                        Tutar = s.ToplamTutar,
                        Indirim = s.IndirimTutari,
                        Puan = s.KazanilanPuan,
                        s.Durum
                    })
                    .ToList();

                dgwPuanHareketleri.DataSource = db.PuanHareketleri
                    .Where(p => p.MusteriID == benimId)
                    .OrderByDescending(p => p.Tarih)
                    .Select(p => new
                    {
                        p.Tarih,
                        SiparisNo = p.SiparisID,
                        p.Puan,
                        Islem = p.Puan >= 0 ? "Kazanıldı" : "Harcandı"
                    })
                    .ToList();
            }

            if (dgwSiparislerim.Columns["Tutar"] != null) dgwSiparislerim.Columns["Tutar"].DefaultCellStyle.Format = "N2";
            if (dgwSiparislerim.Columns["Indirim"] != null) dgwSiparislerim.Columns["Indirim"].DefaultCellStyle.Format = "N2";
        }

        private void btnQrSiparis_Click(object sender, EventArgs e)
        {
            QrSiparisForm qrFormu = new QrSiparisForm();
            qrFormu.FormClosed += (s, e2) =>
            {
                try { BilgileriYukle(); } catch { }   // Yeni sipariş ve puan hemen görünsün
                this.Show();
            };
            qrFormu.Show();
            this.Hide();
        }

        private async void btnOneriAl_Click(object sender, EventArgs e)
        {
            btnOneriAl.Enabled = false;
            btnOneriAl.Text = "Hazırlanıyor...";
            lstOneriler.Items.Clear();
            lblKampanya.Text = "";

            try
            {
                OneriSonucu oneri = await oneriServisi.OneriAlAsync(Oturum.MusteriID);

                for (int i = 0; i < oneri.Urunler.Count; i++)
                {
                    lstOneriler.Items.Add(oneri.Urunler[i] + " – " + oneri.Nedenler[i]);
                }

                lblKampanya.Text = "Kampanya: " + oneri.Kampanya + Environment.NewLine +
                                   (oneri.YapayZekaMi ? "Kaynak: Yapay zekâ (Gemini). " : "Kaynak: Yedek öneri. ") + oneri.Bilgi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öneri alınırken hata oluştu: " + ex.Message);
            }
            finally
            {
                btnOneriAl.Enabled = true;
                btnOneriAl.Text = "BANA ÖNERİ GETİR";
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();   // Giriş ekranı FormClosed olayında oturumu kapatır
        }
    }
}
