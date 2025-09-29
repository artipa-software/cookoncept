// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Factories.IFactory`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

#nullable disable
namespace ZAccount.Nop.Common.Factories
{
  public interface IFactory<T> where T : class
  {
    T Create(params (string name, object value)[] parameters);

    T Create<TParam>(TParam typedParam);
  }
}
