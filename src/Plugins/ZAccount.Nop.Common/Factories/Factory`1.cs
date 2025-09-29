// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Factories.Factory`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Autofac;
using Autofac.Core;
using Nop.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using ZAccount.Nop.Common.Infrastructure;

#nullable disable
namespace ZAccount.Nop.Common.Factories
{
  public class Factory<T> : IFactory<T> where T : class
  {
    private readonly IEngineEx _engine;

    public Factory(IEngineEx engine) => this._engine = engine;

    public T Create(params (string name, object value)[] parameters)
    {
      return parameters == null || !((IEnumerable<(string, object)>) parameters).Any<(string, object)>() ? ((IEngine) this._engine).Resolve<T>() : this._engine.Scope.Resolve<T>((IEnumerable<Parameter>) ((IEnumerable<(string, object)>) parameters).Select<(string, object), NamedParameter>((Func<(string, object), NamedParameter>) (param => new NamedParameter(param.name, param.value))));
    }

    public T Create<TParam>(TParam typedParam)
    {
      if ((object) typedParam == null)
        return ((IEngine) this._engine).Resolve<T>();
      return this._engine.Scope.Resolve<T>((Parameter) new TypedParameter(typeof (TParam), (object) typedParam));
    }
  }
}
