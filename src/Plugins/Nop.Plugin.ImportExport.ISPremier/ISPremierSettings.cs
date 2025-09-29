using System;
using System.Collections.Generic;
using System.Text;
using Nop.Core.Configuration;

namespace Nop.Plugin.ImportExport.ISPremier
{
    public class ISPremierSettings : ISettings
    {
        public string ImportDirectory { get; set; }
        public string ExportOrderFile { get; set; }
        public int LastExportedOrderId { get; set; }
    }
}
