using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Pickup.Zasilkovna.Infrastructure
{
    public class RouteProvider : IRouteProvider
    {
        public int Priority => 100;

        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute("Plugin.Pickup.Zasilkovna.Create",
                 "Plugins/ZasilkovnaBranch/Create",
                 new { controller = "ZasilkovnaPickupInStore", action = "Create", },
                 new[] { "Nop.Plugin.Pickup.Zasilkovna.Controllers" });

            endpointRouteBuilder.MapControllerRoute("Plugin.Pickup.Zasilkovna.Edit",
                 "Plugins/ZasilkovnaBranch/Edit",
                 new { controller = "ZasilkovnaPickupInStore", action = "Edit" },
                 new[] { "Nop.Plugin.Pickup.Zasilkovna.Controllers" });

            endpointRouteBuilder.MapControllerRoute("Plugin.Pickup.Zasilkovna.CreatePackage",
              "Plugins/ZasilkovnaBranch/CreatePackage",
              new { controller = "ZasilkovnaAPIWidget", action = "CreatePacket" },
              new[] { "Nop.Plugin.Pickup.Zasilkovna.Controllers" });

            endpointRouteBuilder.MapControllerRoute("Plugin.Pickup.Zasilkovna.PrintPackage",
              "Plugins/ZasilkovnaBranch/PrintPackage",
              new { controller = "ZasilkovnaAPIWidget", action = "PrintPackage" },
              new[] { "Nop.Plugin.Pickup.Zasilkovna.Controllers" });

            // nastaveni api 
            endpointRouteBuilder.MapControllerRoute("Plugin.Pickup.Zasilkovna.ApiSettings",
                 "Plugins/ZasilkovnaBranch/ApiSettings",
                 new { controller = "ZasilkovnaPickupInStore", action = "ApiSettings", },
                 new[] { "Nop.Plugin.Pickup.Zasilkovna.Controllers" });

            endpointRouteBuilder.MapControllerRoute("Plugin.Pickup.Zasilkovna.Detail",
             "Plugins/ZasilkovnaBranch/Detail",
             new { controller = "ZasilkovnaPickupInStore", action = "Detail", },
             new[] { "Nop.Plugin.Pickup.Zasilkovna.Controllers" });
        }
    }
}
