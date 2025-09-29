// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Infrastructure.DependencyRegistrar
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Autofac;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Nop.Core.Configuration;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using System;
using ZAccount.Nop.Web.Mvc;

#nullable disable
namespace ZAccount.Nop.Web.Infrastructure
{
  public class DependencyRegistrar : IDependencyRegistrar
  {
    public int Order => 2147473647;

    public void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
    {
      builder.RegisterType<ResponseStreamRegistrar>().As<IResponseStreamRegistrar>().SingleInstance();
      builder.Register<IUrlHelper>((Func<IComponentContext, IUrlHelper>) (context => context.Resolve<IUrlHelperFactory>().GetUrlHelper(context.Resolve<IActionContextAccessor>().ActionContext))).As<IUrlHelper>();
    }
  }
}
