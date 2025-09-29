// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Logging.IPluginLogger`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Services.Logging;
using Nop.Services.Plugins;

#nullable disable
namespace ZAccount.Nop.Common.Logging
{
  public interface IPluginLogger<TPlugin> : ILogger where TPlugin : IPlugin
  {
  }
}
