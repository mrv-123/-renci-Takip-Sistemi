namespace FİNAL_ÖDEVİ.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PuanDuzeltme : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Ogrencis", "Puan", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Ogrencis", "Puan", c => c.Int(nullable: false));
        }
    }
}
