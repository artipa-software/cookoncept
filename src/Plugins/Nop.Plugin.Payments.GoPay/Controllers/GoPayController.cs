using GoPay;
using gmp = GoPay.Model.Payments;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Payments.GoPay.Models;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nop.Plugin.Payments.GoPay.Controllers
{
    
    [AutoValidateAntiforgeryToken]
    public class GoPayController: BasePaymentController
    {
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IWebHelper _webHelper;
        private readonly ShoppingCartSettings _shoppingCartSettings;
        private readonly GoPaySettings _goPaySettings;
        private readonly IOrderService _orderService;
        private readonly IOrderProcessingService _orderProcessingService;

        public GoPayController(ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            ISettingService settingService,
            IStoreContext storeContext,
            IWebHelper webHelper,
            ShoppingCartSettings shoppingCartSettings,
            GoPaySettings goPaySettings,
            IOrderService orderService,
            IOrderProcessingService orderProcessingService)
        {
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _settingService = settingService;
            _storeContext = storeContext;
            _webHelper = webHelper;
            _shoppingCartSettings = shoppingCartSettings;
            _goPaySettings = goPaySettings;
            _orderService = orderService;
            _orderProcessingService = orderProcessingService;
        }

        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public IActionResult Configure()
        {
            if (!_permissionService.Authorize(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            //load settings for a chosen store scope
            var storeScope = _storeContext.ActiveStoreScopeConfiguration;
            var settings = _settingService.LoadSetting<GoPaySettings>(storeScope);

            //prepare model
            var model = new ConfigurationModel
            {
                ClientId = settings.ClientId,
                ClientSecret = settings.ClientSecret,
                ApiUrl = settings.APIUrl,
                GoId = settings.GoId,
                NotificationUrl = settings.NotificationUrl,
                ReturnUrl = settings.ReturnUrl
            };
                        
            //prices and total aren't rounded, so display warning
            if (!_shoppingCartSettings.RoundPricesDuringCalculation)
            {
                var url = Url.Action("AllSettings", "Setting", new { settingName = nameof(ShoppingCartSettings.RoundPricesDuringCalculation) });
                var warning = string.Format(_localizationService.GetResource("Plugins.Payments.GoPay.RoundingWarning"), url);
                _notificationService.WarningNotification(warning, false);
            }

            return View("~/Plugins/Payments.GoPay/Views/Configure.cshtml", model);
        }

        [HttpPost]
        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public IActionResult Configure(ConfigurationModel model)
        {
            if (!_permissionService.Authorize(StandardPermissionProvider.ManagePaymentMethods))
                return AccessDeniedView();

            if (!ModelState.IsValid)
                return RedirectToAction("Configure");

            //load settings for a chosen store scope
            var storeScope = _storeContext.ActiveStoreScopeConfiguration;
            var settings = _settingService.LoadSetting<GoPaySettings>(storeScope);
            
            //set new settings values
            settings.ClientId = model.ClientId;
            settings.ClientSecret = model.ClientSecret;
            settings.APIUrl = model.ApiUrl;
            settings.GoId = model.GoId;
            settings.NotificationUrl = model.NotificationUrl;
            settings.ReturnUrl = model.ReturnUrl;

            _settingService.SaveSetting(settings);

            //save settings
            /*
            _settingService.SaveSettingOverridablePerStore(settings, setting => setting.WebhookId, true, storeScope, false);
            _settingService.SaveSettingOverridablePerStore(settings, setting => setting.ClientId, model.ClientId_OverrideForStore, storeScope, false);
            _settingService.SaveSettingOverridablePerStore(settings, setting => setting.SecretKey, model.SecretKey_OverrideForStore, storeScope, false);
            _settingService.SaveSettingOverridablePerStore(settings, setting => setting.UseSandbox, model.UseSandbox_OverrideForStore, storeScope, false);
            _settingService.SaveSettingOverridablePerStore(settings, setting => setting.PaymentType, model.PaymentTypeId_OverrideForStore, storeScope, false);
            _settingService.SaveSettingOverridablePerStore(settings, setting => setting.ButtonsWidgetZones, model.ButtonsWidgetZones_OverrideForStore, storeScope, false);
            _settingService.ClearCache();
            */

            _notificationService.SuccessNotification(_localizationService.GetResource("Admin.Plugins.Saved"));

            //check credentials
            /*
            var credentialsError = _serviceManager.CheckCredentials(settings);
            if (!string.IsNullOrEmpty(credentialsError))
                _notificationService.ErrorNotification(credentialsError);
            else
                _notificationService.SuccessNotification(_localizationService.GetResource("Plugins.Payments.PayPalSmartPaymentButtons.Credentials.Valid"));
                */

            return RedirectToAction("Configure");
        }

        public IActionResult HandleReturn(string id)
        {
            var connector = new GPConnector(_goPaySettings.APIUrl, _goPaySettings.ClientId, _goPaySettings.ClientSecret);
            var token = connector.GetAppToken("payment-create");

            long paymentId = 0;
            if (!long.TryParse(id, out paymentId))
                return RedirectToAction("Index", "Home", new { area = string.Empty });

            var payment = connector.PaymentStatus(long.Parse(id));

            int orderId = int.Parse(payment.OrderNumber);
            Order order = _orderService.GetOrderById(orderId);

            if (order == null)
                return RedirectToAction("Index", "Home", new { area = string.Empty });

            if (payment.State == gmp.Payment.SessionState.PAID)
            {
                if (order.PaymentStatus != Core.Domain.Payments.PaymentStatus.Paid)
                {
                    order.AuthorizationTransactionId = id;
                    _orderService.UpdateOrder(order);
                    _orderProcessingService.MarkOrderAsPaid(order);
                }
            }
            else
            {
                _orderService.InsertOrderNote(new OrderNote
                {
                    OrderId = order.Id,
                    Note = string.Format("Platba selhala. {0}", payment),
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });
            }

            return RedirectToRoute("CheckoutCompleted", new { orderId = order.Id });
        }

        public IActionResult Notify(string id)
        {
            var connector = new GPConnector(_goPaySettings.APIUrl, _goPaySettings.ClientId, _goPaySettings.ClientSecret);
            var token = connector.GetAppToken("payment-create");

            long paymentId = 0;
            if (!long.TryParse(id, out paymentId))
                return BadRequest("Invalid payment id!");

            var payment = connector.PaymentStatus(paymentId);

            int orderId = int.Parse(payment.OrderNumber);
            Order order = _orderService.GetOrderById(orderId);

            if (order == null)
                return BadRequest(string.Format("No order with no=[{0}]!", orderId));

            if (payment.State == gmp.Payment.SessionState.PAID)
            {
                if (order.PaymentStatus != Core.Domain.Payments.PaymentStatus.Paid)
                {
                    order.AuthorizationTransactionId = id;
                    _orderService.UpdateOrder(order);
                    _orderProcessingService.MarkOrderAsPaid(order);
                }
            }
            else
            {
                _orderService.InsertOrderNote(new OrderNote
                {
                    OrderId = order.Id,
                    Note = string.Format("Platba selhala. {0}", payment),
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });
            }

            return Ok();
        }
    }


}
