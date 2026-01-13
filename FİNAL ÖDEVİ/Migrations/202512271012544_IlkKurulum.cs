namespace FİNAL_ÖDEVİ.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IlkKurulum : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Ogrencis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(),
                        Bolum = c.String(),
                        Puan = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Ogrencis");
        }
    }
}
