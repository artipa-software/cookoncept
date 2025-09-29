// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Mvc.JsonResultExtensions
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Mvc;
using System;
using System.Reflection;

#nullable disable
namespace ZAccount.Nop.Web.Mvc
{
  public static class JsonResultExtensions
  {
    public static TVal GetPropertyValue<TVal>(this JsonResult jsonResult, string propertyName)
    {
      return (TVal) jsonResult.GetPropertyValue(propertyName);
    }

    public static object GetPropertyValue(this JsonResult jsonResult, string propertyName)
    {
      if (jsonResult == null)
        throw new ArgumentNullException(nameof (jsonResult));
      if (string.IsNullOrWhiteSpace(propertyName))
        throw new ArgumentException("Argument 'propertyName' cannot be null or white space", nameof (propertyName));
      return jsonResult.Value.GetType().GetProperty(propertyName).GetValue(jsonResult.Value);
    }

    public static bool PropertyExists(this JsonResult jsonResult, string propertyName)
    {
      if (jsonResult == null)
        throw new ArgumentNullException(nameof (jsonResult));
      if (string.IsNullOrWhiteSpace(propertyName))
        throw new ArgumentException("Argument 'propertyName' cannot be null or white space", nameof (propertyName));
      return jsonResult.Value.GetType().GetProperty(propertyName) != (PropertyInfo) null;
    }
  }
}
