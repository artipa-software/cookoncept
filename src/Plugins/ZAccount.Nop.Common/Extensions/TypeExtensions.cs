// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Extensions.TypeExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using System;

#nullable disable
namespace ZAccount.Nop.Common.Extensions
{
  public static class TypeExtensions
  {
    public static object GetDefaultValue(this Type type)
    {
      return !type.IsValueType || !(Nullable.GetUnderlyingType(type) == (Type) null) ? (object) null : Activator.CreateInstance(type);
    }
  }
}
