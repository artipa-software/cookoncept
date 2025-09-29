// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Contexts.StoreContextDecorator
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Stores;

#nullable disable
namespace ZAccount.Nop.Common.Contexts
{
  public class StoreContextDecorator : IStoreContext
  {
    private readonly IStoreContext _storeContext;
    private Store _currentStore;
    private int? _activeStoreScopeConfiguration;

    public StoreContextDecorator(IStoreContext storeContext) => this._storeContext = storeContext;

    public Store CurrentStore
    {
      get => this._currentStore ?? this._storeContext.CurrentStore;
      set => this._currentStore = value;
    }

    public int ActiveStoreScopeConfiguration
    {
      get
      {
        return !this._activeStoreScopeConfiguration.HasValue ? this._storeContext.ActiveStoreScopeConfiguration : this._activeStoreScopeConfiguration.Value;
      }
      set => this._activeStoreScopeConfiguration = new int?(value);
    }
  }
}
