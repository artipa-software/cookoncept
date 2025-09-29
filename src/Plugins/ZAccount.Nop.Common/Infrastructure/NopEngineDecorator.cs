// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Infrastructure.NopEngineDecorator
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Configuration;
using Nop.Core.Infrastructure;
using System;
using System.Collections.Generic;

#nullable disable
namespace ZAccount.Nop.Common.Infrastructure
{
  public class NopEngineDecorator : IEngineEx, IEngine
  {
    private readonly IEngine _engine;
    private readonly Lazy<ILifetimeScope> _lazyLifetimeScope;

    public NopEngineDecorator(IEngine engine)
    {
      this._engine = engine;
      this._lazyLifetimeScope = new Lazy<ILifetimeScope>(new Func<ILifetimeScope>(this.GetLifetimeScope));
    }

    public ILifetimeScope Scope => this.GetLifetimeScope();

    private IServiceProvider GetServiceProvider()
    {
      if (!(this._engine is NopEngine engine))
        return (IServiceProvider) null;
      IServiceProvider serviceProvider = engine.ServiceProvider;
      return serviceProvider == null ? (IServiceProvider) null : (serviceProvider != null ? serviceProvider.GetService<IHttpContextAccessor>() : (IHttpContextAccessor) null)?.HttpContext?.RequestServices ?? serviceProvider;
    }

    private ILifetimeScope GetLifetimeScope()
    {
      return this.GetServiceProvider() is AutofacServiceProvider serviceProvider ? serviceProvider.LifetimeScope : (ILifetimeScope) null;
    }

    public void ConfigureRequestPipeline(IApplicationBuilder application)
    {
      this._engine.ConfigureRequestPipeline(application);
    }

    public void ConfigureServices(
      IServiceCollection services,
      IConfiguration configuration,
      NopConfig nopConfig)
    {
      this._engine.ConfigureServices(services, configuration, nopConfig);
    }

    public T Resolve<T>() where T : class => this._engine.Resolve<T>();

    public object Resolve(Type type) => this._engine.Resolve(type);

    public IEnumerable<T> ResolveAll<T>() => this._engine.ResolveAll<T>();

    public object ResolveUnregistered(Type type) => this._engine.ResolveUnregistered(type);

    public void RegisterDependencies(ContainerBuilder containerBuilder, NopConfig nopConfig)
    {
      this._engine.RegisterDependencies(containerBuilder, nopConfig);
    }
  }
}
