using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ImportExport.ISPremier;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.ImportExport.ISPremier.Components
{
    /// <summary>
    /// Represents view component to display login button
    /// </summary>
    [ViewComponent(Name = ISPremierDefaults.VIEW_COMPONENT_NAME)]
    public class ISPremierImportViewComponent : NopViewComponent
    {
        /// <summary>
        /// Invoke view component
        /// </summary>
        /// <param name="widgetZone">Widget zone name</param>
        /// <param name="additionalData">Additional data</param>
        /// <returns>View component result</returns>
        public IViewComponentResult Invoke(string widgetZone, object additionalData)
        {
            return View("~/Plugins/ImportExport.ISPremier/Views/PublicInfo.cshtml");
        }
    }
}