using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ufidelitas.lavacar.Mappings;

namespace ufidelitas.lavacar.App_Start
{
    public class AutoMapperConfig
    {
        public static IMapper MapperInstance {  get; set; }

        public static void RegisterMappins() 
        {
            var configuration = new MapperConfiguration(config => { 
                config.AddProfile<AutoMapperProfile>();
            }, NullLoggerFactory.Instance);

            configuration.AssertConfigurationIsValid();
            MapperInstance = configuration.CreateMapper();
        }
    }
}