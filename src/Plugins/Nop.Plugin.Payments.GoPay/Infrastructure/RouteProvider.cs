using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Payments.GoPay.Infrastructure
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
            endpointRouteBuilder.MapControllerRoute("Plugin.Payments.GoPay.Configure", "Plugins/GoPay/Configure",
                new { controller = "GoPay", action = "Configure", area = AreaNames.Admin });

            endpointRouteBuilder.MapControllerRoute("Plugin.Payments.GoPay.Return", "Plugins/GoPay/Return",
                new { controller = "GoPay", action = "HandleReturn" });

            /*
                endpointRouteBuilder.MapControllerRoute(GoPayDefaults.WebhookRouteName, "Plugins/GoPay/CreatePayment",
                new { controller = "GoPayWebhook", action = "CreatePayment" });
            */

            endpointRouteBuilder.MapControllerRoute("Plugin.Payments.GoPay.Notify", "Plugins/GoPay/Notify",
                new { controller = "GoPay", action = "Notify" });


        }

        /// <summary>
        /// Gets a priority of route provider
        /// </summary>
        public int Priority => 0;
    }
}