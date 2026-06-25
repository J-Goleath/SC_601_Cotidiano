using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.infrastructure.Repositories
{
    public interface IVehiculoRepository : IRepository<Vehiculo>
    {
        bool ExistePlaca(string placa);
    }
}
