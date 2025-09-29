using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using CsvHelper;
using Microsoft.AspNetCore.StaticFiles;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Seo;
using Nop.Core.Domain.Shipping;
using Nop.Plugin.ImportExport.ISPremier.Premier;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Seo;
using Nop.Services.Shipping;
using Nop.Services.Tax;
using SevenSpikes.Nop.Mappings.Domain;
using SevenSpikes.Nop.Mappings.Services;
using SevenSpikes.Nop.Plugins.Attachments.Domain;
using SevenSpikes.Nop.Plugins.Attachments.Services;

namespace Nop.Plugin.ImportExport.ISPremier.Services
{
    public class ISPremierService
    {
        private const string ROOT_CATEGORY_NAME = "E-shop";
        private const string ACTION_CATEGORY_NAME = "Akce";
        private const string SALE_CATEGORY_NAME = "Výprodej";
        private const string WHOLESALE_ROLE_SYSTEM_NAME = "WHOLESALE";
        private const string STANDARD_TAX_CATEGORY_NAME = "Standardní";
        private const string DISCOUNT_1_NAME = "SLEVA01";
        private const string DISCOUNT_2_NAME = "SLEVA02";
        private const string FEEDS_CACHE_DIR = @"C:\Data\WebHosting\cookoncept.cz\App_Data\feedcache"; //"/home/prohotel/feeds";

        //private const string FEEDS_CACHE_DIR = @"C:\data";


        private const int DEFAULT_PAGE_SIZE = 9;
        private const int DEFAULT_ORDER_MAX_QTY = 1000;
        private const int PRODUCT_SHORT_DESC_LEN = 200;

        #region PrivateFields

        private readonly ILogger _log;
        private readonly IShippingService _shippingService;
        private readonly ICategoryService _categoryService;
        private readonly ILanguageService _languageService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly IPictureService _pictureService;
        private readonly IProductService _productService;
        private readonly IUrlRecordService _urlRecoredService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ISpecificationAttributeService _specificationAttributeService;
        private readonly IProductTagService _tagService;
        private readonly ITaxCategoryService _taxCategoryService;
        private readonly ICustomerService _customerService;
        private readonly IDiscountService _discountService;
        private readonly IAttachmentService _attachmentService;
        private readonly IEntityMappingService _entityMappingService;

        private IQueryable<Attachment> _allAttachments;
        private IList<Category> _allCategories;
        private IList<Warehouse> _allWarehouses;
        private Language _language;
        private Dictionary<string, Picture> _allPictures; //string=base64 sha1 hash in AltAttribute
        private IList<Product> _allProducts;
        private IList<Manufacturer> _allManufacturers;
        private IList<SpecificationAttribute> _allSpecificationAttributes;


        private SHA1 _sha;

        #endregion

        #region Ctor

        public ISPremierService(ILogger logger,
                    ICategoryService categoryService,
                    ILanguageService languageService,
                    ILocalizedEntityService localizedEntityService,
                    IPictureService pictureService,
                    IProductService productService,
                    IUrlRecordService urlRecoredService,
                    IManufacturerService manufacturerService,
                    ISpecificationAttributeService specificationAttributeService,
                    IProductTagService tagService,
                    ITaxCategoryService taxCategoryService,
                    ICustomerService customerService,
                    IDiscountService discountService,
                    IShippingService shippingService,
                    IAttachmentService attachmentService,
                    IEntityMappingService entityMappingService)
        {
            _sha = SHA1.Create();

            _log = logger;
            _categoryService = categoryService;
            _localizedEntityService = localizedEntityService;
            _languageService = languageService;
            _pictureService = pictureService;
            _productService = productService;
            _urlRecoredService = urlRecoredService;
            _manufacturerService = manufacturerService;
            _specificationAttributeService = specificationAttributeService;
            _tagService = tagService;
            _taxCategoryService = taxCategoryService;
            _customerService = customerService;
            _discountService = discountService;
            _shippingService = shippingService;
            _attachmentService = attachmentService;
            _entityMappingService = entityMappingService;
        }

        #endregion

        private string GetManufacturerFeedCacheFilePath(string manufacturName)
        {
            return Path.Combine(FEEDS_CACHE_DIR, string.Concat(manufacturName, ".xml"));
        }

        public XDocument GetCachedManufacturerFeed(string manufacturName)
        {
            var filePath = GetManufacturerFeedCacheFilePath(manufacturName);
            if (File.Exists(filePath))
            {
                return XDocument.Load(filePath);
            }
            else
            {
                var xDoc = CreateManufacturerFeed(manufacturName);
                UpdateCachedManufacturerFeed(xDoc, manufacturName);

                return xDoc;
            }
        }

        public void UpdateCachedManufacturerFeed(XDocument xDoc, string manufacturName)
        {
            if (!Directory.Exists(FEEDS_CACHE_DIR))
                return;

            var filePath = GetManufacturerFeedCacheFilePath(manufacturName);

            xDoc.Save(filePath);
        }

