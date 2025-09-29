// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Configuration.IPluginSettings
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core.Configuration;

#nullable disable
namespace ZAccount.Nop.Common.Configuration
{
  public interface IPluginSettings : ISettings
  {
    string DataVersion { get; set; }

    bool RemoveSettingsOnPlugingUninstall { get; set; }

    bool RemoveLocalizationOnPluginUninstall { get; set; }
  }
}
