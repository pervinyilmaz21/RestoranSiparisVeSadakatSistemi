namespace RestoranSiparisVeSadakatSistemi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Hafta13_UrunKorumaVePuanIndirimi : DbMigration
    {
        // Hafta 13: EF'in otomatik ürettiği sürüm dolu olan SiparisID sütununu silip boş olan Siparis_SiparisID
        // sütununu onun yerine koymaya çalışıyordu (veri kaybı + hata). Elle düzeltildi:
        // dolu SiparisID sütunu korunur, gereksiz Siparis_SiparisID sütunu kaldırılır.
        public override void Up()
        {
            // 1) Ürün silinince sipariş satırlarının da silinmesini (cascade delete) kaldır
            DropForeignKey("dbo.SiparisDetays", "UrunID", "dbo.Uruns");
            AddForeignKey("dbo.SiparisDetays", "UrunID", "dbo.Uruns", "UrunID");

            // 2) PuanHarekets tablosundaki gereksiz Siparis_SiparisID sütununu kaldır
            DropForeignKey("dbo.PuanHarekets", "Siparis_SiparisID", "dbo.Siparis");
            DropIndex("dbo.PuanHarekets", new[] { "Siparis_SiparisID" });
            DropColumn("dbo.PuanHarekets", "Siparis_SiparisID");

            // 3) Puanla indirim için yeni sütunlar (eski siparişlerde 0)
            AddColumn("dbo.Siparis", "KullanilanPuan", c => c.Int(nullable: false, defaultValue: 0));
            AddColumn("dbo.Siparis", "IndirimTutari", c => c.Decimal(nullable: false, precision: 18, scale: 2, defaultValue: 0m));
        }

        public override void Down()
        {
            DropColumn("dbo.Siparis", "IndirimTutari");
            DropColumn("dbo.Siparis", "KullanilanPuan");

            AddColumn("dbo.PuanHarekets", "Siparis_SiparisID", c => c.Int());
            CreateIndex("dbo.PuanHarekets", "Siparis_SiparisID");
            AddForeignKey("dbo.PuanHarekets", "Siparis_SiparisID", "dbo.Siparis", "SiparisID");

            DropForeignKey("dbo.SiparisDetays", "UrunID", "dbo.Uruns");
            AddForeignKey("dbo.SiparisDetays", "UrunID", "dbo.Uruns", "UrunID", cascadeDelete: true);
        }
    }
}