        public XDocument CreateManufacturerFeed(string manufacturerName)
        {
            var xDoc = new XDocument();

            var warehouses = _shippingService.GetAllWarehouses().ToList();
            var manufacturer = _manufacturerService.GetAllManufacturers(manufacturerName: manufacturerName).FirstOrDefault();
            var allProducts = _productService.SearchProducts(manufacturerId: manufacturer.Id);

            //var wholesaleRole = _customerService.GetCustomerRoleBySystemName(WHOLESALE_ROLE_SYSTEM_NAME);

            var productsNode = new XElement("products");
            xDoc.Add(productsNode);

            foreach (var prod in allProducts.Where(p => !p.Sku.EndsWith("-M")))
            {
                string sku = prod.Sku != null ? prod.Sku : "";
                string pn = prod.ManufacturerPartNumber != null ? prod.ManufacturerPartNumber : "";
                string gtin = prod.Gtin != null ? prod.Gtin : "";

                var picture = _pictureService.GetProductPicture(prod, "");
                string url = _pictureService.GetPictureUrl(ref picture);

                //var wholesalePriceTier = _productService.GetTierPricesByProduct(prod.Id).Where(t => t.CustomerRoleId == wholesaleRole.Id).FirstOrDefault();

                //if (wholesalePriceTier != null)
                //{
                var productNode = new XElement("product",
                new XAttribute("id", prod.Id),
                new XAttribute("sku", sku),
                new XAttribute("pn", pn),
                new XAttribute("gtin", gtin),
                new XAttribute("name", prod.Name),
                //new XAttribute("price", wholesalePriceTier.Price),
                new XAttribute("price", prod.Price),
                new XAttribute("img", url));

                productsNode.Add(productNode);

                var stockNode = new XElement("stock");
                productNode.Add(stockNode);

                int qty = prod.StockQuantity;


                foreach (var pwi in _productService.GetAllProductWarehouseInventoryRecords(prod.Id).OrderByDescending(r => r.WarehouseId))
                {
                    var warehouse = warehouses.Where(w => w.Id == pwi.WarehouseId).First();

                    var warehouseNode = new XElement("warehouse",
                        new XAttribute("id", pwi.WarehouseId),
                        new XAttribute("name", warehouse.Name),
                        new XAttribute("qty", pwi.StockQuantity));

                    stockNode.Add(warehouseNode);
                }
                //}

            }

            return xDoc;
        }

        #region Manufacturers

        public void SyncManufacturers(string csvFilePath, CultureInfo culture)
        {
            _allManufacturers = _manufacturerService.GetAllManufacturers();

            _allWarehouses = _shippingService.GetAllWarehouses().ToList();

            List<ProductInfo> records = GetCsvRecords(csvFilePath, culture).Select(c => c.GetProductInfo()).ToList();

            var allPremierManufcturers = new List<string>();

            foreach (ProductInfo record in records)
                allPremierManufcturers.AddRange(record.Manufacturers);

            allPremierManufcturers = allPremierManufcturers.Distinct().ToList();

            //add all new manufacturers
            foreach (var name in allPremierManufcturers)
                AddManufacturerIfNeeded(name);

            //clear non existing manufactures
            List<Manufacturer> toDelete = new List<Manufacturer>();
            foreach (var nopManufacturer in _allManufacturers)
            {
                if (!allPremierManufcturers.Contains(nopManufacturer.Name))
                {
                    DeleteManufacturer(nopManufacturer);
                    _log.Information(string.Format("Deleted manufacturer [{0}]", nopManufacturer.Name));
                }
            }

            foreach (var man in toDelete)
                _allManufacturers.Remove(man);
        }


        private void DeleteManufacturer(Manufacturer manufacturer)
        {

            foreach (var mapping in _manufacturerService.GetProductManufacturersByManufacturerId(manufacturer.Id))
            {
                _manufacturerService.DeleteProductManufacturer(mapping);
            }

            _manufacturerService.DeleteManufacturer(manufacturer);
        }

        private void AddManufacturerIfNeeded(string name)
        {
            if (string.IsNullOrEmpty(name))
                return;


            Manufacturer m = _allManufacturers.Where(m => m.Name == name).FirstOrDefault();

            if (m == null)
            {
                m = new Manufacturer()
                {
                    CreatedOnUtc = DateTime.UtcNow,
                    UpdatedOnUtc = DateTime.UtcNow,
                    Name = name,
                    Published = true,
                    PageSize = DEFAULT_PAGE_SIZE
                };

                _manufacturerService.InsertManufacturer(m);

                string slug = Helper.CreateSEOName(string.Format("manufacturer-{0}", m.Name));
                AddOrUpdateUrl(slug, m.Id, "Manufacturer");
                _urlRecoredService.SaveSlug(m, slug, 0);

                _allManufacturers.Add(m);
            }

        }

        #endregion

        #region Pictures

        private static List<string> GetAllPictureKeys(List<ProductInfo> records)
        {
            List<string> allKeys = new List<string>();
            foreach (var info in records)
            {
                foreach (var imgInfo in info.Pictures)
                {
                    allKeys.Add(GetPictureKey(imgInfo));
                }
            }

            return allKeys;
        }

        private static List<string> GetAllPictureKeys(List<string> records)
        {
            List<string> allKeys = new List<string>();
            foreach (var imgInfo in records)
            {
                allKeys.Add(GetPictureKey(imgInfo));
            }

            return allKeys;
        }

        private static string GetPictureKey(string imgInfo)
        {
            var pathParts = Regex.Split(imgInfo, @"\\").ToList();
            return string.Join('-', pathParts);//Convert.ToBase64String(_sha.ComputeHash(File.ReadAllBytes(picFilePath)));
        }

        public void SyncPictures(string csvFilePath, string imgDirPath, CultureInfo culture)
        {
            _log.Information("Start sync pictures");

            _log.Information("Init");
            
            Init(culture);

            _log.Information("Load all pictures");
            
            _allPictures = _pictureService.GetPictures().Where(p => !string.IsNullOrEmpty(p.AltAttribute))
                .ToDictionary(p => p.AltAttribute, p => p);

            _log.Information("Get Csv records");
            var records = GetCsvRecords(csvFilePath, culture).Select(c => c.GetProductInfo()).ToList();


            _log.Information("Get all picture keys");
            var allPictureKeysInCsv = GetAllPictureKeys(records);

            _log.Information("Remove pictures which are not in CSV");
            
            foreach (var picture in _allPictures.Where(picture => !allPictureKeysInCsv.Contains(picture.Key)))
            {
                _pictureService.DeletePicture(picture.Value);
            }

            _log.Information("Add or update existing pictures");
            
            foreach (var info in records)
            {
                foreach (var imgInfo in info.Pictures)
                {

                    var pathParts = Regex.Split(imgInfo, @"\\").ToList();
                    var key = GetPictureKey(imgInfo);
                    pathParts.Insert(0, imgDirPath);
                    var picFilePath = Path.Combine(pathParts.ToArray());

                    _log.Information($"Key={key}, ImagePath={picFilePath}");

                    if (!File.Exists(picFilePath))
                    {
                        _log.Error($"Picture file not found: {picFilePath}");
                        continue;
                    }


                    if (_allPictures.ContainsKey(key))
                    {
                        _log.Information($"Picture with key={key} already exists");
                        continue;
                    }

                    var mimeType = Helper.GetMimeTypeFromFilePath(picFilePath);
                    var seoName = Helper.CreateSEOName(Path.GetFileNameWithoutExtension(imgInfo));

                    try
                    {
                        var picture = _pictureService.InsertPicture(File.ReadAllBytes(picFilePath), mimeType, seoName, key);
                        _allPictures.Add(key, picture);
                    }
                    catch (Exception ex)
                    {
                        _log.Error($"Error while import picture file={picFilePath}. Exception: {ex.Message}", ex);
                    }

                }
            }

            _log.Information("Sync pictures done!");
        }



