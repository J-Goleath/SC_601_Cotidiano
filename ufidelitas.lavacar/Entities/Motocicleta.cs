extern alias efalias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.Entities
{
    public class Motocicleta : Vehiculo
    {
        [global::System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public override List<TipoLavados> TipoLavados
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