// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Infrastructure.NopStartup
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

#nullable disable
namespace ZAccount.Nop.Web.Infrastructure
{
  public class NopStartup : INopStartup
  {
    public int Order => 104;

    public void Configure(IApplicationBuilder application)
    {
      application.UseMiddleware<ResponseChangeMiddleware>();
    }

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
      IEnumerable<Assembly> assemblies = ((ApplicationPartManager) services.LastOrDefault<ServiceDescriptor>((Func<ServiceDescriptor, bool>) (descriptor => descriptor.ServiceType == typeof (ApplicationPartManager)))?.ImplementationInstance).ApplicationParts.OfType<AssemblyPart>().Where<AssemblyPart>((Func<AssemblyPart, bool>) (part => part.Name.StartsWith("ZAccount", StringComparison.InvariantCultureIgnoreCase))).Select<AssemblyPart, Assembly>((Func<AssemblyPart, Assembly>) (part => part.Assembly));
      ServiceCollectionExtensions.AddValidatorsFromAssemblies(services, assemblies, ServiceLifetime.Transient);
    }
  }
}
