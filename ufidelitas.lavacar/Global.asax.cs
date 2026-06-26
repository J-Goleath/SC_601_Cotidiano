using AutoMapper;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using ufidelitas.lavacar.App_Start;
using ufidelitas.lavacar.infrastructure.DbContexts;

namespace ufidelitas.lavacar
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            Database.SetInitializer<LavacarContext>(null);

            Log.Logger = new LoggerConfiguration().MinimumLevel.Information().WriteTo.File(Server.MapPath("~Logs/lavacar-.txt"), rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30).WriteTo.Console().WriteTo.Debug().CreateLogger();

            AutoMapperConfig.RegisterMappings();
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_End()
        {
            Log.CloseAndFlush();
        }
}
}