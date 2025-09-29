// Decompiled with JetBrains decompiler
// Type: Nop.Web.Framework.TagHelpers.Admin.ZacSelectTagHelper
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Nop.Services.Localization;
using System.Linq;
using System.Text;

#nullable disable
namespace Nop.Web.Framework.TagHelpers.Admin
{
  [HtmlTargetElement("zac-select", TagStructure = TagStructure.WithoutEndTag)]
  public class ZacSelectTagHelper : NopSelectTagHelper
  {
    private readonly IHtmlHelper _htmlHelper;
    private readonly ILocalizationService _localizationService;

    public ZacSelectTagHelper(IHtmlHelper htmlHelper, ILocalizationService localizationService)
      : base(htmlHelper)
    {
      this._htmlHelper = htmlHelper;
      this._localizationService = localizationService;
    }

    [HtmlAttributeName("asp-no-items-text")]
    public string NoItemsText { get; set; }

    [HtmlAttributeName("asp-filter")]
    public string Filter { get; set; } = "contains";

    [HtmlAttributeName("asp-max-selected-items")]
    public string MaxSelectedItems { get; set; }

    protected bool IsMultiSelect
    {
      get
      {
        bool result;
        return bool.TryParse(this.IsMultiple, out result) & result;
      }
    }

    protected int? MaxSelectedItemsCount
    {
      get
      {
        int result;
        return !int.TryParse(this.MaxSelectedItems, out result) ? new int?() : new int?(result);
      }
    }

    public virtual void Process(TagHelperContext context, TagHelperOutput output)
    {
      base.Process(context, output);
      if (!this.IsMultiSelect)
        return;
      string str1 = this._htmlHelper.Id(this.For.Name);
      StringBuilder stringBuilder1 = new StringBuilder();
      stringBuilder1.Append("<script type=\"text/javascript\">\n$(document).ready(function() {\n    var listIdsInput = $('#" + str1 + "').data(\"kendoMultiSelect\");\n    listIdsInput.setOptions({");
      stringBuilder1.Append("autoClose: false,");
      int? selectedItemsCount = this.MaxSelectedItemsCount;
      if (selectedItemsCount.HasValue)
      {
        StringBuilder stringBuilder2 = stringBuilder1;
        selectedItemsCount = this.MaxSelectedItemsCount;
        string str2 = string.Format("maxSelectedItems: {0},", (object) selectedItemsCount.Value);
        stringBuilder2.Append(str2);
      }
      stringBuilder1.Append("filter: \"" + this.Filter + "\"");
      stringBuilder1.Append("});");
      if (!this.Items.Any<SelectListItem>() && !string.IsNullOrEmpty(this.NoItemsText))
      {
        string resource = this._localizationService.GetResource(this.NoItemsText);
        stringBuilder1.Append("\n    listIdsInput.setOptions({\n        enable: false,\n        placeholder: '" + resource + "'});\n    listIdsInput._placeholder();\n    listIdsInput._enable();");
      }
      stringBuilder1.Append("});\n</script>");
      output.PostContent.AppendHtml(stringBuilder1.ToString());
    }
  }
}
