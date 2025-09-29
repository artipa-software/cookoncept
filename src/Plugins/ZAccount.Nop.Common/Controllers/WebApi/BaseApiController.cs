// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Controllers.WebApi.BaseApiController
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Microsoft.AspNetCore.Mvc;
using System.Net;
using ZAccount.Nop.Common.Controllers.WebApi.ActionResults;

#nullable disable
namespace ZAccount.Nop.Common.Controllers.WebApi
{
  public abstract class BaseApiController : ControllerBase
  {
    public IActionResult JsonError(object resultObject, HttpStatusCode statusCode)
    {
      return (IActionResult) new JsonErrorActionResult(resultObject, statusCode);
    }

    public IActionResult JsonError(string errorMessage, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
      return (IActionResult) new JsonErrorActionResult((object) new
      {
        ErrorMessage = errorMessage
      }, statusCode);
    }
  }
}
