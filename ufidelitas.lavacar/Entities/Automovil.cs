extern alias efalias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.Entities
{
    public class Automovil : Vehiculo
    {
        [global::System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public TipoMotores TipoMotor { get; set; }

        [global::System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public override List<TipoLavados> TipoLavados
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