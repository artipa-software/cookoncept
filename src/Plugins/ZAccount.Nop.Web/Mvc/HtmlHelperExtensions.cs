// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Mvc.HtmlHelperExtensions
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

#nullable disable
namespace ZAccount.Nop.Web.Mvc
{
  public static class HtmlHelperExtensions
  {
    public static IHtmlContent BindEmbeddedFormToSubmitButtons(
      this IHtmlHelper htmlHelper,
      string tabId)
    {
      return (IHtmlContent) new HtmlString("\n<script type=\"text/javascript\">\n    $(document).ready(function() {\n                (function() {\n                    var onsubmit = function() {\n                        var frm = $('#" + tabId + " form');\n                $.ajax({ type: frm.attr('method'), url: frm.attr('action'), data: frm.serialize() });\n                    };\n            $(\"button[name='save']\").off('click.zac." + tabId + "').on('click.zac." + tabId + "', onsubmit);\n            $(\"button[name='save-continue']\").off('click.zac." + tabId + "').on('click.zac." + tabId + "', onsubmit);\n                })();\n            });\n</script>");
    }
  }
}
