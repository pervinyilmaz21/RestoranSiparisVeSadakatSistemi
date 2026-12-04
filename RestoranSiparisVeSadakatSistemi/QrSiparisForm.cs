using System;
using System.Drawing;
using System.Windows.Forms;
using RestoranSiparisVeSadakatSistemi.Services;

namespace RestoranSiparisVeSadakatSistemi
{
    // Hafta 11: Müşterinin masadaki QR kodu okuttuğu ekran (telefon kamerası yerine QR resmi seçilir)
    public partial class QrSiparisForm : Form
    {
        private readonly MasaServisi masaServisi = new MasaServisi();
        private QrDogrulamaSonucu dogrulama;   // Son okunan QR'ın doğrulama sonucu
        private Bitmap okunanResim;

        public QrSiparisForm()
        {
            InitializeComponent();
        }

        private void QrSiparisForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            picQr.Image = null;
            okunanResim?.Dispose();
        }

        private void EkraniSifirla()
        {
            dogrulama = null;
            btnSipariseBasla.Enabled = false;
            picQr.Image = null;
            okunanResim?.Dispose();
            okunanResim = null;
            lblSonuc.Text = "Masadaki QR kodu okutun.";
            lblSonuc.ForeColor = Color.Black;
        }

        private void btnQrSec_Click(object sender, EventArgs e)
        {
            using (var ac = new OpenFileDialog())
            {
                ac.Filter = "Resim Dosyaları|*.png;*.jpg;*.jpeg;*.bmp";
                ac.Title = "Masadaki QR kodun resmini seçin";

                if (ac.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                EkraniSifirla();

                try
                {
                    // Dosyanın kilitli kalmaması için resmin bir kopyası alınır
                    using (var dosyadakiResim = new Bitmap(ac.FileName))
                    {
                        okunanResim = new Bitmap(dosyadakiResim);
                    }
                    picQr.Image = okunanResim;

                    // QR okuma + doğrulama (biçim, masa, aktiflik, gizli anahtar)
                    string qrMetni = MasaServisi.QrResmiOku(okunanResim);
                    dogrulama = masaServisi.QrDogrula(qrMetni);

                    lblSonuc.Text = dogrulama.Mesaj;
                    lblSonuc.ForeColor = dogrulama.Gecerli ? Color.DarkGreen : Color.DarkRed;
                    btnSipariseBasla.Enabled = dogrulama.Gecerli;
                }
                catch (Exception ex)
                {
                    dogrulama = null;
                    btnSipariseBasla.Enabled = false;
                    lblSonuc.Text = "Resim okunamadı: " + ex.Message;
                    lblSonuc.ForeColor = Color.DarkRed;
                }
            }
        }

        private void btnSipariseBasla_Click(object sender, EventArgs e)
        {
            if (dogrulama == null || !dogrulama.Gecerli)
            {
                MessageBox.Show("Önce geçerli bir masa QR kodu okutun!");
                return;
            }

            // Masa-sipariş bağlama: sipariş ekranı QR'daki masa için açılır, masa elle değiştirilemez
            var siparisFormu = new SiparisYonetimForm(dogrulama.MasaID, dogrulama.MasaNo);
            siparisFormu.FormClosed += (s, e2) => { EkraniSifirla(); this.Show(); };
            siparisFormu.Show();
            this.Hide();
        }
    }
}
