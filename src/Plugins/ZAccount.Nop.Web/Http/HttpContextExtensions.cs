// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Http.HttpContextExtensions
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Http;
using System.Linq;

#nullable disable
namespace ZAccount.Nop.Web.Http
{
  public static class HttpContextExtensions
  {
    public static string GetFormValue(this HttpContext httpContext, string key)
    {
      return !httpContext.Request.HasFormContentType ? (string) null : httpContext.Request.Form[key].FirstOrDefault<string>();
    }

    public static string[] GetFormValues(this HttpContext httpContext, string key)
    {
      return !httpContext.Request.HasFormContentType ? (string[]) null : httpContext.Request.Form[key].ToArray();
    }
  }
}
