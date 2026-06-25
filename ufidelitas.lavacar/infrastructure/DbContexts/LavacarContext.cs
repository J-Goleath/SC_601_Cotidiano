extern alias efalias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ufidelitas.lavacar.Entities;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.infrastructure.DbContexts
{
    public class LavacarContext : efalias::System.Data.Entity.DbContext
    {
        public LavacarContext() : base("name=Lavacar") { }

        public efalias::System.Data.Entity.DbSet<Vehiculo> Vehiculos { get; set; }

        public efalias::System.Data.Entity.DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(efalias::System.Data.Entity.DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehiculo>()
                .Map<Automovil>(
                    m => {
                        m.Requires("Descriminator").HasValue("AUTO");
                    }
                )
                .Map<Motocicleta>(
                    m => {
                        m.Requires("Descriminator").HasValue("MOTO");
                    }
                );

            base.OnModelCreating(modelBuilder);
        }
    }
}