// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Extensions.ExpressionExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using System;
using System.Linq.Expressions;
using System.Reflection;

#nullable disable
namespace ZAccount.Nop.Common.Extensions
{
  public static class ExpressionExtensions
  {
    public static Func<TEntity, TVal> BuildGetPropertyValueFunc<TEntity, TVal>(
      this Expression<Func<TEntity, TVal>> propertySelector)
    {
      PropertyInfo propertyInfo;
      propertySelector.CheckPropertySelector<TEntity, TVal>(out propertyInfo);
      return (Func<TEntity, TVal>) (entity => (TVal) propertyInfo.GetValue((object) entity));
    }

    public static Action<TEntity, TVal> BuildSetPropertyValueAction<TEntity, TVal>(
      this Expression<Func<TEntity, TVal>> propertySelector)
    {
      PropertyInfo propertyInfo;
      propertySelector.CheckPropertySelector<TEntity, TVal>(out propertyInfo);
      return (Action<TEntity, TVal>) ((entity, newValue) => propertyInfo.SetValue((object) entity, (object) newValue));
    }

    public static void CheckPropertySelector<TEntity, TVal>(
      this Expression<Func<TEntity, TVal>> propertySelector,
      out PropertyInfo propertyInfo)
    {
      if (!(propertySelector.Body is MemberExpression body))
        throw new ArgumentException(string.Format("Expression '{0}' refers to a method, not a property.", (object) propertySelector));
      propertyInfo = body.Member as PropertyInfo;
      if (propertyInfo == (PropertyInfo) null)
        throw new ArgumentException(string.Format("Expression '{0}' refers to a field, not a property.", (object) propertySelector));
    }
  }
}
