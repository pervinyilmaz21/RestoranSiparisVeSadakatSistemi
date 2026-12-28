namespace RestoranSiparisVeSadakatSistemi.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<RestoranSiparisVeSadakatSistemi.Data.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(RestoranSiparisVeSadakatSistemi.Data.AppDbContext context)
        {
            // Hafta 13: Sistemde hiç yönetici yoksa (ilk kurulum, başka bilgisayar) varsayılan yönetici hesabı oluşturulur.
            // Giriş: yonetici@restoran.test / Yonetici123!  (README'de yazılı; gerçek kullanımda değiştirilmelidir)
            if (!context.Musteriler.Any(m => m.Rol == "Yonetici"))
            {
                context.Musteriler.Add(new RestoranSiparisVeSadakatSistemi.Models.Musteri
                {
                    AdSoyad = "Restoran Yöneticisi",
                    Eposta = "yonetici@restoran.test",
                    Telefon = "",
                    SifreHash = SifreYardimcisi.SifreHashle("Yonetici123!"),
                    Rol = "Yonetici",
                    Toplampuan = 0
                });
                context.SaveChanges();
            }
        }
    }
}
