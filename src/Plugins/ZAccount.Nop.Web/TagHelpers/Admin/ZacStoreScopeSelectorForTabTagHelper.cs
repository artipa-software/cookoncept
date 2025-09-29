// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.TagHelpers.Admin.ZacStoreScopeSelectorForTabTagHelper
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Nop.Services.Localization;
using Nop.Web.Framework.Extensions;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

#nullable disable
namespace ZAccount.Nop.Web.TagHelpers.Admin
{
  [HtmlTargetElement("zac-store-scope-selector-for-tab")]
  public class ZacStoreScopeSelectorForTabTagHelper : TagHelper
  {
    private readonly IViewComponentHelper _viewComponentHelper;
    private readonly ILocalizationService _localizationService;

    public ZacStoreScopeSelectorForTabTagHelper(
      IViewComponentHelper viewComponentHelper,
      ILocalizationService localizationService)
    {
      this._viewComponentHelper = viewComponentHelper;
      this._localizationService = localizationService;
    }

    [HtmlAttributeName("asp-tab-id")]
    public string TabId { get; set; }

    [HtmlAttributeName("asp-loading-text")]
    public string LoadingText { get; set; }

    [HtmlAttributeName("asp-return-url")]
    public string Url { get; set; }

    [HtmlAttributeNotBound]
    [ViewContext]
    public ViewContext ViewContext { get; set; }

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
      output.SuppressOutput();
      if (this._viewComponentHelper is IViewContextAware viewComponentHelper)
        viewComponentHelper.Contextualize(this.ViewContext);
      IHtmlContent htmlContent = await this._viewComponentHelper.InvokeAsync("StoreScopeConfiguration");
      string newValue = Regex.Replace("$('#" + this.TabId + "').html('" + this._localizationService.GetResource(this.LoadingText) + "');\n$.ajax({async: true, cache: false, type: 'GET', url: this.value}).done(function(data) {\n$('#" + this.TabId + "').html(data);});", "\\t|\\n|\\r", string.Empty);
      string input = HtmlExtensions.ToHtmlString(htmlContent).Replace("setLocation(this.value);", newValue).Replace("\"store-scope-configuration\"", "\"" + this.TabId + "-store-scope-conf\"").Replace("onclick=\"checkAllOverriddenStoreValue(this)\"", "id=\"" + this.TabId + "-checkall\"").Trim();
      if (!string.IsNullOrEmpty(this.Url))
        input = Regex.Replace(input, "(?<=returnUrl=)([^\"]+)(?=\")", WebUtility.UrlEncode(this.Url));
      string[] strArray = new string[8]
      {
        input,
        "<script type=\"text/javascript\">\n    $(document).ready(function() {\n        $('#",
        this.TabId,
        " .multi-store-override-option').each(function (k, v) {\n            checkOverriddenStoreValue(v, $(v).attr('data-for-input-selector'));\n        });\n\n        $('#",
        this.TabId,
        "-checkall').change(function(){            \n            var checked = this.checked;\n            $('#",
        this.TabId,
        " .multi-store-override-option').each(function (k, v) {\n                $(v).attr('checked', checked);\n                checkOverriddenStoreValue(v, $(v).attr('data-for-input-selector'));\n            });\n        });        \n    });\n</script>"
      };
      output.Content.AppendHtml((IHtmlContent) new HtmlString(string.Concat(strArray)));
    }
  }
}
