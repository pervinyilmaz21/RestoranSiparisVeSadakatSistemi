using System;
using System.Windows.Forms;
using RestoranSiparisVeSadakatSistemi.Services;

namespace RestoranSiparisVeSadakatSistemi
{
    // Hafta 13: Yönetici ekranlarının açılışında yapılan ikinci kontrol.
    // Bir buton yanlışlıkla görünür kalsa bile müşteri bu ekranları kullanamaz.
    internal static class YetkiKontrolu
    {
        public static bool YoneticiMi(Form form)
        {
            if (Oturum.YoneticiMi)
            {
                return true;
            }

            MessageBox.Show("Bu ekran yalnızca yönetici içindir.", "Yetkisiz erişim",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            form.BeginInvoke(new Action(form.Close));   // Load bittikten sonra formu kapat
            return false;
        }
    }
}
