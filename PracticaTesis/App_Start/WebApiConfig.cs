using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http;

namespace PracticaTesis
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Format configuration - JSON only
            config.Formatters.Clear();
            config.Formatters.Add(new JsonMediaTypeFormatter());

            // Rutas de API web
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
