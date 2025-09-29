// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Services.Storage.EntityPropertyValuePersistentService`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using System;

#nullable disable
namespace ZAccount.Nop.Common.Services.Storage
{
  public class EntityPropertyValuePersistentService<TVal> : IValuePersistentService<TVal> where TVal : new()
  {
    public TVal Load(int storeId = 0) => throw new NotImplementedException();

    public void Save(TVal value, int storeId = 0) => throw new NotImplementedException();
  }
}
