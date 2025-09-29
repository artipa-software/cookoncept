// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Infrastructure.ResponseChangeMiddleware
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using ZAccount.Nop.Web.Mvc;

#nullable disable
namespace ZAccount.Nop.Web.Infrastructure
{
  public class ResponseChangeMiddleware
  {
    private readonly RequestDelegate _next;
    private readonly IResponseStreamRegistrar _responseStreamRegistrar;

    public ResponseChangeMiddleware(
      RequestDelegate next,
      IResponseStreamRegistrar responseStreamRegistrar)
    {
      this._next = next;
      this._responseStreamRegistrar = responseStreamRegistrar;
    }

    public async Task InvokeAsync(HttpContext context)
    {
      await using (ResponseStream responseStream = new ResponseStream(context))
      {
        try
        {
          this._responseStreamRegistrar.Register(responseStream);
          await this._next(context);
        }
        finally
        {
          this._responseStreamRegistrar.Release(responseStream);
        }
      }
    }
  }
}
