using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.ImportExport.ISPremier.Services;
using Nop.Services.Caching;
using Nop.Services.Catalog;
using Nop.Services.Media;
using Nop.Services.Shipping;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.ImportExport.ISPremier.Controllers
{
    public class FeedController : BasePluginController
    {
        private readonly IProductService _productService;
        private readonly IManufacturerService _manufacturerService;
        private readonly IShippingService _shippingService;
        private readonly IPictureService _pictureService;
        private readonly ICacheKeyService _cacheKeyService;
        private readonly ISPremierService _premierService;
        
        public FeedController(IProductService productService, 
            IManufacturerService manufacturerService, 
            IShippingService shippingService,
            IPictureService pictureService,
            ICacheKeyService cacheKeyService,
            ISPremierService premierService)
        {
            _productService = productService;
            _manufacturerService = manufacturerService;
            _shippingService = shippingService;
            _pictureService = pictureService;
            _cacheKeyService = cacheKeyService;
            _premierService = premierService;
        }

        public IActionResult GetXml(string manufacturerName)
        {
            var xDoc = _premierService.GetCachedManufacturerFeed(manufacturerName);

            //var result = "<AAA><BBB>This is a test</BBB></AAA>";

            return new ContentResult
            {
                Content = xDoc.ToString(),
                ContentType = "text/xml",
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        public async Task<IActionResult> GetZasilkovnaXml(string apiKey)
        {
            var uri = $"https://www.zasilkovna.cz/api/v4/{apiKey}/branch.xml";
            var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, "Failed to download the file.");
            }

            // Load the content into an XDocument
            var xmlContent = await response.Content.ReadAsStringAsync();
            
            var outputString = xmlContent.Replace("AED", "CZK");
            
            // Return the modified XML document as a response
            return Content(outputString, "application/xml");
        }
    }
}
