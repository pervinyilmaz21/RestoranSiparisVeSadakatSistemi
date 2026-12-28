using RestoranSiparisVeSadakatSistemi.Models;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;



namespace RestoranSiparisVeSadakatSistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("Server=.\\SQLEXPRESS;Database=RestoranSiparisDb;Trusted_Connection=True;")
        {
        }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisDetay> SiparisDetaylari { get; set; }
        public DbSet<PuanHareket> PuanHareketleri { get; set; }
        public DbSet<Odeme> Odemeler {  get; set; }
        public DbSet<Masa> Masalar { get; set; }   // Hafta 11

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Hafta 13: WithMany() yerine Siparis.PuanHareketleri verildi; fazladan oluşan Siparis_SiparisID sütunu kalkar
            modelBuilder.Entity<PuanHareket>()
                .HasRequired(p => p.Siparis)
                .WithMany(s => s.PuanHareketleri)
                .HasForeignKey(p => p.SiparisID)
                .WillCascadeOnDelete(false);

            // Hafta 13 (hata düzeltme): Ürün silinince geçmiş sipariş satırları da siliniyordu (cascade delete).
            // Artık siparişte kullanılmış bir ürün veritabanı seviyesinde de silinemez.
            modelBuilder.Entity<SiparisDetay>()
                .HasRequired(d => d.Urun)
                .WithMany(u => u.SiparisDetaylari)
                .HasForeignKey(d => d.UrunID)
                .WillCascadeOnDelete(false);
            base.OnModelCreating(modelBuilder);
        }
    }
}

       
