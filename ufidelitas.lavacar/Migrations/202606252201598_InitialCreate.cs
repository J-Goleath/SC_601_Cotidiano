extern alias efalias;
using System;

namespace ufidelitas.lavacar.Migrations
{
    using DbMigration = efalias::System.Data.Entity.Migrations.DbMigration;

    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Clientes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Borado = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Vehiculoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Placa = c.String(nullable: false),
                        Marca = c.String(maxLength: 50),
                        Modelo = c.String(),
                        Borado = c.Boolean(nullable: false),
                        TipoMotor = c.Int(),
                        Descriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Vehiculoes");
            DropTable("dbo.Clientes");
        }
    }
}
