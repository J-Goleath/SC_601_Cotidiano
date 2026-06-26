using System;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using ufidelitas.lavacar.infrastructure.DbContexts;

namespace ufidelitas.lavacar.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<LavacarContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(LavacarContext context)
        {
        }
    }
}