using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ufidelitas.lavacar.Models
{
    public abstract class Vehiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La placa es requerida")]
        [RegularExpression(@"^([A-Za-z]{3}\-?\d{3}|\d{6})$", ErrorMessage = "Formato válido es ABC123 o 123456")]
        public string Placa { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "La marca debe tener entre 2 y 50 caracteres.")]
        public string Marca { get; set; }

        public string Modelo { get; set; }

        public bool Borado { get; set; }
    }
}