namespace RestoranSiparisVeSadakatSistemi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MasaTablosu : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Masas",
                c => new
                    {
                        MasaID = c.Int(nullable: false, identity: true),
                        MasaNo = c.Int(nullable: false),
                        Kapasite = c.Int(nullable: false),
                        QrAnahtari = c.String(nullable: false, maxLength: 64),
                        Durum = c.String(nullable: false, maxLength: 20),
                        AktifMi = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.MasaID)
                .Index(t => t.MasaNo, unique: true);
            
            CreateIndex("dbo.Siparis", "MasaID");
            AddForeignKey("dbo.Siparis", "MasaID", "dbo.Masas", "MasaID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Siparis", "MasaID", "dbo.Masas");
            DropIndex("dbo.Masas", new[] { "MasaNo" });
            DropIndex("dbo.Siparis", new[] { "MasaID" });
            DropTable("dbo.Masas");
        }
    }
}
