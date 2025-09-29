// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Extensions.TabStripHelper
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

#nullable disable
namespace ZAccount.Nop.Web.Extensions
{
  public static class TabStripHelper
  {
    public static void AddAdminTab(
      this IList<IHtmlContent> blocksToRender,
      string attachToElementWithId,
      string tabTitle,
      string loadingText,
      string contentUrl,
      string tabId = null)
    {
      IHtmlContent htmlContent = TabStripHelper.RenderAdminTab(attachToElementWithId, tabTitle, loadingText, contentUrl, tabId);
      blocksToRender.Add(htmlContent);
    }

    public static IHtmlContent RenderAdminTab(
      string attachToElementWithId,
      string tabTitle,
      string loadingText,
      string contentUrl,
      string tabId = null)
    {
      tabId = string.IsNullOrEmpty(tabId) ? "tab-" + tabTitle.Trim().ToLower().Replace(" ", "-").Replace("'", "\"").Replace(".", "") : tabId;
      return (IHtmlContent) new HtmlString("<script>\n                    $(document).ready(function() {\n                        $('#" + attachToElementWithId + " > .nav-tabs').append('<li><a data-tab-name=\"" + tabId + "\" data-toggle=\"tab\" href=\"#" + tabId + "\">" + tabTitle + "</a></li>');\n                        $('#" + attachToElementWithId + " > .tab-content').append('<div class=\"tab-pane\" id=\"" + tabId + "\" data-contenturl=\"" + contentUrl + "\">" + loadingText + "</div>');\n                    });\n\n                    $(document).one('click', 'a[data-tab-name=" + tabId + "]', function() {\n                        $(this).tab('show');\n                        $.ajax({async: true, cache: false, type: 'GET', url: '" + contentUrl + "'}).done(function(data) {$('#" + tabId + "').html(data);}); \n                    });\n                </script>");
    }

    public static TModel GetModel<TModel>(this IHtmlHelper htmlHelper) where TModel : class
    {
      if (htmlHelper == null)
        throw new ArgumentNullException(nameof (htmlHelper));
      return htmlHelper.ViewData.Model as TModel;
    }
  }
}
