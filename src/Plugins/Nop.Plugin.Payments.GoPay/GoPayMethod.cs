using GoPay;
using GoPay.Model.Payment;
using GoPay.Model.Payments;
using Microsoft.AspNetCore.Http;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Orders;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Payments;
using Nop.Services.Plugins;
using Nop.Services.Tasks;
using Nop.Web.Framework.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using gpc = GoPay.Common;

namespace Nop.Plugin.Payments.GoPay
{
    public class GoPayMethod : BasePlugin, IPaymentMethod
    {
        private readonly CurrencySettings _currencySettings;
        private readonly ICountryService _countryService;
        private readonly ICurrencyService _currencyService;
        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILocalizationService _localizationService;
        private readonly ILogger _logger;
        private readonly IPaymentService _paymentService;
        private readonly IPageHeadBuilder _pageHeadBuilder;
        private readonly ISettingService _settingService;
        private readonly IScheduleTaskService _scheduleTaskService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IWebHelper _webHelper;
        private readonly GoPaySettings _goPaySettings;
        private readonly IStoreContext _storeContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAddressService _addressService;
        private readonly IWorkContext _workContext;

        public GoPayMethod(CurrencySettings currencySettings,
            ICountryService countryService,
            ICurrencyService currencyService,
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            ILogger logger,
            IPaymentService paymentService,
            IPageHeadBuilder pageHeadBuilder,
            ISettingService settingService,
            IScheduleTaskService scheduleTaskService,
            IStateProvinceService stateProvinceService,
            IWebHelper webHelper,
            GoPaySettings goPaySettings,
            IStoreContext storeContext, 
            IHttpContextAccessor httpContextAccessor,
            IAddressService addressService,
            IWorkContext workContext)
        {
            _currencySettings = currencySettings;
            _countryService = countryService;
            _currencyService = currencyService;
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _localizationService = localizationService;
            _logger = logger;
            _paymentService = paymentService;
            _pageHeadBuilder = pageHeadBuilder;
            _settingService = settingService;
            _scheduleTaskService = scheduleTaskService;
            _stateProvinceService = stateProvinceService;
            _webHelper = webHelper;
            _goPaySettings = goPaySettings;
            _storeContext = storeContext;
            _httpContextAccessor = httpContextAccessor;
            _addressService = addressService;
            _workContext = workContext;
        }

        #region properties
        public bool SupportCapture => true;

        public bool SupportPartiallyRefund => true;

        public bool SupportRefund => true;

        public bool SupportVoid => true;

        public RecurringPaymentType RecurringPaymentType => RecurringPaymentType.Automatic;

        public PaymentMethodType PaymentMethodType => PaymentMethodType.Redirection;

        public bool SkipPaymentInfo => true;

        public string PaymentMethodDescription => _localizationService.GetResource("Plugins.Payment.GoPay.PaymentMethodDescription");
        #endregion


        public override void Install()
        {
            //settings
            _settingService.SaveSetting(new GoPaySettings
            {
                APIUrl = "https://gw.sandbox.gopay.com/api",
                ClientId = "",
                ClientSecret = "",
                GoId = 0,
                NotificationUrl = "",
                ReturnUrl = ""
            });


            //locales
            //_localizationService.AddOrUpdatePluginLocaleResource("Enums.Nop.Plugin.Payments.Square.Domain.TransactionMode.Authorize", "Authorize only");

            base.Install();
        }

        public override void Uninstall()
        {
            //settings
            _settingService.DeleteSetting<GoPaySettings>();
                        
            //locales
            //_localizationService.DeletePluginLocaleResource("Enums.Nop.Plugin.Payments.Square.Domain.TransactionMode.Authorize");

            base.Uninstall();
        }

        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return $"{_webHelper.GetStoreLocation()}Admin/GoPay/Configure";
        }

        
        /// <summary>
        /// Gets a name of a view component for displaying plugin in public store ("payment info" checkout step)
        /// </summary>
        /// <returns>View component name</returns>
        public string GetPublicViewComponentName()
        {
            return GoPayDefaults.VIEW_COMPONENT_NAME;
        }