        #endregion

        #region Products

        private List<Cenik> GetCsvRecords(string csvFilePath, CultureInfo culture)
        {
            List<Cenik> records = new List<Cenik>();

            using (var reader = new StreamReader(csvFilePath))
            using (var csv = new CsvReader(reader, culture))
            {
                csv.Configuration.HasHeaderRecord = false;
                csv.Configuration.MissingFieldFound = null;
                csv.Configuration.BadDataFound = null;
                csv.Configuration.Delimiter = ";";

                records = csv.GetRecords<Cenik>().Where(r => !r.inv_cislo.EndsWith("M")).ToList();
            }

            return records;
        }

        public void LocalizeProducts(string csvFilePath, CultureInfo culture)
        {
            //Init(culture);
            Language lang = _languageService.GetAllLanguages().Where(l => l.LanguageCulture == culture.Name).FirstOrDefault();

            if (lang == null)
                throw new Exception(string.Format("No language for cuture {0} was found", culture.Name));



            List<Cenik> records = GetCsvRecords(csvFilePath, culture);


            _allProducts = _productService.SearchProducts();

            foreach (Product p in _allProducts)
            {
                //found csv record
                string sku = p.Sku.EndsWith("-M") ? p.Sku.Substring(0, p.Sku.Length - 2) : p.Sku;

                Cenik csvRecord = records.Where(r => r.inv_cislo == sku).FirstOrDefault();

                if (csvRecord != null)
                {
                    LocalizeProduct(csvRecord.GetProductInfo(), p, lang);
                }

            }

        }

        private void LocalizeProduct(ProductInfo productInfo, Product p, Language lang)
        {
            //Product p = _productService.GetProductBySku(productInfo.Sku);

            if (p != null)
            {
                _localizedEntityService.SaveLocalizedValue(p, x => x.Name, productInfo.Name, lang.Id);
                _localizedEntityService.SaveLocalizedValue(p, x => x.ShortDescription, productInfo.ShortDescription.ToHtml(), lang.Id);
                _localizedEntityService.SaveLocalizedValue(p, x => x.FullDescription, productInfo.Description.ToHtml(), lang.Id);

            }
        }


        private void ClearCategoryProducts(Category cat)
        {
            foreach (var pc in _categoryService.GetProductCategoriesByCategoryId(cat.Id))
            {
                _categoryService.DeleteProductCategory(pc);
            }
        }

        public void SyncStocks(string csvFilePath)
        {
            var csvRecords = GetCsvRecords(csvFilePath, CultureInfo.GetCultureInfo("cs-CZ"));
            
            var warehouse = _shippingService.GetAllWarehouses().FirstOrDefault(w => w.Name == "Mlázovice");

            if (warehouse == null)
            {
                _log.Error("Warehouse Mlázovice not found!");
                return; 
            }
            
            _log.Information("Import stocks from CSV started");
            
            foreach (var rec in csvRecords)
            {
                var info = rec.GetProductInfo();
                var prod = _productService.GetProductBySku(info.Sku);

                if(prod == null) continue;
                
                prod.StockQuantity = Convert.ToInt32(info.StockQty);
                
                _productService.UpdateProduct(prod);

                var pwi = _productService.GetAllProductWarehouseInventoryRecords(prod.Id)
                    .FirstOrDefault(pwi => pwi.WarehouseId == warehouse.Id);

                if (pwi == null)
                {
                    _productService.InsertProductWarehouseInventory(
                        new ProductWarehouseInventory()
                        {
                            ProductId = prod.Id,
                            WarehouseId = warehouse.Id,
                            StockQuantity = prod.StockQuantity
                        }
                    );
                }
                else
                {
                    pwi.StockQuantity = prod.StockQuantity;
                    _productService.UpdateProductWarehouseInventory(pwi);
                }
            }
            
            _log.Information("Import stocks from CSV finished");
        }
        
