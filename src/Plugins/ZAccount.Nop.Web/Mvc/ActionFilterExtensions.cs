// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Mvc.ActionFilterExtensions
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Nop.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using ZAccount.Nop.Web.Http;

#nullable disable
namespace ZAccount.Nop.Web.Mvc
{
  public static class ActionFilterExtensions
  {
    public static HttpMethod GetHttpMethod(this ActionContext context)
    {
      return new HttpMethod(context.HttpContext.Request.Method);
    }

    public static ModelStateEntry GetValue(this ModelStateDictionary modelState, string key)
    {
      if (modelState == null)
        throw new ArgumentNullException(nameof (modelState));
      ModelStateEntry modelStateEntry;
      return modelState.TryGetValue(key, out modelStateEntry) ? modelStateEntry : (ModelStateEntry) null;
    }

    public static ControllerContext GetControllerContext(
      this ActionExecutedContext actionExecutedContext)
    {
      if (actionExecutedContext == null)
        throw new ArgumentNullException(nameof (actionExecutedContext));
      if (actionExecutedContext.Controller is Controller controller)
        return controller.ControllerContext;
      throw new InvalidCastException("Unable to cast Controller property to valid instance");
    }

    public static TVal GetFormValue<TVal>(this FilterContext filterContext, string key)
    {
      string formValue = filterContext.GetFormValue(key);
      return formValue == null ? default (TVal) : CommonHelper.To<TVal>((object) formValue);
    }

    public static IEnumerable<TItem> GetFormValues<TItem>(
      this FilterContext filterContext,
      string key)
    {
      string[] formValues = filterContext.GetFormValues(key);
      return formValues == null ? Enumerable.Empty<TItem>() : ((IEnumerable<string>) formValues).Select<string, TItem>((Func<string, TItem>) (x => CommonHelper.To<TItem>((object) x)));
    }

    public static string[] GetFormValues(this FilterContext filterContext, string key)
    {
      return filterContext.HttpContext.GetFormValues(key);
    }

    public static string GetFormValue(this FilterContext filterContext, string key)
    {
      return filterContext.HttpContext.GetFormValue(key);
    }

    public static ControllerActionDescriptor GetControllerActionDescriptor(
      this ActionExecutedContext actionExecutedContext)
    {
      return actionExecutedContext.GetControllerContext().ActionDescriptor;
    }
  }
}
