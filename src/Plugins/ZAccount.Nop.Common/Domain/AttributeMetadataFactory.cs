// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Domain.AttributeMetadataFactory
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core.Infrastructure;

#nullable disable
namespace ZAccount.Nop.Common.Domain
{
  public class AttributeMetadataFactory : IAttributeMetadataFactory
  {
    private readonly IEngine _engine;

    public AttributeMetadataFactory(IEngine engine) => this._engine = engine;

    public TMetadata Create<TMetadata>() where TMetadata : class
    {
      return this._engine.Resolve<TMetadata>();
    }
  }
}