        public void SyncProducts(string csvFilePath, string imgDirPath, CultureInfo culture)
        {
            _log.Information("Start import Products");

            Init(culture);

            var actionRootCategory = AddOrUpdateCategory(ACTION_CATEGORY_NAME, ACTION_CATEGORY_NAME, 1, 0, true);
            var saleRootCategory = AddOrUpdateCategory(SALE_CATEGORY_NAME, SALE_CATEGORY_NAME, 2, 0, true);

            //ClearCategoryProducts(saleCategory);
            //ClearCategoryProducts(actionCategory);

            _allProducts = _productService.SearchProducts();
            _allAttachments = _attachmentService.GetAllAttachments();

            _allSpecificationAttributes = _specificationAttributeService.GetSpecificationAttributes();

            List<Cenik> records = GetCsvRecords(csvFilePath, culture);//.Where(r => r.inv_cislo == "93056").ToList();

            //clear non exisiting products
            var allCsvproducts = records.Select(r => r.GetProductInfo()).ToList();
            bool reloadAllproducts = false;
            foreach (var nopProduct in _allProducts)
            {
                if (!allCsvproducts.Any(c => c.Sku == nopProduct.Sku || string.Format("{0}-M", c.Sku) == nopProduct.Sku))
                {
                    _productService.DeleteProduct(nopProduct);
                    reloadAllproducts = true;
                }
            }

            if (reloadAllproducts)
                _allProducts = _productService.SearchProducts();


            //singLe products
            foreach (var rec in records.Where(c => string.IsNullOrEmpty(c.img1)))
            {
                _log.Information(string.Format("sku={0}", rec.inv_cislo));

                Category category = _allCategories.Where(c => c.Name.ToLower() == rec.kategorie.ToLower()).FirstOrDefault();

                if (category == null)
                {
                    _log.Warning(string.Format("No parent category found for categoryname='{0}', productname='{1}'", rec.kategorie, rec.nazev_box));
                }
                else
                {
                    ProductInfo prodInfo = rec.GetProductInfo();
                    Product prod = AddOrUpdateProduct(prodInfo, ProductType.SimpleProduct);

                    //clean all category mappings for product
                    foreach (var productCategory in _categoryService.GetProductCategoriesByProductId(prod.Id))
                        _categoryService.DeleteProductCategory(productCategory);

                    UpdateProductPictures(prod, prodInfo.Pictures, imgDirPath);
                    UpdateProductManufacturers(prod, prodInfo.Manufacturers);
                    AddOrUpdateProductCategory(category, prod, prodInfo.DisplayOrder);

                    if (prodInfo.Flags.Any(f => f.Key == "102"))  //add product to action category
                    {
                        AddOrUpdateProductCategory(actionRootCategory, prod, prodInfo.DisplayOrder);
                    }
                    else
                    {
                        RemoveProductFromCategory(actionRootCategory, prod);
                    }

                    if (prodInfo.Flags.Any(f => f.Key == "103"))
                    {
                        AddOrUpdateProductCategory(saleRootCategory, prod, prodInfo.DisplayOrder);
                    }
                    else
                    {
                        RemoveProductFromCategory(saleRootCategory, prod);
                    }


                    //remove attributes
                    foreach (var specAtt in _specificationAttributeService.GetProductSpecificationAttributes(prod.Id))
                    {
                        _specificationAttributeService.DeleteProductSpecificationAttribute(specAtt);
                    }


                    foreach (string key in prodInfo.Attributes.Keys)
                    {
                        //_specificationAttributeService.del

                        //SpecificationAttributeOption sao = _specificationAttributeService.GetSpecificationAttributeOptionsBySpecificationAttribute(sa.Id).Where(o => o..Name == key);

                        AddOrUpdateAttribute(prod, key, prodInfo.Attributes[key]);
                    }

                    SyncTags(prod, prodInfo.Flags);
                    SyncCertificates(prod, prodInfo.Certificates);
                }
            }


            //grouped products
            var groups = records.Where(c => !string.IsNullOrEmpty(c.img1)).GroupBy(c => c.img1);


            foreach (var group in groups)
            {


                var groupRecords = group.OrderBy(c => c.inv_cislo).ToList();

                var master = groupRecords.First();

                _log.Information(string.Format("sku={0}", master.inv_cislo));

                Category category = _allCategories.Where(c => c.Name.ToLower() == master.kategorie.ToLower()).FirstOrDefault();

                if (category == null)
                {
                    _log.Warning(string.Format("No parent category found for categoryname='{0}', productname='{1}'", master.kategorie, master.nazev_box));
                }



                //master
                ProductInfo masterInfo = master.GetProductInfo();
                masterInfo.Sku = string.Format("{0}-M", masterInfo.Sku);

                Product masterProd = AddOrUpdateProduct(masterInfo, ProductType.GroupedProduct);

                //clean all category mappings for product
                foreach (var productCategory in _categoryService.GetProductCategoriesByProductId(masterProd.Id))
                    _categoryService.DeleteProductCategory(productCategory);

                UpdateProductPictures(masterProd, masterInfo.Pictures, imgDirPath);
                UpdateProductManufacturers(masterProd, masterInfo.Manufacturers);

                if (category != null)
                {
                    AddOrUpdateProductCategory(category, masterProd, masterInfo.DisplayOrder);
                }

                if (masterInfo.Flags.Any(f => f.Key == "102"))  //add product to action category
                {
                    //Category newCat = AddOrUpdateCategoryToAnotherRoot(actionRootCategory, category.Name);
                    //AddOrUpdateProductCategory(newCat, masterProd, masterInfo.DisplayOrder);

                    AddOrUpdateProductCategory(actionRootCategory, masterProd, masterInfo.DisplayOrder);
                }
                else
                {
                    RemoveProductFromCategory(actionRootCategory, masterProd);
                }

                if (masterInfo.Flags.Any(f => f.Key == "103"))
                {
                    //Category newCat = AddOrUpdateCategoryToAnotherRoot(saleRootCategory, category.Name);
                    //AddOrUpdateProductCategory(newCat, masterProd, masterInfo.DisplayOrder);

                    AddOrUpdateProductCategory(saleRootCategory, masterProd, masterInfo.DisplayOrder);
                }
                else
                {
                    RemoveProductFromCategory(saleRootCategory, masterProd);
                }

                //variants
                foreach (var record in groupRecords)
                {

                    ProductInfo info = record.GetProductInfo();
                    Product variant = AddOrUpdateProduct(info, ProductType.SimpleProduct, masterProd);

                    UpdateProductPictures(variant, info.Pictures, imgDirPath);

                    UpdateProductManufacturers(variant, info.Manufacturers);
                    //AddOrUpdateProductCategory(category, p, info.DisplayOrder);


                    if (info.Flags.Any(f => f.Key == "102"))  //add product to action category
                    {
                        AddOrUpdateProductCategory(actionRootCategory, variant, info.DisplayOrder);
                    }
                    else
                    {
                        RemoveProductFromCategory(actionRootCategory, variant);
                    }

                    if (info.Flags.Any(f => f.Key == "103"))
                    {
                        AddOrUpdateProductCategory(saleRootCategory, variant, info.DisplayOrder);
                    }
                    else
                    {
                        RemoveProductFromCategory(saleRootCategory, variant);
                    }


                    //remove attributes
                    foreach (var specAtt in _specificationAttributeService.GetProductSpecificationAttributes(variant.Id))
                    {
                        _specificationAttributeService.DeleteProductSpecificationAttribute(specAtt);
                    }


                    foreach (string key in info.Attributes.Keys)
                    {
                        //_specificationAttributeService.del

                        //SpecificationAttributeOption sao = _specificationAttributeService.GetSpecificationAttributeOptionsBySpecificationAttribute(sa.Id).Where(o => o..Name == key);

                        AddOrUpdateAttribute(variant, key, info.Attributes[key]);
                    }

                    SyncTags(variant, info.Flags);
                    SyncCertificates(variant, info.Certificates);
                }
            }

            _log.Information("Import products done!");

        }

