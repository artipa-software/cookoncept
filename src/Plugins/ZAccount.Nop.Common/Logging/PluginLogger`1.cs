// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Logging.PluginLogger`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Logging;
using Nop.Services.Logging;
using Nop.Services.Plugins;
using System;
using System.Collections.Generic;

#nullable disable
namespace ZAccount.Nop.Common.Logging
{
  public class PluginLogger<TPlugin> : IPluginLogger<TPlugin>, ILogger where TPlugin : IPlugin
  {
    private readonly ILogger _logger;
    private readonly string _logMessagePrefix;
    private readonly bool _isDebugEnabled;

    public PluginLogger(ILogger logger, string logMessagePrefix)
      : this(logger, logMessagePrefix, false)
    {
    }

    public PluginLogger(ILogger logger, string logMessagePrefix, bool isDebugEnabled)
    {
      this._logger = logger;
      this._logMessagePrefix = logMessagePrefix;
      this._isDebugEnabled = isDebugEnabled;
    }

    public void ClearLog() => this._logger.ClearLog();

    public void DeleteLog(Log log) => this._logger.DeleteLog(log);

    public void DeleteLogs(IList<Log> logs) => this._logger.DeleteLogs(logs);

    public void Error(string message, Exception exception = null, Customer customer = null)
    {
      this._logger.Error(this.GetDecoratedMessage(message), exception, customer);
    }

    public IPagedList<Log> GetAllLogs(
      DateTime? fromUtc = null,
      DateTime? toUtc = null,
      string message = "",
      LogLevel? logLevel = null,
      int pageIndex = 0,
      int pageSize = 2147483647)
    {
      return this._logger.GetAllLogs(fromUtc, toUtc, message, logLevel, pageIndex, pageSize);
    }

    public Log GetLogById(int logId) => this._logger.GetLogById(logId);

    public IList<Log> GetLogByIds(int[] logIds) => this._logger.GetLogByIds(logIds);

    public void Information(string message, Exception exception = null, Customer customer = null)
    {
      this._logger.Information(this.GetDecoratedMessage(message), exception, customer);
    }

    public Log InsertLog(
      LogLevel logLevel,
      string shortMessage,
      string fullMessage = "",
      Customer customer = null)
    {
      return this._logger.InsertLog(logLevel, this.GetDecoratedMessage(shortMessage), fullMessage, customer);
    }

    public bool IsEnabled(LogLevel level)
    {
      return this._isDebugEnabled && level == 10 || this._logger.IsEnabled(level);
    }

    public void Warning(string message, Exception exception = null, Customer customer = null)
    {
      this._logger.Warning(this.GetDecoratedMessage(message), exception, customer);
    }

    private string GetDecoratedMessage(string message) => this._logMessagePrefix + message;
  }
}
