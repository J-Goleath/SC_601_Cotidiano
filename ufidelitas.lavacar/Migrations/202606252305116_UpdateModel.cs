namespace ufidelitas.lavacar.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateModel : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Vehiculoes", name: "Descriminator", newName: "Discriminator");
        }
        
        public override void Down()
        {
            RenameColumn(table: "dbo.Vehiculoes", name: "Discriminator", newName: "Descriminator");
        }
    }
}
