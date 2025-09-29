// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Infrastructure.DependencyRegistrar
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Autofac;
using Autofac.Builder;
using Nop.Core;
using Nop.Core.Configuration;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using ZAccount.Nop.Common.Contexts;
using ZAccount.Nop.Common.Factories;
using ZAccount.Nop.Common.Services;
using ZAccount.Nop.Common.ScheduleTasks;

#nullable disable
namespace ZAccount.Nop.Common.Infrastructure
{
  public class DependencyRegistrar : IDependencyRegistrar
  {
    public int Order => 2147473647;

    public void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
    {
      builder.RegisterGeneric(typeof (Factory<>)).As(typeof (IFactory<>));
      builder.RegisterType<NopEngineDecorator>().As<IEngineEx>().SingleInstance().IfNotRegistered<NopEngineDecorator, ConcreteReflectionActivatorData, SingleRegistrationStyle>(typeof (IEngineEx));
      builder.RegisterType<ScheduleTaskManager>().As<IScheduleTaskManager>().SingleInstance();
      builder.RegisterDecorator<StoreContextDecorator, IStoreContext>();
      builder.RegisterType<LocalizedEntityResolver>().As<ILocalizedEntityResolver>().IfNotRegistered<LocalizedEntityResolver, ConcreteReflectionActivatorData, SingleRegistrationStyle>(typeof (ILocalizedEntityResolver));
    }
  }
}
