// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Services.Storage.IValuePersistentService`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

#nullable disable
namespace ZAccount.Nop.Common.Services.Storage
{
  public interface IValuePersistentService<TVal> where TVal : new()
  {
    TVal Load(int storeId = 0);

    void Save(TVal value, int storeId = 0);
  }
}