        private void SyncCertificates(Product prod, List<string> certificates)
        {
            foreach (string cert in certificates)
            {
                var att = _allAttachments.Where(a => a.ShortDescription.ToLower() == cert.ToLower()).FirstOrDefault();

                if (att != null)
                {
                    _log.Information(string.Format($"Map attachment {att.Name} to product {prod.Sku}"));


                    var existingMapping = _entityMappingService
                                                .GetMappingByEntityTypeEntityIdMappedEntityIdAndMappingType(
                                                    SevenSpikes.Nop.Framework.Domain.Enums.EntityType.Attachment,
                                                    att.Id, prod.Id, SevenSpikes.Nop.Mappings.Domain.Enums.MappingType.Product);

                    if (existingMapping == null)
                    {
                        _entityMappingService.InsertEntityMapping(new EntityMapping()
                        {
                            EntityType = SevenSpikes.Nop.Framework.Domain.Enums.EntityType.Attachment,
                            EntityId = att.Id,
                            MappedEntityId = prod.Id,
                            MappingType = SevenSpikes.Nop.Mappings.Domain.Enums.MappingType.Product,
                            DisplayOrder = 0
                        });

                        _log.Information("Maping saved.");
                    }
                    else
                    {
                        _log.Information("Mapping allready exists.");
                    }
                }

            }
        }


        private void SyncTags(Product p, List<Flag> flags)
        {
            foreach (Flag flag in flags)
            {
                ProductTag tag = _tagService.GetProductTagByName(flag.Value);

                if (tag == null)
                {
                    tag = new ProductTag() { Name = flag.Value };
                    _tagService.InsertProductTag(tag);
                }

                if (!_tagService.ProductTagExists(p, tag.Id))
                    _tagService.InsertProductProductTagMapping(new ProductProductTagMapping() { ProductId = p.Id, ProductTagId = tag.Id });
            }


        }

        private void AddOrUpdateAttribute(Product p, string key, string value)
        {
            SpecificationAttribute attribute = _allSpecificationAttributes.Where(a => a.Name == key).FirstOrDefault();

            if (attribute == null)
            {
                attribute = new SpecificationAttribute() { Name = key };
                _specificationAttributeService.InsertSpecificationAttribute(attribute);
                _allSpecificationAttributes.Add(attribute);
            }

            SpecificationAttributeOption option = _specificationAttributeService
                                                                .GetSpecificationAttributeOptionsBySpecificationAttribute(attribute.Id)
                                                                .Where(o => o.Name == value)
                                                                .FirstOrDefault();

            if (option == null)
            {
                option = new SpecificationAttributeOption()
                {
                    Name = value,
                    SpecificationAttributeId = attribute.Id
                };

                _specificationAttributeService.InsertSpecificationAttributeOption(option);
            }

            ProductSpecificationAttribute productAttribute = _specificationAttributeService.GetProductSpecificationAttributes(p.Id)
                                                                .Where(a => a.SpecificationAttributeOptionId == option.Id)
                                                                .FirstOrDefault();

            List<string> skipFiltering = new List<string> { 
                "rozměry (mm)", "rozměry(mm)", "rozměr (mm)", "rozměr(cm)", "varianta", "produkt",
                "typ", "kategorie", "? (mm)", "dodavatelské číslo"
            };

            if (productAttribute == null)
            {
                productAttribute = new ProductSpecificationAttribute()
                {
                    AllowFiltering = !skipFiltering.Contains(attribute.Name.ToLower()),
                    AttributeType = SpecificationAttributeType.Option,
                    ProductId = p.Id,
                    ShowOnProductPage = true,
                    SpecificationAttributeOptionId = option.Id
                };

                _specificationAttributeService.InsertProductSpecificationAttribute(productAttribute);

            }
            else
            {
                productAttribute.AllowFiltering = !skipFiltering.Contains(attribute.Name.ToLower());
                productAttribute.SpecificationAttributeOptionId = option.Id;
                _specificationAttributeService.UpdateProductSpecificationAttribute(productAttribute);
            }

        }

        private void UpdateProductManufacturers(Product p, List<string> manufacturers)
        {
            foreach (string name in manufacturers)
            {
                Manufacturer manufacturer = _allManufacturers.Where(m => m.Name == name).FirstOrDefault();
                if (manufacturer != null)
                {
                    ProductManufacturer pm = _manufacturerService.GetProductManufacturersByProductId(p.Id).Where(m => m.ManufacturerId == manufacturer.Id).FirstOrDefault();

                    if (pm == null)
                        _manufacturerService.InsertProductManufacturer(new ProductManufacturer() { ManufacturerId = manufacturer.Id, ProductId = p.Id });
                }

            }

        }

        private ProductCategory AddOrUpdateProductCategory(Category cat, Product prod, int displayOrder)
        {
            ProductCategory productCategory = _categoryService.GetProductCategoriesByProductId(prod.Id).Where(pc => pc.CategoryId == cat.Id).FirstOrDefault();
            if (productCategory == null)
            {
                productCategory = new ProductCategory() { CategoryId = cat.Id, ProductId = prod.Id, DisplayOrder = displayOrder };
                _categoryService.InsertProductCategory(productCategory);
            }

            return productCategory;
        }

