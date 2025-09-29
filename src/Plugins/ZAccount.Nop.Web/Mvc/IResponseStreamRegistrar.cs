// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Mvc.IResponseStreamRegistrar
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Http;

#nullable disable
namespace ZAccount.Nop.Web.Mvc
{
  public interface IResponseStreamRegistrar
  {
    ResponseStream GetByHttpContext(HttpContext context);

    void Register(ResponseStream responseStream);

    void Release(ResponseStream responseStream);
  }
}
