// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Infrastructure.NopStartupBase`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Domain.Customers;
using Nop.Core.Infrastructure;
using Nop.Services.Logging;
using Nop.Services.Plugins;
using System;
using ZAccount.Nop.Common.Logging;
using ZAccount.Nop.Common.ScheduleTasks;

#nullable disable
namespace ZAccount.Nop.Common.Infrastructure
{
  public abstract class NopStartupBase<TPlugin> where TPlugin : IPlugin
  {
    private readonly ILogger _logger;
    private readonly IScheduleTaskManager _scheduleTaskManager;
    private readonly Lazy<PluginDescriptor> _lazyPluginDescriptor;

    public NopStartupBase(string pluginSystemName)
      : this(EngineContext.Current.Resolve<IPluginService>(), (ILogger) EngineContext.Current.Resolve<IPluginLogger<TPlugin>>(), pluginSystemName, EngineContext.Current.Resolve<IScheduleTaskManager>())
    {
    }

    public NopStartupBase(
      IPluginService pluginService,
      ILogger logger,
      string pluginSystemName,
      IScheduleTaskManager scheduleTaskManager)
    {
      this._logger = logger;
      this._scheduleTaskManager = scheduleTaskManager;
      this._lazyPluginDescriptor = new Lazy<PluginDescriptor>((Func<PluginDescriptor>) (() => pluginService?.GetPluginDescriptorBySystemName<IPlugin>(pluginSystemName, (LoadPluginsMode) 10, (Customer) null, 0, (string) null)));
    }

    protected PluginDescriptor PluginDescriptor => this._lazyPluginDescriptor.Value;

    protected bool PluginInstalled
    {
      get => this.PluginDescriptor != null && this.PluginDescriptor.Installed;
    }

    public virtual void Execute()
    {
      if (!this.PluginInstalled)
        return;
      this._logger.LogInfo("Starting '" + ((PluginDescriptorBaseInfo) this.PluginDescriptor).SystemName + "' version " + ((PluginDescriptorBaseInfo) this.PluginDescriptor).Version);
      this._scheduleTaskManager.RegisterPluginScheduleTasks(((PluginDescriptorBaseInfo) this.PluginDescriptor).SystemName);
    }

    public virtual void Configure(IApplicationBuilder application) => this.Execute();

    public virtual void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
    }
  }
}