        public CancelRecurringPaymentResult CancelRecurringPayment(CancelRecurringPaymentRequest cancelPaymentRequest)
        {
            throw new NotImplementedException();
        }

        public bool CanRePostProcessPayment(Order order)
        {
            return order.PaymentStatus == Core.Domain.Payments.PaymentStatus.Pending;
        }

        public CapturePaymentResult Capture(CapturePaymentRequest capturePaymentRequest)
        {
            throw new NotImplementedException();
        }

        public decimal GetAdditionalHandlingFee(IList<Nop.Core.Domain.Orders.ShoppingCartItem> cart)
        {
            return decimal.Zero;
        }

        public ProcessPaymentRequest GetPaymentInfo(IFormCollection form)
        {
            return new ProcessPaymentRequest();
        }


        public bool HidePaymentMethod(IList<Nop.Core.Domain.Orders.ShoppingCartItem> cart)
        {
            return false;
        }

        public void PostProcessPayment(PostProcessPaymentRequest postProcessPaymentRequest)
        {


            //var payment = _serviceManager.CreatePayment(postProcessPaymentRequest.Order.OrderGuid);

            Order order = postProcessPaymentRequest.Order;
            Address billingAddress = _addressService.GetAddressById(order.BillingAddressId);

            gpc.Currency goCurrency = Enum.Parse<gpc.Currency>(postProcessPaymentRequest.Order.CustomerCurrencyCode);

            var goPayment = new BasePayment
            {
                Currency = goCurrency,
                Lang = new CultureInfo(_workContext.WorkingLanguage.LanguageCulture).TwoLetterISOLanguageName.ToUpper(),
                OrderNumber = order.CustomOrderNumber,// order.OrderGuid.ToString(),
                Amount = (long)order.OrderTotal * 100,
                Target = new Target
                {
                    GoId = _goPaySettings.GoId,
                    Type = Target.TargetType.ACCOUNT
                },
                Callback = new Callback
                {
                    NotificationUrl = _goPaySettings.NotificationUrl,
                    ReturnUrl = _goPaySettings.ReturnUrl
                },
                Payer = new Payer
                {
                    Contact = new PayerContact
                    {

                        FirstName = billingAddress.FirstName,
                        LastName = billingAddress.LastName,
                        Email = billingAddress.Email,
                        //CountryCode = Enum.Parse(typeof(GoPay.Common.Country), _countryService.GetCountryById(billingAddress.CountryId ?? 0)?.ThreeLetterIsoCode)),
                        PostalCode = billingAddress.ZipPostalCode,
                        City = billingAddress.City,
                        Street = billingAddress.Address1, 
                        PhoneNumber = billingAddress.PhoneNumber
                    },
                    PaymentInstrument = PaymentInstrument.PAYMENT_CARD
                }
            };

            var connector = new GPConnector(_goPaySettings.APIUrl, _goPaySettings.ClientId, _goPaySettings.ClientSecret);
            var token = connector.GetAppToken("payment-create");
            Payment paymnet = connector.CreatePayment(goPayment);

            _httpContextAccessor.HttpContext.Response.Redirect(paymnet.GwUrl);
            return;
        }

        public ProcessPaymentResult ProcessPayment(ProcessPaymentRequest processPaymentRequest)
        {
            return new ProcessPaymentResult();
        }

        public ProcessPaymentResult ProcessRecurringPayment(ProcessPaymentRequest processPaymentRequest)
        {
            throw new NotImplementedException();
        }

        public RefundPaymentResult Refund(RefundPaymentRequest refundPaymentRequest)
        {
            throw new NotImplementedException();
        }

        public IList<string> ValidatePaymentForm(Microsoft.AspNetCore.Http.IFormCollection form)
        {
            return new List<string>();
        }

        public VoidPaymentResult Void(VoidPaymentRequest voidPaymentRequest)
        {
            throw new NotImplementedException();
        }

    }
}
