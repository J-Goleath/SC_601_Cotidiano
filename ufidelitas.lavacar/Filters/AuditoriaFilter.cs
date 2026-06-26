using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ufidelitas.lavacar.Filters
{
    public class AuditoriaFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            var actionName = filterContext.ActionDescriptor.ActionName;
            Log.Information($"Ejecutando: {controllerName}/{actionName}");

            base.OnActionExecuting(filterContext);
        }
    }
}