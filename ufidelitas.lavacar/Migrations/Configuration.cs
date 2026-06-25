extern alias efalias;

namespace ufidelitas.lavacar.Migrations
{
    using efalias::System.Data.Entity.Migrations;
    using System;
    using System.Linq;
    using DbMigrationsConfiguration = efalias::System.Data.Entity.Migrations.DbMigrationsConfiguration;

    internal sealed class Configuration : DbMigrationsConfiguration<ufidelitas.lavacar.infrastructure.DbContexts.LavacarContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(ufidelitas.lavacar.infrastructure.DbContexts.LavacarContext context)
        {
        }
    }
}