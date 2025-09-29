// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Infrastructure.IEngineEx
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Autofac;
using Nop.Core.Infrastructure;

#nullable disable
namespace ZAccount.Nop.Common.Infrastructure
{
  public interface IEngineEx : IEngine
  {
    ILifetimeScope Scope { get; }
  }
}
