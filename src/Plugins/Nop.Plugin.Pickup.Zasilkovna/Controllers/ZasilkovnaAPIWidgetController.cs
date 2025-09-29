using Nop.Core;
using Nop.Core.Infrastructure;
using Nop.Plugin.Pickup.Zasilkovna.Models;
using Nop.Plugin.Pickup.Zasilkovna.Services;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Nop.Plugin.Pickup.Zasilkovna.Controllers
{
	public class ZasilkovnaAPIWidgetController : BasePluginController
	{
		private readonly IOrderService _orderService;
		private readonly ILogger _logger;
		private readonly ILocalizationService _localization;
		private readonly IZasilkovnaAPI _zasilkovnaAPI;
		private readonly IZasilkovnaPickupPointService _zasilkovnaPickupPointService;

		private const string dirPath = "~/Content/files/zasilkovna/";

		public ZasilkovnaAPIWidgetController(IOrderService orderService, ILogger logger, ILocalizationService localization, IZasilkovnaAPI zasilkovnaAPI, IZasilkovnaPickupPointService zasilkovnaPickupPointService)
		{
			_orderService = orderService;
			_logger = logger;
			_localization = localization;
			_zasilkovnaAPI = zasilkovnaAPI;
			_zasilkovnaPickupPointService = zasilkovnaPickupPointService;
		}

		[AdminAuthorize]
		public ActionResult CreatePacket(int id)
		{
			OrderPacketViewModel viewModel = new OrderPacketViewModel();
			var order = _orderService.GetOrderById(id);

			if (order != null && order.PickupAddressId.HasValue)
			{
				viewModel.Number = order.CustomOrderNumber;

				var pickupPointId = order.ShippingRateComputationMethodSystemName.Split(new[] { "___" }, StringSplitOptions.None)[0];

				var pickUpPoint = _zasilkovnaPickupPointService.GetStorePickupPointById(Int32.Parse(pickupPointId));

				if (pickUpPoint != null)
				{

					viewModel.AddressId = (uint)pickUpPoint.BranchId;
					viewModel.BranchDescription = pickUpPoint.Description;
					viewModel.Name = order.BillingAddress.FirstName;
					viewModel.Surname = order.BillingAddress.LastName;
					viewModel.Email = order.BillingAddress.Email;
					viewModel.Cod = order.OrderTotal.ToString();
					viewModel.Value = order.OrderTotal.ToString();
					viewModel.Phone = order.BillingAddress.PhoneNumber;
					var storeContext = EngineContext.Current.Resolve<IStoreContext>();
					viewModel.Eshop = storeContext.CurrentStore.Name;



				}
				else
				{
					pickUpPoint = new Domain.ZasilkovnaPickupPoint();
				}
			}

			return View("~/Plugins/Pickup.Zasilkovna/Views/CreatePacket.cshtml", viewModel);
		}


		[AdminAuthorize]
		[HttpPost]
		public JsonResult CreatePacket(OrderPacketViewModel packet)
		{
			var apiResult = _zasilkovnaAPI.CreatePacket(packet);

			if (apiResult.Sucess)
			{
				SuccessNotification(_localization.GetResource("Admin.Plugins.Saved"));
				return Json(apiResult);
			}
			else
			{
				ErrorNotification("Chyba");
				return Json(apiResult);

			}
		}


		[AdminAuthorize]
		public ActionResult PrintPackage(int OrderId, int format)
		{
			var pdfBytes = _zasilkovnaAPI.PrintPacket(OrderId, format);
			if (pdfBytes.Length > 0)
			{
					string fileName = OrderId+".pdf";
					return File(pdfBytes, System.Net.Mime.MediaTypeNames.Application.Pdf, fileName);
			}
			else
			{
				return new HttpStatusCodeResult(404);
			}

		}


		private string MapURL(string path)
		{
			string appPath = Server.MapPath("/").ToLower();
			return string.Format("/{0}", path.ToLower().Replace(appPath, "").Replace(@"\", "/"));
		}


		[AdminAuthorize]
		[HttpPost]
		public ActionResult PrintSettings(int OrderId , string path)
		{
			return View("~/Plugins/Pickup.Zasilkovna/Views/PrintSettings.cshtml", path);
		}


	}
}
