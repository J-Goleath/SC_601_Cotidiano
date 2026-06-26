using System.Web;
using System.Web.Mvc;
using ufidelitas.lavacar.Filters;

namespace ufidelitas.lavacar
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new CustomErrorFilter());
        }
    }
}