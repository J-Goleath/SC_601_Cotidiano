using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ufidelitas.lavacar.infrastructure.DbContexts;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.infrastructure.Repositories
{
    public class VehiculoRepository : Repository<Vehiculo>, IVehiculoRepository
    {
        public VehiculoRepository(LavacarContext context) : base(context) { }

        public bool ExistePlaca(string placa)
        {
            return Context.Vehiculos.Any
                        (s => s.Placa.Equals(placa, StringComparison.OrdinalIgnoreCase));
        }
    }
}