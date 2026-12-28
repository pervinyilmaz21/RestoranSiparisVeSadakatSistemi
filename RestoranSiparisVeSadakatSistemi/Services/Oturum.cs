using RestoranSiparisVeSadakatSistemi.Models;

namespace RestoranSiparisVeSadakatSistemi.Services
{
    // Hafta 13: Rol adları (veritabanındaki Musteri.Rol alanında tutulur)
    public static class Roller
    {
        public const string Yonetici = "Yonetici";
        public const string Musteri = "Musteri";
    }

    // Hafta 13: Yetki kuralları - formlardan bağımsız olduğu için birim testiyle test edilebilir
    public static class YetkiServisi
    {
        // Rol "Yonetici" ise true; boşluk ve büyük/küçük harf farkı önemsenmez
        public static bool YoneticiMi(string rol)
        {
            if (string.IsNullOrWhiteSpace(rol))
            {
                return false;
            }
            return string.Equals(rol.Trim(), Roller.Yonetici, System.StringComparison.OrdinalIgnoreCase);
        }

        // Sipariş hangi müşteri adına verilebilir?
        // Yönetici seçtiği herhangi bir müşteri adına (kasa), müşteri yalnızca kendi adına sipariş verebilir.
        public static bool SiparisVerebilirMi(string rol, int oturumMusteriId, int siparisMusteriId)
        {
            if (YoneticiMi(rol))
            {
                return true;
            }
            return oturumMusteriId > 0 && oturumMusteriId == siparisMusteriId;
        }
    }

    // Hafta 13: Giriş yapan kullanıcının bilgisi (program açık kaldığı sürece)
    public static class Oturum
    {
        public static int MusteriID { get; private set; }
        public static string AdSoyad { get; private set; }
        public static string Rol { get; private set; }

        public static bool AcikMi => MusteriID > 0;
        public static bool YoneticiMi => YetkiServisi.YoneticiMi(Rol);

        public static void Baslat(Musteri kullanici)
        {
            MusteriID = kullanici.MusteriID;
            AdSoyad = kullanici.AdSoyad;
            Rol = string.IsNullOrWhiteSpace(kullanici.Rol) ? Roller.Musteri : kullanici.Rol.Trim();
        }

        public static void Kapat()
        {
            MusteriID = 0;
            AdSoyad = null;
            Rol = null;
        }
    }
}
