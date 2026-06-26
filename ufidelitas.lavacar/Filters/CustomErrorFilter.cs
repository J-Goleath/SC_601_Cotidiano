using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ufidelitas.lavacar.Filters
{
    public class CustomErrorFilter : HandleErrorAttribute
    {
        public override void OnException(ExceptionContext filterContext)
        {
            filterContext.ExceptionHandled = true;
            filterContext.Result = new ViewResult
            {
                ViewName = "Error"
            };

            Log.Error($"Error: {filterContext.Exception.ToString()}");

            base.OnException(filterContext);
        }
    }
}