using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using CsvHelper;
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
using Nop.Services.Shipping;
using Nop.Services.Tasks;

namespace Nop.Plugin.ImportExport.ISPremier
{
    public class ImportHendi : IScheduleTask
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
        private readonly ISPremierService _premierService;
        private readonly IOrderService _orderService;
        private readonly IAddressService _addressService;
        private readonly ICustomerService _customerService;
        private readonly ICountryService _countryService;
        private readonly IShippingService _shippingService;


        public ImportHendi(ILogger logger,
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
                   ISPremierService premierService,
                   IOrderService orderService,
                   IAddressService addressService,
                   ICustomerService customerService,
                   ICountryService countryService,
                   IShippingService shippingService)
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
            _premierService = premierService;
            _orderService = orderService;
            _addressService = addressService;
            _customerService = customerService;
            _countryService = countryService;
            _shippingService = shippingService;
        }

        public void Execute()
        {
            _log.Information("Start import from Hendi");

            var fileUrl = "ftp://89.26.105.9/Stockfile/Stockfile.csv";
            var userName = "500088";
            var password = "!PH&6!mhR%";
            var manufacturerName = "Hendi";

            //warehouse
            var warehouse = _shippingService.GetAllWarehouses("Dodavatel").FirstOrDefault();
            if (warehouse == null)
            {
                _log.Information("No warehouse with name Dodavatel");
                return;
            }

            //download ftp
            var fileData = DownloadFile(fileUrl, userName, password);

            var records = new List<Hendi.StockItem>();

            using (var reader = new StreamReader(new MemoryStream(fileData)))
            using (var csv = new CsvReader(reader, _cultureInfo))
            {
                csv.Configuration.HasHeaderRecord = false;
                csv.Configuration.MissingFieldFound = null;
                csv.Configuration.BadDataFound = null;
                csv.Configuration.Delimiter = ";";

                records = csv.GetRecords<Hendi.StockItem>().ToList();
            }

            var hendi = _manufacturerService.GetAllManufacturers(manufacturerName: manufacturerName).FirstOrDefault();

            if (hendi == null)
            {
                _log.Information("No manufacturer with name Hendi");
                return;
            }

            var hendiProducts = _productService.SearchProducts(manufacturerId: hendi.Id);

            var updates = 0;
            foreach (var record in records)
            {
                var products = hendiProducts.Where(p => p.ManufacturerPartNumber == record.Code);

                foreach (var prod in products)
                {
                    //int qty = prod.StockQuantity;

                    var pwi = _productService.GetAllProductWarehouseInventoryRecords(prod.Id)
                        .FirstOrDefault(pwi => pwi.WarehouseId == warehouse.Id);

                    if (pwi == null)
                    {
                        _productService.InsertProductWarehouseInventory(
                            new ProductWarehouseInventory()
                            {
                                ProductId = prod.Id, WarehouseId = warehouse.Id, StockQuantity = record.Qty
                            }
                        );
                    }
                    else
                    {
                        pwi.StockQuantity = record.Qty;
                        _productService.UpdateProductWarehouseInventory(pwi);
                    }

                    updates++;
                }
            }

            //search for products which are not in CSV
            foreach (var product in hendiProducts)
            {
                var csvProduct = records.FirstOrDefault(p => p.Code == product.ManufacturerPartNumber);
                if (csvProduct != null) continue;

                var pwi = _productService.GetAllProductWarehouseInventoryRecords(product.Id)
                    .FirstOrDefault(pwi => pwi.WarehouseId == warehouse.Id);
                if (pwi != null)
                {
                    _productService.DeleteProductWarehouseInventory(pwi);
                }
            }


            var feed = _premierService.CreateManufacturerFeed(manufacturerName);
            _premierService.UpdateCachedManufacturerFeed(feed, manufacturerName);


            _log.Information($"{updates} products updated.");

        }


        

        private static byte[] DownloadFile(string url, string user, string password)
        {   
            var request = (FtpWebRequest)WebRequest.Create(url);
            request.Method = WebRequestMethods.Ftp.DownloadFile;

            request.Credentials = new NetworkCredential(user, password);
            using var response = (FtpWebResponse)request.GetResponse();
            using var responseStream = response.GetResponseStream();
            using var memoryStream = new MemoryStream();
            responseStream?.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }
    }
}
