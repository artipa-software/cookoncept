using Nop.Plugin.Pickup.Zasilkovna.Controllers;
using Nop.Plugin.Pickup.Zasilkovna.Services;
using Nop.Services.Events;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Web.Framework.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Nop.Plugin.Pickup.Zasilkovna.Event
{
	public class ZasilkovnaAdminCustomer : IConsumer<AdminTabStripCreated>
	{
		private readonly IOrderService _orderService;
		private readonly ILogger _logger;
		private readonly ILocalizationService _localizationService;
		private readonly IZasilkovnaAPI _zasilkovnaAPI;
		private readonly IZasilkovnaPickupPointService _zasilkovnaPickupPointService;

		public ZasilkovnaAdminCustomer(IOrderService orderService, ILogger logger, ILocalizationService localizationService, IZasilkovnaAPI zasilkovnaAPI, IZasilkovnaPickupPointService zasilkovnaPickupPointService)
		{
			_orderService = orderService;
			_logger = logger;
			_localizationService = localizationService;
			_zasilkovnaAPI = zasilkovnaAPI;
			_zasilkovnaPickupPointService = zasilkovnaPickupPointService;
		}

		public void HandleEvent(AdminTabStripCreated eventMessage)
		{
			if (eventMessage.TabStripName == "order-edit")
			{

				ZasilkovnaAPIWidgetController controller = new ZasilkovnaAPIWidgetController(_orderService,_logger,_localizationService,_zasilkovnaAPI,_zasilkovnaPickupPointService);
				int OrderId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["id"]);
				var actionName = "CreatePacket";
				var controllerName = "ZasilkovnaAPIWidget";
				var routeValues = new RouteValueDictionary()
								  {
									  {"Namespaces", "Nop.Plugin.Pickup.Zasilkovna.Controllers"},
									  {"area", null},
									  {"id", OrderId}
								  };
				var urlHelper = new UrlHelper(eventMessage.Helper.ViewContext.RequestContext).Action(actionName, controllerName, routeValues);



				StringBuilder sb = new StringBuilder();
				sb.Append("<script>");
				sb.Append("$(document).ready(function() {");
				sb.Append("$('#order-edit > .nav-tabs').append('<li><a data-tab-name=\"spc-zasilkovna-api\" data-toggle=\"tab\" href=\"#spc-zasilkovna-api\">Zásilkovna API</a></li>');");
				sb.Append("$('#order-edit > .tab-content').append('<div class=\"tab-pane\" id=\"spc-zasilkovna-api\"> Loading...</div>');});");
				sb.Append("$(document).on('click', 'a[data-tab-name=spc-zasilkovna-api]', function() {$(this).tab('show');");
				sb.Append("$.ajax({async: true,cache: false,type: \"GET\",url:\"" + urlHelper + "\"}).done(function(data) {$('#spc-zasilkovna-api').html(data);}); });");
				sb.Append("</script>");
				eventMessage.BlocksToRender.Add(new MvcHtmlString(sb.ToString()));

			}
		}
	}
}
