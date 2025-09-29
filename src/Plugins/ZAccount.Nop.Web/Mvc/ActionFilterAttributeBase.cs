// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Mvc.ActionFilterAttributeBase
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq.Expressions;

#nullable disable
namespace ZAccount.Nop.Web.Mvc
{
  public abstract class ActionFilterAttributeBase : ActionFilterAttribute, IFilterProvider
  {
    public virtual void OnProvidersExecuted(FilterProviderContext context)
    {
    }

    public virtual void OnProvidersExecuting(FilterProviderContext context)
    {
      if (!(context.ActionContext.ActionDescriptor is ControllerActionDescriptor actionDescriptor) || !this.RegisterCondition.Compile()(context.ActionContext, actionDescriptor))
        return;
      ActionFilterAttributeBase filter = this;
      context.Results.Add(new FilterItem(new FilterDescriptor((IFilterMetadata) filter, FilterScope.Action), (IFilterMetadata) filter));
    }

    protected abstract Expression<Func<ActionContext, ControllerActionDescriptor, bool>> RegisterCondition { get; }
  }
}
