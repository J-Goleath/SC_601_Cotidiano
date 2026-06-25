extern alias efalias;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

namespace ufidelitas.lavacar.Models
{
    [TableName("Vehiculos")]
    public abstract class Vehiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La placa es requerida")]
        [RegularExpression(@"^([A-Za-z]{3}\-?\d{3}|\d{6})$", ErrorMessage = "Formato válido es 123456 o ABC456")]
        public string Placa { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "La marca debe tener entre 2 y 50 caracteres.")]
        public string Marca { get; set; }

        public string Modelo { get; set; }

        [global::System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public abstract List<TipoLavados> TipoLavados { get; }

        public bool Borado { get; set; }
    }
}