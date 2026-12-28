using System;

namespace RestoranSiparisVeSadakatSistemi.Services
{
    // Hafta 13: Sadakat puanı kuralları (kazanma ve harcama) tek yerde
    public static class PuanServisi
    {
        public const decimal KazanimTutari = 10m;      // Her 10 TL'lik ödeme 1 puan kazandırır
        public const int HarcamaBirimi = 100;          // Puan 100'lük paketler hâlinde harcanır
        public const decimal BirimIndirimTL = 10m;     // 100 puan = 10 TL indirim
        public const decimal EnFazlaIndirimOrani = 0.5m; // İndirim sepet tutarının en fazla %50'si olabilir

        // Ödenen tutara göre kazanılan puan (küsurat atılır, 0 veya negatif tutar puan kazandırmaz)
        public static int KazanilanPuan(decimal odenenTutar)
        {
            if (odenenTutar <= 0)
            {
                return 0;
            }
            return (int)Math.Floor(odenenTutar / KazanimTutari);
        }

        // Bakiyeden bu sepet için en fazla kaç puan kullanılabilir?
        // Kurallar: 100'ün katları, bakiyeyi geçemez, indirim sepetin %50'sini geçemez.
        public static int KullanilabilirPuan(int bakiye, decimal sepetTutari)
        {
            if (bakiye < HarcamaBirimi || sepetTutari <= 0)
            {
                return 0;
            }

            int bakiyeylePaket = bakiye / HarcamaBirimi;
            int tutarlaPaket = (int)Math.Floor(sepetTutari * EnFazlaIndirimOrani / BirimIndirimTL);
            int paket = Math.Min(bakiyeylePaket, tutarlaPaket);

            return paket * HarcamaBirimi;
        }

        // Kullanılan puanın TL karşılığı
        public static decimal IndirimTutari(int kullanilanPuan)
        {
            if (kullanilanPuan <= 0)
            {
                return 0;
            }
            return (kullanilanPuan / HarcamaBirimi) * BirimIndirimTL;
        }
    }
}
