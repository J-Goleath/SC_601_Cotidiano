using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ufidelitas.lavacar.Entities;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Automovil, Vehiculo>();
        }
    }
}