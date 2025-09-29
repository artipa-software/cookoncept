// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.TagHelpers.Admin.ZacBackLinkTagHelper
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Nop.Services.Localization;
using Nop.Web.Framework.Extensions;
using System;

#nullable disable
namespace ZAccount.Nop.Web.TagHelpers.Admin
{
  [HtmlTargetElement("zac-back-link", Attributes = "asp-action", TagStructure = TagStructure.WithoutEndTag)]
  public class ZacBackLinkTagHelper : TagHelper
  {
    private const string ControllerAttributeName = "asp-controller";
    private const string ActionAttributeName = "asp-action";
    private const string RouteAttributeName = "asp-route";
    private const string AreaAttributeName = "asp-area";
    private const string LinkTextAttributeName = "asp-link-text";
    private readonly IHtmlHelper _htmlHelper;
    private readonly ILocalizationService _localizationService;

    public ZacBackLinkTagHelper(IHtmlHelper htmlHelper, ILocalizationService localizationService)
    {
      this._htmlHelper = htmlHelper;
      this._localizationService = localizationService;
    }

    [HtmlAttributeName("asp-controller")]
    public string ControllerName { get; set; }

    [HtmlAttributeName("asp-action")]
    public string ActionName { get; set; }

    [HtmlAttributeName("asp-area")]
    public string Area { get; set; }

    [HtmlAttributeName("asp-link-text")]
    public string LinkText { get; set; }

    [HtmlAttributeNotBound]
    [ViewContext]
    public ViewContext ViewContext { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
      if (context == null)
        throw new ArgumentNullException(nameof (context));
      if (output == null)
        throw new ArgumentNullException(nameof (output));
      output.SuppressOutput();
      if (this._htmlHelper is IViewContextAware htmlHelper)
        htmlHelper.Contextualize(this.ViewContext);
      HtmlString htmlString = new HtmlString("<small><i class=\"fa fa-arrow-circle-left\"></i>" + HtmlExtensions.RenderHtmlContent(HtmlHelperLinkExtensions.ActionLink(this._htmlHelper, this._localizationService.GetResource(this.LinkText), this.ActionName, this.ControllerName, (object) new
      {
        area = this.Area
      })) + "</small>");
      output.Content.AppendHtml((IHtmlContent) htmlString);
    }
  }
}
