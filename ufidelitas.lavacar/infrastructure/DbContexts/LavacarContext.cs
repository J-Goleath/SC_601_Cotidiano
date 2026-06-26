using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.infrastructure.DbContexts
{
    public class LavacarContext : DbContext
    {
        public LavacarContext() : base("name=Lavacar") { }

        public DbSet<Vehiculo> Vehiculos { get; set; }

        public DbSet<Cliente> Clientes { get; set; }
    }
}