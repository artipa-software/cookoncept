using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.ImportExport.ISPremier.Services;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Plugins;
using Nop.Services.Seo;
using Nop.Services.Tasks;

namespace Nop.Plugin.ImportExport.ISPremier
{
    public class ISPremierExportOrders : IScheduleTask
    {
        private readonly CultureInfo _cultureInfo;
        private readonly ILogger _log;
        private readonly ICategoryService _categoryService;
        private readonly IPictureService _pictureService;
        private readonly IProductService _productService;
        private readonly ILocalizationService _localizationService;
        private readonly ISettingService _settingService;
        private readonly IScheduleTaskService _scheduleTaskService;
        private readonly IWebHelper _webHelper;
        private readonly ILanguageService _languageService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly IUrlRecordService _urlRecoredService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ISpecificationAttributeService _specificationAttributeService;
        private readonly ISPremierService _exportService;
        private readonly IOrderService _orderService;
        private readonly IAddressService _addressService;
        private readonly ICustomerService _customerService;
        private readonly ICountryService _countryService;

        public ISPremierExportOrders(ILogger logger,
                   ILocalizationService localizationService,
                   ISettingService settingService,
                   ICategoryService categoryService,
                   IPictureService pictureService,
                   IProductService productService,
                   IScheduleTaskService scheduleTaskService,
                   IWebHelper webHelper,
                   ILanguageService languageService,
                   ILocalizedEntityService localizedEntityService,
                   IUrlRecordService urlRecoredService,
                   IManufacturerService manufacturerService,
                   ISpecificationAttributeService specificationAttributeService,
                   ISPremierService exportService,
                   IOrderService orderService,
                   IAddressService addressService,
                   ICustomerService customerService,
                   ICountryService countryService)
        {

            _cultureInfo = CultureInfo.GetCultureInfo("cs-CZ");

            _log = logger;
            _localizationService = localizationService;
            _settingService = settingService;
            _categoryService = categoryService;
            _pictureService = pictureService;
            _productService = productService;
            _scheduleTaskService = scheduleTaskService;
            _webHelper = webHelper;
            _localizedEntityService = localizedEntityService;
            _languageService = languageService;
            _urlRecoredService = urlRecoredService;
            _manufacturerService = manufacturerService;
            _specificationAttributeService = specificationAttributeService;
            _exportService = exportService;
            _orderService = orderService;
            _addressService = addressService;
            _customerService = customerService;
            _countryService = countryService;
        }

        public void Execute()
        {
            _log.Information("Start export from IS Premier");

            ISPremierSettings settings = _settingService.LoadSetting<ISPremierSettings>();
            
            _log.Information(string.Format("File: {0}", settings.ExportOrderFile));
            _log.Information(string.Format("LastId: {0}", settings.LastExportedOrderId));

            CultureInfo culture = CultureInfo.InvariantCulture; // CultureInfo.GetCultureInfo("cs-CZ");

            var ordersToExport = _orderService.SearchOrders().Where(o => o.Id > settings.LastExportedOrderId).OrderBy(o => o.Id).ToList();

            
            List<string> csv = new List<string>();

            foreach (var order in ordersToExport)
            {

                _log.Information(string.Format("Export order id: {0}", order.Id));

                var billingAddress = _addressService.GetAddressById(order.BillingAddressId);

                string billingName = billingAddress.Company;
                string receiveName = string.Format("{0} {1}", billingAddress.FirstName, billingAddress.LastName);

                if (string.IsNullOrEmpty(billingName))
                    billingName = receiveName;

                var customer = _customerService.GetCustomerById(order.CustomerId);


                csv.Add(FormatCSVLine("OB_IN", order.Id, "DATUM_VYS", order.CreatedOnUtc, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "DATUM_SPL", order.PaidDateUtc.HasValue ? order.PaidDateUtc.Value : DateTime.MinValue, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "NAZEV_ODB", billingName, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "ICO_ODB", string.IsNullOrEmpty(order.VatNumber) ? "" : order.VatNumber, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "ULICE_ODB", billingAddress.Address1, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "PSC_ODB", billingAddress.ZipPostalCode, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "MESTO_ODB", billingAddress.City, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "STAT_ODB", billingAddress.CountryId.HasValue ? _countryService.GetCountryById(billingAddress.CountryId.Value).TwoLetterIsoCode : "", 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "PRIJ_ODB", receiveName, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "MOB_ODB", billingAddress.PhoneNumber, 0));
                csv.Add(FormatCSVLine("OB_IN", order.Id, "EMAIL_ODB", billingAddress.Email, 0));

                foreach (var item in _orderService.GetOrderItems(order.Id))
                {
                    Product product = _productService.GetProductById(item.ProductId);

                    csv.Add(FormatCSVLine("POL_OBIN", order.Id, "SCISLO", product.Sku, item.Id));
                    csv.Add(FormatCSVLine("POL_OBIN", order.Id, "MNOZSTVI", item.Quantity, item.Id));
                    csv.Add(FormatCSVLine("POL_OBIN", order.Id, "CENA_MJ", item.PriceInclTax, item.Id));
                }

                settings.LastExportedOrderId = order.Id;
            }

            _log.Information(string.Format("Append to file: {0}", settings.ExportOrderFile));

            File.AppendAllLines(settings.ExportOrderFile, csv, Encoding.GetEncoding(1250));

            _settingService.SaveSetting<ISPremierSettings>(settings);

            _log.Information("Export from IS Premier finished");
        }

        private string FormatCSVLine(params object[] items)
        {
            string separator = ";";
            string dateFormat = "dd.MM.yyyy";

            string[] strItems = new string[items.Length];

            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] is DateTime)
                    strItems[i] = ((DateTime)items[i]).ToLocalTime().ToString(dateFormat);
                else if (items[i] is long)
                    strItems[i] = ((long)items[i]).ToString(CultureInfo.InvariantCulture);
                else if (items[i] is decimal)
                    strItems[i] = ((decimal)items[i]).ToString(CultureInfo.InvariantCulture);
                else
                    strItems[i] = items[i].ToString();
            }

            return string.Join(separator, strItems); 
        }
    }
}
