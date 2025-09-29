using System;
using System.Collections.Generic;
using System.Text;
using Nop.Core;
using Nop.Core.Domain.Tasks;
using Nop.Plugin.ImportExport.ISPremier;
using Nop.Services.Configuration;
using Nop.Services.Plugins;
using Nop.Services.Tasks;

namespace Nop.Plugin.Import_export.ISPremier
{
    public class ISPremierImportExport : BasePlugin
    {
        private readonly ISettingService _settingService;
        private readonly IWebHelper _webHelper;
        private readonly IScheduleTaskService _scheduleTaskService;

        private readonly ScheduleTask[] _scheduledTasks;

        public ISPremierImportExport(ISettingService settingService, IWebHelper webHelper, IScheduleTaskService scheduleTaskService)
        {
            _settingService = settingService;
            _webHelper = webHelper;
            _scheduleTaskService = scheduleTaskService;

            _scheduledTasks = new ScheduleTask[]
            {
                new ScheduleTask()
                {
                    Enabled = true,
                    Name = "IS Premier - import catalog",
                    Type = typeof(ISPremierImportCatalog).FullName
                },
                new ScheduleTask()
                {
                    Enabled = true,
                    Name = "IS Premier - export orders",
                    Type = typeof(ISPremierExportOrders).FullName
                }
            };
        }

        public override void Install()
        {
            //settings
            _settingService.SaveSetting(new ISPremierSettings
            {
                ExportOrderFile = "/objednavky/orders.csv",
                ImportDirectory = "/cenik"
            });


            foreach(var scheduledTask in _scheduledTasks)
                _scheduleTaskService.InsertTask(scheduledTask);

           
            //locales
            //_localizationService.AddOrUpdatePluginLocaleResource("Enums.Nop.Plugin.Payments.Square.Domain.TransactionMode.Authorize", "Authorize only");

            base.Install();
        }

        public override void Uninstall()
        {
            //settings
            _settingService.DeleteSetting<ISPremierSettings>();

            foreach (var scheduledTask in _scheduledTasks)
            {
                var task = _scheduleTaskService.GetTaskByType(scheduledTask.Type);

                if (task != null)
                    _scheduleTaskService.DeleteTask(task);
            }
            
            var oldTask = _scheduleTaskService.GetTaskByType("Nop.Plugin.Import.ISPremier.Import, Nop.Plugin.Import.ISPremier");
            if(oldTask != null)
                _scheduleTaskService.DeleteTask(oldTask);


            //locales
            //_localizationService.DeletePluginLocaleResource("Enums.Nop.Plugin.Payments.Square.Domain.TransactionMode.Authorize");

            base.Uninstall();
        }

        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return $"{_webHelper.GetStoreLocation()}Admin/ISPremier/Configure";
        }


        /// <summary>
        /// Gets a name of a view component for displaying plugin in public store ("payment info" checkout step)
        /// </summary>
        /// <returns>View component name</returns>
        public string GetPublicViewComponentName()
        {
            return ISPremierDefaults.VIEW_COMPONENT_NAME;
        }
    }
}
