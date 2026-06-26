using System.Collections.Generic;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.Entities
{
    public class Motocicleta : Vehiculo
    {
        public List<TipoLavados> TipoLavados
        {
            get
            {
                return new List<TipoLavados>
                {
                    Models.TipoLavados.Exterior
                };
            }
        }
    }
}