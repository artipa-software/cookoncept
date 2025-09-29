using System;
using System.Collections.Generic;
using System.Text;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ImportExport.ISPremier.Models
{
    public class ConfigurationModel : BaseNopModel
    {
        [NopResourceDisplayName("Plugins.ImportExport.ISPremier.ImportDirectory")]
        public string ImportDirectory { get; set; }

        [NopResourceDisplayName("Plugins.ImportExport.ISPremier.ExportOrderFile")]
        public string ExportOrderFile { get; set; }

        [NopResourceDisplayName("Plugins.ImportExport.ISPremier.LastExportedOrderId")]
        public int LastExportedOrderId { get; set; }
    }
}
