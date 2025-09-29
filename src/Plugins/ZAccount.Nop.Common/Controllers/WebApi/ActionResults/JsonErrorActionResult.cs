// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Controllers.WebApi.ActionResults.JsonErrorActionResult
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;

#nullable disable
namespace ZAccount.Nop.Common.Controllers.WebApi.ActionResults
{
  public class JsonErrorActionResult : IActionResult
  {
    private readonly object _resultObject;
    private readonly HttpStatusCode _statusCode;

    public JsonErrorActionResult(object resultObject, HttpStatusCode statusCode)
    {
      this._resultObject = resultObject;
      this._statusCode = statusCode;
    }

    public Task ExecuteResultAsync(ActionContext context)
    {
      if (context == null)
        throw new ArgumentNullException(nameof (context));
      string str = JsonConvert.SerializeObject(this._resultObject, (Formatting) 1, new JsonSerializerSettings()
      {
        NullValueHandling = (NullValueHandling) 1
      });
      HttpResponse response = context.HttpContext.Response;
      response.StatusCode = (int) this._statusCode;
      response.ContentType = "application/json";
      using (HttpResponseStreamWriter responseStreamWriter = new HttpResponseStreamWriter(response.Body, Encoding.UTF8))
        responseStreamWriter.Write(str);
      return Task.CompletedTask;
    }
  }
}
