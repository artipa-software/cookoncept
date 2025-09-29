// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.TagHelpers.Admin.ZacOverrideStoreCheckboxForKendoGridTagHelper
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Nop.Web.Framework.TagHelpers.Admin;
using System.Text.RegularExpressions;

#nullable disable
namespace ZAccount.Nop.Web.TagHelpers.Admin
{
  [HtmlTargetElement("zac-override-store-checkbox-kendo", Attributes = "asp-for", TagStructure = TagStructure.WithoutEndTag)]
  public class ZacOverrideStoreCheckboxForKendoGridTagHelper : NopOverrideStoreCheckboxHelper
  {
    private const string ForAttributeName = "asp-for";
    private const string ParentContainerAttributeName = "asp-parent-container";

    public ZacOverrideStoreCheckboxForKendoGridTagHelper(IHtmlHelper htmlHelper)
      : base(htmlHelper)
    {
    }

    [HtmlAttributeName("asp-parent-container")]
    public string ParentContainer
    {
      get => base.ParentContainer;
      set => base.ParentContainer = value + ".k-grid";
    }

    public virtual void Process(TagHelperContext context, TagHelperOutput output)
    {
      base.Process(context, output);
      if (this.StoreScope <= 0)
        return;
      string encoded = Regex.Replace(Regex.Replace(output.Content.GetContent(), "onclick=\"[^\"]*\"", "onclick=\"checkOverriddenStoreValue(this, '#" + this.ParentContainer + ".k-grid')\""), "data-for-input-selector=\"[^\"]*\"", "data-for-input-selector=\"#" + this.ParentContainer + ".k-grid\"");
      output.Content.SetHtmlContent(encoded);
    }
  }
}
