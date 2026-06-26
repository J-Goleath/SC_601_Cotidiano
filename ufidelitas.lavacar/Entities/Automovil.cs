using System.Collections.Generic;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.Entities
{
    public class Automovil : Vehiculo
    {
        public TipoMotores TipoMotor { get; set; }

        public List<TipoLavados> TipoLavados
        {
            get
            {
                return new List<TipoLavados>
                {
                    Models.TipoLavados.Interior,
                    Models.TipoLavados.Exterior,
                    Models.TipoLavados.Completo
                };
            }
        }
    }
}