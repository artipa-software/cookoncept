using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Http.Extensions;
using Nop.Plugin.Payments.GoPay.Models;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Payments;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nop.Plugin.Payments.GoPay.Components
{
    /// <summary>
    /// Represents payment info view component
    /// </summary>
    [ViewComponent(Name = GoPayDefaults.VIEW_COMPONENT_NAME)]
    public class GoPayViewComponent : ViewComponent
    {
        private readonly ILocalizationService _localizationService;
        private readonly PaymentSettings _paymentSettings;
        
        public GoPayViewComponent(CurrencySettings currencySettings,
            ICountryService countryService,
            ICurrencyService currencyService,
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            IOrderTotalCalculationService orderTotalCalculationService,
            IShoppingCartService shoppingCartService,
            IStateProvinceService stateProvinceService,
            IStoreContext storeContext,
            IWorkContext workContext,
            GoPaySettings goPaySettings,
            PaymentSettings paymentSettings)
        {
            _localizationService = localizationService;
            _paymentSettings = paymentSettings;
        }

        /// <summary>
        /// Generate an order GUID
        /// </summary>
        /// <param name="processPaymentRequest">Process payment request</param>
        

        public IViewComponentResult Invoke(string widgetZone, object additionalData)
        {
            var model = new PaymentInfoModel();
                       

            return View("~/Plugins/Payments.GoPay/Views/PaymentInfo.cshtml", model);
        }
    }
}
