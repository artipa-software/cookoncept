// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Domain.IAttributeContainer
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core.Domain.Common;
using System.Collections.Generic;

#nullable disable
namespace ZAccount.Nop.Common.Domain
{
  public interface IAttributeContainer
  {
    IAttributeMetadata Metadata { get; }

    IDictionary<string, GenericAttribute> Attributes { get; }

    int EntityId { get; }

    int StoreId { get; set; }
  }
}
