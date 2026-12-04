using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestoranSiparisVeSadakatSistemi.Models
{
    // Hafta 11: Masa QR Sipariş Modülü - masa tablosu
    public class Masa
    {
        [Key]
        public int MasaID { get; set; }

        [Index(IsUnique = true)]          // Aynı masa numarası iki kez eklenemez
        public int MasaNo { get; set; }

        public int Kapasite { get; set; } = 4;

        [Required, MaxLength(64)]
        public string QrAnahtari { get; set; }   // QR içindeki gizli anahtar (sahte siparişi önlemek için)

        [Required, MaxLength(20)]
        public string Durum { get; set; } = "Boş";   // "Boş" / "Dolu"

        public bool AktifMi { get; set; } = true;     // Pasif masaya sipariş verilemez

        public virtual ICollection<Siparis> Siparisler { get; set; }   // Bir masanın birden çok siparişi olabilir
    }
}