        private void EmptyCategory(Category cat)
        {
            foreach (var pc in _categoryService.GetProductCategoriesByCategoryId(cat.Id))
            {
                _categoryService.DeleteProductCategory(pc);
            }
        }

        private void RemoveProductFromCategory(Category cat, Product prod)
        {
            

            ProductCategory productCategory = _categoryService.GetProductCategoriesByProductId(prod.Id).Where(pc => pc.CategoryId == cat.Id).FirstOrDefault();
            if (productCategory != null)
            {
                _categoryService.DeleteProductCategory(productCategory);
            }
        }

        private void UpdateProductPictures(Product product, List<string> pictureFiles, string dirPath)
        {

            int prodImageCounter = 0;


            foreach (var imgFile in pictureFiles)
            {
                var pathParts = Regex.Split(imgFile, @"\\").ToList();
                var key = GetPictureKey(imgFile);
                pathParts.Insert(0, dirPath);
                var picFilePath = Path.Combine(pathParts.ToArray());

                if (!File.Exists(picFilePath))
                {
                    _log.Warning($"Picture file not found: {picFilePath}");
                    continue;
                }

                if (!_allPictures.ContainsKey(key))
                {
                    _log.Warning($"Picture with key {key} does not exist in the database.");
                    continue;
                }

                var p = _pictureService.GetPicturesByProductId(product.Id)
                    .FirstOrDefault(pic => pic.AltAttribute == key);

                if (p != null)
                {
                    _log.Warning($"Product-Picture mapping already exists. Key={key}, Product={product.Sku}");
                    continue;
                }
                

                var pp = new ProductPicture()
                {
                    DisplayOrder = prodImageCounter, PictureId = _allPictures[key].Id, ProductId = product.Id
                };

                _productService.InsertProductPicture(pp);
                
                prodImageCounter++;
            }
        }

        private void UpdateProductSEO(Product prod)
        {

            var productCategories = _categoryService.GetProductCategoriesByProductId(prod.Id);
            var categories = _categoryService.GetCategoriesByIds(productCategories.Select(pc => pc.CategoryId).ToArray());

            List<string> keywords = new List<string>();
            foreach (var cat in categories)
            {
                keywords.Add(cat.Name);
            }

            keywords.Add(prod.Name);
            keywords.Add(prod.Sku);

            /*
            if (prod.ProductType == ProductType.SimpleProduct)
            {
                var parent = _productService.GetProductById(prod.ParentGroupedProductId);
                keywords.Add(parent.Name);
                keywords.Add(parent.Sku);
            }
            */

            foreach(var pictogram in Regex.Split(prod.Pictograms, @"\|"))
            {
                keywords.Add(pictogram);
            }

            prod.MetaTitle = prod.Name;
            prod.MetaKeywords = string.Join(',', keywords);
            prod.MetaDescription = prod.ShortDescription;

            _productService.UpdateProduct(prod);
        }

