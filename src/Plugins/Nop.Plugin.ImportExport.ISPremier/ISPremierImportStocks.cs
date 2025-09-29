using System.Globalization;
using System.IO;
using System.Linq;
using Nop.Core.Caching;
using Nop.Plugin.ImportExport.ISPremier.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Logging;
using Nop.Services.Tasks;

namespace Nop.Plugin.ImportExport.ISPremier
{
    public class ISPremierImportStocks : IScheduleTask
    {
        private readonly ILogger _log;
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly ISettingService _settingService;
        private readonly IScheduleTaskService _scheduleTaskService;
        private readonly ISPremierService _importManager;
        private readonly IStaticCacheManager _staticCacheManager;

        public ISPremierImportStocks(ILogger logger,
                   ISettingService settingService,
                   ICategoryService categoryService,
                   IProductService productService,
                   IScheduleTaskService scheduleTaskService,
                   ISPremierService importManager,
                   IStaticCacheManager staticCacheManager)
        {

            _log = logger;
            _settingService = settingService;
            _categoryService = categoryService;
            _productService = productService;
            _scheduleTaskService = scheduleTaskService;
            _importManager = importManager;
            _staticCacheManager = staticCacheManager;
        }
        public void Execute()
        {
            _log.Information("Start import stocks from IS Premier");

            //string dirPath = @"c:\Data\Projects\underware\Eshop\cookoncept\oldsite\premier\";
            var dirPath = _settingService.LoadSetting<ISPremierSettings>().ImportDirectory;
            //string dirPath = "/home/jskrobak/tmp/cookoncept_data/premier";

            if (!Directory.Exists(dirPath))
                dirPath = @"c:\Data\Projects\Artipa\cookoncept\Resources\Premier\cenik";

            _log.Information($"Directory: {dirPath}");

            var csvProductFilePath = Directory.GetFiles(dirPath).Where(f => Path.GetFileName(f).StartsWith("cenik")).OrderBy(fn => fn).Last();
            _importManager.SyncStocks(csvProductFilePath);
        }
    }
}