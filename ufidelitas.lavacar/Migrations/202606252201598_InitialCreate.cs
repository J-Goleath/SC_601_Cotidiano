using System;
using System.Data.Entity.Migrations;

namespace ufidelitas.lavacar.Migrations
{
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
                "dbo.Vehiculos",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Placa = c.String(nullable: false),
                    Marca = c.String(maxLength: 50),
                    Modelo = c.String(),
                    Borado = c.Boolean(nullable: false),
                    TipoMotor = c.Int(),
                    Discriminator = c.String(nullable: false, maxLength: 128),
                })
                .PrimaryKey(t => t.Id);
        }

        public override void Down()
        {
            DropTable("dbo.Vehiculos");
            DropTable("dbo.Clientes");
        }
    }
}