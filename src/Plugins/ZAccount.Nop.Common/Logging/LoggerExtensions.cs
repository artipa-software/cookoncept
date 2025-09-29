// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Logging.LoggerExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Newtonsoft.Json;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Logging;
using Nop.Services.Logging;
using System;

#nullable disable
namespace ZAccount.Nop.Common.Logging
{
  public static class LoggerExtensions
  {
    public static void LogDebug(
      this ILogger logger,
      string message,
      Exception exception,
      Customer customer = null)
    {
      logger.LogDebug(message, exception.ToString(), customer);
    }

    public static void LogDebug(
      this ILogger logger,
      string message,
      string fullMessage = null,
      Customer customer = null)
    {
      if (!logger.IsEnabled((LogLevel) 10))
        return;
      logger.InsertLog((LogLevel) 10, message, fullMessage, customer);
    }

    public static void LogInfo(this ILogger logger, string message, string fullMessage = null)
    {
      if (!logger.IsEnabled((LogLevel) 20))
        return;
      logger.InsertLog((LogLevel) 20, message, fullMessage, (Customer) null);
    }

    public static void LogWarn(this ILogger logger, string message, string fullMessage = null)
    {
      if (!logger.IsEnabled((LogLevel) 30))
        return;
      logger.InsertLog((LogLevel) 30, message, fullMessage, (Customer) null);
    }

    public static void LogError(this ILogger logger, string message, Exception ex)
    {
      logger.InsertLog((LogLevel) 40, message, ex.ToString(), (Customer) null);
    }

    public static void LogError(this ILogger logger, string shortMessage, string fullMessage = null)
    {
      logger.InsertLog((LogLevel) 40, shortMessage, fullMessage, (Customer) null);
    }

    public static string DumpObject(this object instance)
    {
      return JsonConvert.SerializeObject(instance, (Formatting) 1);
    }
  }
}
