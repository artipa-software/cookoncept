using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Plugin.ImportExport.ISPremier;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ImportExport.ISPremier.Infrastructure
{
    /// <summary>
    /// Represents plugin route provider
    /// </summary>
    public class RouteProvider : IRouteProvider
    {
        /// <summary>
        /// Register routes
        /// </summary>
        /// <param name="endpointRouteBuilder">Route builder</param>
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(ISPremierDefaults.ConfigurationRouteName, "Plugins/ImportExport/ISPremier",
                new { controller = "ISPremier", action = "Configure" });

            endpointRouteBuilder.MapControllerRoute(ISPremierDefaults.ConfigurationRouteName, "Plugins/ImportExport/ImportOldUsers",
               new { controller = "ImportOldDb", action = "ImportCustomers" });

            endpointRouteBuilder.MapControllerRoute(ISPremierDefaults.ConfigurationRouteName, "Plugins/ImportExport/ImportOldDb",
               new { controller = "ImportOldDb", action = "ImportBlog" });

            endpointRouteBuilder.MapControllerRoute(ISPremierDefaults.ConfigurationRouteName, "Plugins/ImportExport/ImportOldDb",
               new { controller = "ImportOldDb", action = "SendNewWebAnnouncement" });

            endpointRouteBuilder.MapControllerRoute(ISPremierDefaults.ConfigurationRouteName, "Plugins/ImportExport/XmlFeed/{manufacturerName?}",
               new { controller = "Feed", action = "GetXml" });

            endpointRouteBuilder.MapControllerRoute(ISPremierDefaults.ConfigurationRouteName, "Plugins/ImportExport/ZasilkovnaXml/{apiKey?}",
                new { controller = "Feed", action = "GetZasilkovnaXml" });

        }

        /// <summary>
        /// Gets a priority of route provider
        /// </summary>
        public int Priority => 0;
    }
}