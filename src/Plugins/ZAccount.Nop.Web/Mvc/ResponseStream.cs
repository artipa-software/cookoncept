// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Mvc.ResponseStream
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

#nullable disable
namespace ZAccount.Nop.Web.Mvc
{
  public class ResponseStream : MemoryStream
  {
    private bool _disposed;
    private readonly Stream _originalStream;
    private Lazy<ConcurrentDictionary<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute>> _lazyFilterAttributes = new Lazy<ConcurrentDictionary<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute>>((Func<ConcurrentDictionary<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute>>) (() => new ConcurrentDictionary<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute>()), LazyThreadSafetyMode.PublicationOnly);

    internal ResponseStream(HttpContext context)
    {
      this._originalStream = context.Response.Body;
      this.Context = context;
      context.Features.Set<IHttpResponseBodyFeature>((IHttpResponseBodyFeature) new StreamResponseBodyFeature((Stream) this));
    }

    internal HttpContext Context { get; set; }

    internal void SetProcessResponseFunc(
      ResponseChangeActionFilterAttribute filterAttribute,
      Func<ResultExecutedContext, string, string> processResponseFunc)
    {
      ConcurrentDictionary<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute> concurrentDictionary = this._lazyFilterAttributes.Value;
      ResponseChangeActionFilterAttribute key1 = filterAttribute;
      ResponseStream.RegisteredFilterAttribute addValue = new ResponseStream.RegisteredFilterAttribute();
      addValue.ProcessResponseFunc = processResponseFunc;
      Func<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute, ResponseStream.RegisteredFilterAttribute> updateValueFactory = (Func<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute, ResponseStream.RegisteredFilterAttribute>) ((key, existing) =>
      {
        existing.ProcessResponseFunc = processResponseFunc;
        return existing;
      });
      concurrentDictionary.AddOrUpdate(key1, addValue, updateValueFactory);
    }

    internal void SetFilterContext(
      ResponseChangeActionFilterAttribute filterAttribute,
      ResultExecutedContext filterContext)
    {
      ConcurrentDictionary<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute> concurrentDictionary = this._lazyFilterAttributes.Value;
      ResponseChangeActionFilterAttribute key1 = filterAttribute;
      ResponseStream.RegisteredFilterAttribute addValue = new ResponseStream.RegisteredFilterAttribute();
      addValue.FilterContext = filterContext;
      Func<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute, ResponseStream.RegisteredFilterAttribute> updateValueFactory = (Func<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute, ResponseStream.RegisteredFilterAttribute>) ((key, existing) =>
      {
        existing.FilterContext = filterContext;
        return existing;
      });
      concurrentDictionary.AddOrUpdate(key1, addValue, updateValueFactory);
    }

    private bool AnyFilterRegistered()
    {
      return this._lazyFilterAttributes.IsValueCreated && this._lazyFilterAttributes.Value.Any<KeyValuePair<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute>>((Func<KeyValuePair<ResponseChangeActionFilterAttribute, ResponseStream.RegisteredFilterAttribute>, bool>) (x => x.Value.ProcessResponseFunc != null));
    }

    private byte[] CallProcessResponse()
    {
      string s = Encoding.UTF8.GetString(this.ToArray());
      foreach (ResponseStream.RegisteredFilterAttribute registeredFilterAttribute in this._lazyFilterAttributes.Value.Values.Where<ResponseStream.RegisteredFilterAttribute>((Func<ResponseStream.RegisteredFilterAttribute, bool>) (x => x.ProcessResponseFunc != null)))
        s = registeredFilterAttribute.ProcessResponseFunc(registeredFilterAttribute.FilterContext, s);
      return Encoding.UTF8.GetBytes(s);
    }

    public override Task FlushAsync(CancellationToken cancellationToken)
    {
      if (this.Context.Response.StatusCode == 204)
        return base.FlushAsync(cancellationToken);
      if (!this.AnyFilterRegistered() || !this.IsHtmlResponse())
      {
        if (this.Length == 0L)
          return base.FlushAsync(cancellationToken);
        this.Seek(0L, SeekOrigin.Begin);
        return this.CopyToAsync(this._originalStream, cancellationToken);
      }
      byte[] buffer = this.CallProcessResponse();
      this.Context.Response.ContentLength = new long?((long) buffer.Length);
      return this._originalStream.WriteAsync(buffer, 0, buffer.Length, cancellationToken);
    }

    public override void Flush()
    {
      if (this.Context.Response.StatusCode == 204)
        return;
      if (!this.AnyFilterRegistered() || !this.IsHtmlResponse())
      {
        if (this.Length == 0L)
          return;
        this.Seek(0L, SeekOrigin.Begin);
        this.CopyTo(this._originalStream);
      }
      else
      {
        byte[] buffer = this.CallProcessResponse();
        this.Context.Response.ContentLength = new long?((long) buffer.Length);
        this._originalStream.Write(buffer, 0, buffer.Length);
      }
    }

    private bool IsHtmlResponse()
    {
      return this.Context != null && this.Context.Response != null && !string.IsNullOrEmpty(this.Context.Response.ContentType) && this.Context.Response.ContentType.Contains("text/html", StringComparison.InvariantCultureIgnoreCase) && this.Context.Response.ContentType.Contains("utf-8", StringComparison.InvariantCultureIgnoreCase);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && !this._disposed)
      {
        this.Flush();
        this._disposed = true;
      }
      base.Dispose(disposing);
    }

    public override ValueTask DisposeAsync() => this.DisposeAsyncCore();

    private async ValueTask DisposeAsyncCore()
    {
      ResponseStream responseStream = this;
      await responseStream.FlushAsync();
      responseStream.Dispose(false);
    }

    private class RegisteredFilterAttribute
    {
      internal ResultExecutedContext FilterContext { get; set; }

      internal Func<ResultExecutedContext, string, string> ProcessResponseFunc { get; set; }
    }
  }
}
