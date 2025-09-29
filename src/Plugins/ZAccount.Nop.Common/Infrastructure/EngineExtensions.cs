// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Infrastructure.EngineExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Autofac;
using Nop.Core.Infrastructure;
using System;

#nullable disable
namespace ZAccount.Nop.Common.Infrastructure
{
  public static class EngineExtensions
  {
    public static T ResolveNamed<T>(this IEngine engine, string serviceName)
    {
      if (serviceName == null)
        throw new ArgumentNullException(nameof (serviceName));
      return engine.GetEngineEx().Scope.ResolveNamed<T>(serviceName);
    }

    public static IEngineEx GetEngineEx(this IEngine engine)
    {
      return engine != null ? engine.Resolve<IEngineEx>() : throw new ArgumentNullException(nameof (engine));
    }
  }
}