        private Product AddOrUpdateProduct(ProductInfo info, ProductType pType, Product masterProduct = null)
        {
            _log.Information(string.Format("Add or update product sku={0}", info.Sku));

            Product prod = _productService.GetProductBySku(info.Sku);
            bool isNew = prod == null;


            if (isNew)
                prod = new Product() { Sku = info.Sku, CreatedOnUtc = DateTime.UtcNow };

            //if(isChanged)
            //    prod = _productService.GetProductBySku(info.Sku);

            prod.Gtin = info.Gtin;
            prod.OrderMinimumQuantity = 1;
            prod.UpdatedOnUtc = DateTime.UtcNow;
            prod.DisplayOrder = info.DisplayOrder;
            prod.Name = info.Name;

            prod.ProductType = pType;
            prod.FullDescription = info.Description;
            prod.ShortDescription = info.Description.Length <= PRODUCT_SHORT_DESC_LEN ? info.Description : string.Format("{0}...", info.Description.Substring(0, PRODUCT_SHORT_DESC_LEN));

            //prod.VisibleIndividually = (pType == ProductType.GroupedProduct);
            prod.OrderMaximumQuantity = DEFAULT_ORDER_MAX_QTY;
            prod.Published = true;
            prod.IsShipEnabled = true;
            prod.VisibleIndividually = true;

            if (masterProduct != null)
            {
                prod.ParentGroupedProductId = masterProduct.Id;
            }
            else
            {
                prod.ParentGroupedProductId = 0;
                prod.ManufacturerPartNumber = "";
            }


            prod.ProductTemplateId = pType == ProductType.GroupedProduct ? 2 : 1;
            prod.Price = info.DefaultPrice;
            prod.CallForPrice = info.PriceOnRequest;
            prod.OldPrice = (info.OldPrice > 0 && info.OldPrice > info.DefaultPrice) ? info.OldPrice : 0;
            prod.DefaultUnit = info.Unit.ToUpper();
            prod.PiecesPerDefaultUnit = info.QtyInUnit;
            prod.Pictograms = string.Join("|", info.Flags.Select(f => f.Key));
            prod.ManufacturerPartNumber = info.PartNo;


            /*
            if(info.Flags.Any(f => f.Key == "102") || info.Flags.Any(f => f.Key == "103"))
            {
                if (info.ActionPrice > 0)
                {
                    prod.Price = info.ActionPrice;

                    if (info.DefaultPrice > prod.Price)
                        prod.OldPrice = info.DefaultPrice;
                }
            }*/


            prod.MarkAsNew = info.Flags.Any(f => f.Key == "105");
            if (prod.MarkAsNew)
            {
                prod.MarkAsNewStartDateTimeUtc = DateTime.Today.AddDays(-1);
                prod.MarkAsNewEndDateTimeUtc = DateTime.Today.AddMonths(3);
            }


            //VAT
            var stdVATCategory = _taxCategoryService.GetAllTaxCategories().Where(vat => vat.Name == STANDARD_TAX_CATEGORY_NAME).FirstOrDefault();

            if (stdVATCategory == null)
                _log.Error(string.Format("Missing {0} Tax category", STANDARD_TAX_CATEGORY_NAME));
            else
                prod.TaxCategoryId = stdVATCategory.Id;

            
            if (isNew)
                _productService.InsertProduct(prod);
            else
                _productService.UpdateProduct(prod);


            string slug = Helper.CreateSEOName(string.Format("{0}-{1}", prod.Name, prod.Sku));
            AddOrUpdateUrl(slug, prod.Id, "Product");

            //Wholesale price
            _log.Information(string.Format("Wholesale price of product {0}", prod.Sku));

            var wholesaleRole = _customerService.GetCustomerRoleBySystemName(WHOLESALE_ROLE_SYSTEM_NAME);

            var wholesalePriceTier = _productService.GetTierPricesByProduct(prod.Id).Where(t => t.CustomerRoleId == wholesaleRole.Id).FirstOrDefault();
            bool wholesalePriceNeedInsert = wholesalePriceTier == null;

            if (wholesalePriceTier == null)
                wholesalePriceTier = new TierPrice();

            _log.Information(string.Format("Need insert ProceTier = {0}", wholesalePriceNeedInsert));
            _log.Information(string.Format("WholesalePrice={0}", info.WholeSalePrice));

            wholesalePriceTier.Price = info.WholeSalePrice;
            wholesalePriceTier.ProductId = prod.Id;
            wholesalePriceTier.Quantity = 0;
            wholesalePriceTier.StartDateTimeUtc = DateTime.Now.AddDays(-1);
            wholesalePriceTier.CustomerRoleId = wholesaleRole.Id;
            wholesalePriceTier.EndDateTimeUtc = DateTime.Now.AddYears(1);


            if (wholesalePriceTier.Price > 0 && wholesalePriceNeedInsert)
            {
                _productService.InsertTierPrice(wholesalePriceTier);
                _log.Information("Insert");
            }
            else
            {
                if (wholesalePriceTier.Price > 0)
                {
                    _productService.UpdateTierPrice(wholesalePriceTier);
                    _log.Information("Update");
                }
                else
                {
                    _productService.DeleteTierPrice(wholesalePriceTier);
                    _log.Information("Delete");
                }
            }

            //_log.Information("UpdateHasTierPricesProperty");
            _productService.UpdateHasTierPricesProperty(prod);

            //Discounts
            //_log.Information("AddOrUpdateProductDiscount1");
            AddOrUpdateProductDiscount(prod, DISCOUNT_1_NAME);

            //_log.Information("AddOrUpdateProductDiscount2");
            AddOrUpdateProductDiscount(prod, DISCOUNT_2_NAME);

            //localize
            //_log.Information("LocalizeProduct");
            LocalizeProduct(info, prod, _language);

            

            //Stocks
            prod.StockQuantity = Convert.ToInt32(info.StockQty);

            var warehouse = _allWarehouses.Where(w => w.Name == "Mlázovice").FirstOrDefault();
            if (warehouse != null)
            {
                var pwi = _productService.GetAllProductWarehouseInventoryRecords(prod.Id).Where(pwi => pwi.WarehouseId == warehouse.Id).FirstOrDefault();

                if (pwi == null)
                {
                    _productService.InsertProductWarehouseInventory(
                        new ProductWarehouseInventory()
                        {
                            ProductId = prod.Id,
                            WarehouseId = warehouse.Id,
                            StockQuantity = prod.StockQuantity
                        }
                    );
                }
                else
                {
                    pwi.StockQuantity = prod.StockQuantity;
                    _productService.UpdateProductWarehouseInventory(pwi);
                }
            }

            UpdateProductSEO(prod);

            return prod;
        }

        private void AddOrUpdateProductDiscount(Product product, string discountName)
        {
            var discount = _discountService.GetAllDiscounts(Core.Domain.Discounts.DiscountType.AssignedToSkus, discountName: discountName).FirstOrDefault();

            if (discount == null)
            {
                _log.Error(string.Format("No discount '{0}' found!", discountName));
                return;
            }

            var discountMapping = _productService.GetAllDiscountsAppliedToProduct(product.Id).Where(mp => mp.DiscountId == discount.Id).FirstOrDefault();

            if (discountMapping == null)
            {
                _productService.InsertDiscountProductMapping(new Core.Domain.Discounts.DiscountProductMapping() { DiscountId = discount.Id, EntityId = product.Id });
                _productService.UpdateProduct(product);
                _productService.UpdateHasDiscountsApplied(product);
            }
        }

        #endregion

        #region Categories

        private List<Sortiment> GetCsvCategories(string csvFilePath, CultureInfo culture)
        {
            List<Sortiment> records = new List<Sortiment>();

            using (var reader = new StreamReader(csvFilePath))
            using (var csv = new CsvReader(reader, culture))
            {
                csv.Configuration.HasHeaderRecord = false;
                csv.Configuration.MissingFieldFound = null;
                csv.Configuration.BadDataFound = null;
                csv.Configuration.Delimiter = ";";

                records = csv.GetRecords<Sortiment>().Where(r => r.Name != "Zboží další").ToList();
            }

            return records;
        }

        public void LocalizeCategories(string csvFilePath, CultureInfo culture)
        {
            //Init(culture);
            Language lang = _languageService.GetAllLanguages().Where(l => l.LanguageCulture == culture.Name).FirstOrDefault();

            if (lang == null)
                throw new Exception(string.Format("No language for cuture {0} was found", culture.Name));

            var records = GetCsvCategories(csvFilePath, culture);

            foreach (var record in records)
            {
                string[] parts = Regex.Split(record.Code, "§");
                int ord = 0;
                int.TryParse(parts[parts.Length - 1], out ord);

                string localizedName = "";
                for (int i = 0; i < parts.Length - 1; i++)
                    localizedName += parts[i];

                Category c = _allCategories.Where(c => c.Name == record.Name).FirstOrDefault();

                if (c != null)
                    _localizedEntityService.SaveLocalizedValue(c, x => x.Name, localizedName, lang.Id);
            }

        }

