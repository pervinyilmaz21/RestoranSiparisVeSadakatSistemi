using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace RestoranSiparisVeSadakatSistemi.Models
{
    public class Siparis
    {
        [Key]
        public int SiparisID { get; set; }
        public int? MasaID { get; set; }
        public virtual Masa Masa { get; set; }   // Hafta 11: siparişin verildiği masa (QR ile)
        public int? MusteriID { get; set; }
        public virtual Musteri Musteri { get; set; }

        public DateTime Tarih {  get; set; }= DateTime.Now;
        public decimal ToplamTutar {  get; set; }
        public string Durum { get; set; } = "Hazırlanıyor";
        public int KazanilanPuan { get; set; } = 0;
        public int KullanilanPuan { get; set; } = 0;        // Hafta 13: siparişte harcanan sadakat puanı
        public decimal IndirimTutari { get; set; } = 0;     // Hafta 13: puanla yapılan indirim (TL)

        public virtual ICollection<SiparisDetay> SiparisDetaylari { get; set; }   // Hafta 13: ad Türkçe karaktersiz yapıldı
        public virtual ICollection<PuanHareket> PuanHareketleri{ get; set; }
    }
}
