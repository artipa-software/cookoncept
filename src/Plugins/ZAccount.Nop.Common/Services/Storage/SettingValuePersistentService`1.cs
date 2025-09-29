// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Services.Storage.SettingValuePersistentService`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core.Configuration;
using Nop.Services.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

#nullable disable
namespace ZAccount.Nop.Common.Services.Storage
{
  public class SettingValuePersistentService<TVal> : IValuePersistentService<TVal> where TVal : new()
  {
    private readonly ISettingService _settingService;
    private readonly Lazy<MethodInfo> _lazySaveSettingMethodInfo;

    public SettingValuePersistentService(ISettingService settingService)
    {
      this._settingService = settingService;
      this._lazySaveSettingMethodInfo = new Lazy<MethodInfo>((Func<MethodInfo>) (() => ((IEnumerable<MethodInfo>) settingService.GetType().GetMethods()).First<MethodInfo>((Func<MethodInfo, bool>) (item => item.Name == "SaveSetting" && item.GetParameters().Length == 2)).MakeGenericMethod(typeof (TVal))));
    }

    public TVal Load(int storeId = 0)
    {
      if (!typeof (ISettings).IsAssignableFrom(typeof (TVal)))
        throw new InvalidOperationException("TVal has to implement ISettings interface");
      return (TVal) this._settingService.LoadSetting(typeof (TVal), storeId);
    }

    public void Save(TVal value, int storeId = 0)
    {
      if (!typeof (ISettings).IsAssignableFrom(typeof (TVal)))
        throw new InvalidOperationException("TVal has to implement ISettings interface");
      this._lazySaveSettingMethodInfo.Value.Invoke((object) this._settingService, new object[2]
      {
        (object) value,
        (object) storeId
      });
    }
  }
}
