using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ufidelitas.lavacar.Mappings;

namespace ufidelitas.lavacar.App_Start
{
    public class AutoMapperConfig
    {
        public static IMapper MapperInstance { get; set; }

        public static void RegisterMappings()
        {
            var configuration = new MapperConfiguration(config =>
            {
                config.AddProfile<AutoMapperProfile>();
            });

            configuration.AssertConfigurationIsValid();
            MapperInstance = configuration.CreateMapper();
        }
    }
}