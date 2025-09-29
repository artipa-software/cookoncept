// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Mvc.ResponseChangeActionFilterAttribute
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core.Infrastructure;
using System;

#nullable disable
namespace ZAccount.Nop.Web.Mvc
{
  public abstract class ResponseChangeActionFilterAttribute : ActionFilterAttributeBase
  {
    private readonly IEngine _engine;

    protected ResponseChangeActionFilterAttribute(IEngine engine) => this._engine = engine;

    public abstract string ProcessResponse(ResultExecutedContext context, string response);

    public override void OnResultExecuting(ResultExecutingContext context)
    {
      this._engine.Resolve<IResponseStreamRegistrar>().GetByHttpContext(context.HttpContext)?.SetProcessResponseFunc(this, new Func<ResultExecutedContext, string, string>(this.ProcessResponse));
      base.OnResultExecuting(context);
    }

    public override void OnResultExecuted(ResultExecutedContext context)
    {
      this.SetFilterContext(context);
      base.OnResultExecuted(context);
    }

    private void SetFilterContext(ResultExecutedContext context)
    {
      this._engine.Resolve<IResponseStreamRegistrar>().GetByHttpContext(context.HttpContext)?.SetFilterContext(this, context);
    }
  }
}
