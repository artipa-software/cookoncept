// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Mvc.ResponseStreamRegistrar
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

#nullable disable
namespace ZAccount.Nop.Web.Mvc
{
  public class ResponseStreamRegistrar : IResponseStreamRegistrar
  {
    private IDictionary<HttpContext, ResponseStream> _streamDictionary = (IDictionary<HttpContext, ResponseStream>) new ConcurrentDictionary<HttpContext, ResponseStream>();

    public void Register(ResponseStream responseStream)
    {
      this._streamDictionary[responseStream.Context] = responseStream != null ? responseStream : throw new ArgumentNullException(nameof (responseStream));
    }

    public ResponseStream GetByHttpContext(HttpContext context)
    {
      ResponseStream responseStream;
      return this._streamDictionary.TryGetValue(context, out responseStream) ? responseStream : (ResponseStream) null;
    }

    public void Release(ResponseStream responseStream)
    {
      if (responseStream == null)
        throw new ArgumentNullException(nameof (responseStream));
      this._streamDictionary.Remove(responseStream.Context);
    }
  }
}
