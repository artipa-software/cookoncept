using System.Globalization;
using System.IO;
using System.Linq;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Plugin.ImportExport.ISPremier.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Seo;
using Nop.Services.Tasks;

namespace Nop.Plugin.ImportExport.ISPremier
{
    public class ISPremierImportCatalog : IScheduleTask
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
        private readonly ISPremierService _importManager;
        private readonly IStaticCacheManager _staticCacheManager;

        public ISPremierImportCatalog(ILogger logger,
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
                   ISPremierService importManager,
                   IStaticCacheManager staticCacheManager)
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
            _importManager = importManager;
            _staticCacheManager = staticCacheManager;
        }

        public void Execute()
        {
            _log.Information("Start import from IS Premier");

            //string dirPath = @"c:\Data\Projects\underware\Eshop\cookoncept\oldsite\premier\";
            string dirPath = _settingService.LoadSetting<ISPremierSettings>().ImportDirectory;
            //string dirPath = "/home/jskrobak/tmp/cookoncept_data/premier";

            if (!Directory.Exists(dirPath))
                dirPath = @"c:\Data\Projects\Artipa\cookoncept\Resources\Premier\cenik";



            _log.Information(string.Format("Directory: {0}", dirPath));

            string csvCategoriesFilePath = Path.Combine(dirPath, "sortimenty.txt");
            CultureInfo culture = CultureInfo.GetCultureInfo("cs-CZ");

            
            _importManager.SyncCategories(csvCategoriesFilePath, culture);

            string csvProductFilePath = Directory.GetFiles(dirPath).Where(f => Path.GetFileName(f).StartsWith("cenik")).OrderBy(fn => fn).Last();
            _importManager.SyncPictures(csvProductFilePath, dirPath, culture);
            _importManager.SyncManufacturers(csvProductFilePath, culture);
            _importManager.SyncProducts(csvProductFilePath, dirPath, culture);

            //sk
            _log.Information("Localize to SK");

            Localize(dirPath, CultureInfo.GetCultureInfo("sk-SK"));
            Localize(dirPath, CultureInfo.GetCultureInfo("en-US"));

            _log.Information("Clear cache");

            _staticCacheManager.Clear();

            _log.Information("Import from IS Premier finished");
        }

        private void Localize(string dirPath, CultureInfo cultureInfo)
        {
            string dir = string.Format("{0}-{1}", dirPath, cultureInfo.TwoLetterISOLanguageName.ToLower());
            _log.Information(string.Format("Import {0} data from {1}", cultureInfo.Name, dir));

            if (Directory.Exists(dir))
            {
                

                string csvProductFilePath = Directory.GetFiles(dir).Where(f => Path.GetFileName(f).StartsWith("cenik")).OrderBy(fn => fn).Last();
                string csvCategoriesFilePath = Path.Combine(dirPath, "sortimenty.txt");

                //_importManager.LocalizeCategories(csvCategoriesFilePath, cultureInfo);
                _importManager.LocalizeProducts(csvProductFilePath, cultureInfo);

            }

            _log.Error("Directory does not exist");
        }
    }
}