        public void SyncCategories(string csvFilePath, CultureInfo culture)
        {
            _log.Information(string.Format("Start sync Categories. File={0}", csvFilePath));

            Init(culture);

            string[] rootCategories = new string[] { ROOT_CATEGORY_NAME, ACTION_CATEGORY_NAME, SALE_CATEGORY_NAME };

            var root = AddOrUpdateCategory(ROOT_CATEGORY_NAME, ROOT_CATEGORY_NAME, 0, 0, true);
            var rootAction = AddOrUpdateCategory(ACTION_CATEGORY_NAME, ACTION_CATEGORY_NAME, 0, 0, true);
            var rootSale = AddOrUpdateCategory(SALE_CATEGORY_NAME, SALE_CATEGORY_NAME, 0, 0, true);

            var records = GetCsvCategories(csvFilePath, culture);

            //clear non existing categories
            foreach (Category cat in _allCategories)
            {
                if (!records.Exists(r => r.Name == cat.Name)
                    && !rootCategories.Contains(cat.Name))
                {
                    var categoryToDelete = _categoryService.GetCategoryById(cat.Id);
                    _categoryService.DeleteCategory(categoryToDelete);
                    _log.Information(string.Format("Deleted category [{0}]", categoryToDelete.Name));
                }
            }

            ProcessCategories(root.Id, "", records);
            //ProcessCategories(actionCategory.Id, "", records);
            //ProcessCategories(saleCategory.Id, "", records);


            _log.Information("Import Categories done!");
        }

        private void ProcessCategories(int parentId, string parentName, List<Sortiment> csvRecords)
        {
            foreach (var record in csvRecords.Where(r => r.Parent == parentName))
            {
                string[] parts = Regex.Split(record.Code, "§");
                int ord = 0;
                int.TryParse(parts[parts.Length - 1], out ord);

                string localizedName = parts[0];
                for (int i = 1; i < parts.Length - 1; i++)
                    localizedName += parts[i];

                if (record.Name == "GN alerg.")
                    Console.WriteLine();

                Category c = AddOrUpdateCategory(record.Name, localizedName, ord, parentId);

                ProcessCategories(c.Id, c.Name, csvRecords);
            }
        }

        private Category AddOrUpdateCategoryToAnotherRoot(Category root, string name)
        {
            Category result = null;

            var origCategory = _allCategories.Where(c => c.Name == name).FirstOrDefault();
            var ancestors = _categoryService.GetCategoryBreadCrumb(origCategory);
            ancestors.RemoveAt(0);

            int parentId = root.Id;
            foreach (var cat in ancestors)
            {
                string catName = string.Format("{0} - {1}", root.Name, cat.Name);
                string localizedName = _localizedEntityService.GetLocalizedValue(_language.Id, cat.Id, "Category", "Name");

                result = AddOrUpdateCategory(catName, localizedName, cat.DisplayOrder, parentId);

                result.PictureId = cat.PictureId;
                result.IncludeInTopMenu = true;

                _categoryService.UpdateCategory(result);

                parentId = result.Id;
            }

            return result;
        }


        private Category AddOrUpdateCategory(string name, string localizedName, int displayOrder, int parentId, bool includeInTopMenu = false)
        {
            Category cat = _allCategories.Where(c => c.Name == name).FirstOrDefault();

            bool isNew = cat == null;

            if (isNew)
            {
                cat = new Category() { Name = name };
                cat.IncludeInTopMenu = includeInTopMenu;
            }
            else
            {
                cat = _categoryService.GetCategoryById(cat.Id);
            }

            cat.ParentCategoryId = parentId;
            cat.DisplayOrder = displayOrder;
            //cat.AllowCustomersToSelectPageSize = false;
            cat.PageSize = DEFAULT_PAGE_SIZE;
            cat.AllowCustomersToSelectPageSize = true;
            cat.PageSizeOptions = "9,18,36,64";

            if (isNew)
            {
                cat.Published = true;
                _categoryService.InsertCategory(cat);
                _allCategories.Add(cat);
            }
            else
            {
                _categoryService.UpdateCategory(cat);
            }

            /*
            foreach (var lang in _languageService.GetAllLanguages(true))
            {
                string existingLocName = _localizedEntityService.GetLocalizedValue(lang.Id, cat.Id, "Category", "Name");

                if (string.IsNullOrEmpty(existingLocName) || existingLocName == name)
                    _localizedEntityService.SaveLocalizedValue(cat, x => x.Name, localizedName, lang.Id);
            }
            */

            _localizedEntityService.SaveLocalizedValue(cat, x => x.Name, localizedName, _language.Id);

            string slug = Helper.CreateSEOName(cat.Name);
            AddOrUpdateUrl(slug, cat.Id, "Category");

            return cat;
        }


        private void AddOrUpdateUrl(string slug, int entityId, string entityName)
        {
            UrlRecord rec = _urlRecoredService.GetBySlug(slug);
            if (rec == null)
            {
                rec = new UrlRecord()
                {
                    EntityId = entityId,
                    EntityName = entityName,
                    LanguageId = 0,
                    Slug = slug,
                    IsActive = true,
                };

                _urlRecoredService.InsertUrlRecord(rec);
            }
            else
            {
                rec.EntityId = entityId;
                rec.EntityName = entityName;
                rec.LanguageId = 0;
                rec.Slug = slug;
                rec.IsActive = true;

                _urlRecoredService.UpdateUrlRecord(rec);
            }
        }

        #endregion

        #region Helpers

        private void Init(CultureInfo culture)
        {
            _language = _languageService.GetAllLanguages().Where(l => l.LanguageCulture == culture.Name).FirstOrDefault();

            if (_language == null)
                throw new Exception(string.Format("No language for cuture {0} was found", culture.Name));

            _allCategories = _categoryService.GetAllCategories(showHidden: true);

        }





        #endregion
    }
}
