// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Services.IAttributeContainerService
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using ZAccount.Nop.Common.Domain;

#nullable disable
namespace ZAccount.Nop.Common.Services
{
  public interface IAttributeContainerService
  {
    void DeleteAttributes(IAttributeContainer container, int storeId);

    void LoadAttributes(IAttributeContainer container, int storeId, bool fallbackToDefaultStore = true);

    void SaveAttribute(IAttributeContainer container, int storeId);
  }
}
