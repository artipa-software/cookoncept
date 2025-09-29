// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Services.LocalizedEntityResolver
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Localization;
using Nop.Core.Infrastructure;
using Nop.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Reflection;
using ZAccount.Nop.Common.Extensions;

#nullable disable
namespace ZAccount.Nop.Common.Services
{
  public class LocalizedEntityResolver : ILocalizedEntityResolver
  {
    private readonly IRepository<LocalizedProperty> _localizedPropertyRepository;
    private readonly IEngine _nopEngine;
    private readonly Dictionary<LocalizedEntityResolver.CacheKey, int?> _cachedEntityId = new Dictionary<LocalizedEntityResolver.CacheKey, int?>();

    public LocalizedEntityResolver(
      IRepository<LocalizedProperty> localizedPropertyRepository,
      IEngine nopEngine)
    {
      this._localizedPropertyRepository = localizedPropertyRepository;
      this._nopEngine = nopEngine;
    }

    public LocalizedProperty GetLocalizedProperty<TEntity>(
      Expression<Func<TEntity, string>> keySelector,
      string propertyValue,
      int languageId)
      where TEntity : BaseEntity
    {
      // ISSUE: object of a compiler-generated type is created
      // ISSUE: variable of a compiler-generated type
      LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity> cDisplayClass50 = new LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>();
      // ISSUE: reference to a compiler-generated field
      cDisplayClass50.languageId = languageId;
      // ISSUE: reference to a compiler-generated field
      cDisplayClass50.propertyValue = propertyValue;
      // ISSUE: reference to a compiler-generated field
      keySelector.CheckPropertySelector<TEntity, string>(out cDisplayClass50.propInfo);
      ParameterExpression parameterExpression;
      // ISSUE: method reference
      // ISSUE: method reference
      // ISSUE: method reference
      // ISSUE: field reference
      // ISSUE: type reference
      // ISSUE: method reference
      // ISSUE: method reference
      // ISSUE: field reference
      // ISSUE: type reference
      // ISSUE: method reference
      // ISSUE: field reference
      // ISSUE: type reference
      return this._localizedPropertyRepository.Table.Where<LocalizedProperty>(Expression.Lambda<Func<LocalizedProperty, bool>>((Expression) Expression.AndAlso((Expression) Expression.AndAlso((Expression) Expression.AndAlso((Expression) Expression.Equal((Expression) Expression.Property((Expression) parameterExpression, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (LocalizedProperty.get_LocaleKeyGroup))), (Expression) Expression.Property((Expression) Expression.Constant((object) typeof (TEntity), typeof (Type)), (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (MemberInfo.get_Name)))), (Expression) Expression.Equal((Expression) Expression.Property((Expression) parameterExpression, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (LocalizedProperty.get_LocaleKey))), (Expression) Expression.Property((Expression) Expression.Field((Expression) Expression.Constant((object) cDisplayClass50, typeof (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>)), FieldInfo.GetFieldFromHandle(__fieldref (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>.propInfo), __typeref (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>))), (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (MemberInfo.get_Name))))), (Expression) Expression.Equal((Expression) Expression.Property((Expression) parameterExpression, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (LocalizedProperty.get_LanguageId))), (Expression) Expression.Field((Expression) Expression.Constant((object) cDisplayClass50, typeof (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>)), FieldInfo.GetFieldFromHandle(__fieldref (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>.languageId), __typeref (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>))))), (Expression) Expression.Equal((Expression) Expression.Property((Expression) parameterExpression, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (LocalizedProperty.get_LocaleValue))), (Expression) Expression.Field((Expression) Expression.Constant((object) cDisplayClass50, typeof (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>)), FieldInfo.GetFieldFromHandle(__fieldref (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>.propertyValue), __typeref (LocalizedEntityResolver.\u003C\u003Ec__DisplayClass5_0<TEntity>))))), parameterExpression)).FirstOrDefault<LocalizedProperty>();
    }

    public int? GetEntityIdByLocalizedPropertyValue<TEntity>(
      Expression<Func<TEntity, string>> keySelector,
      string propertyValue,
      int languageId)
      where TEntity : BaseEntity
    {
      PropertyInfo propertyInfo;
      keySelector.CheckPropertySelector<TEntity, string>(out propertyInfo);
      LocalizedEntityResolver.CacheKey key = new LocalizedEntityResolver.CacheKey()
      {
        LanguageId = languageId,
        LocaleKey = propertyInfo.Name,
        LocaleKeyGroup = typeof (TEntity).Name,
        LocaleValue = propertyValue
      };
      int? localizedPropertyValue;
      if (this._cachedEntityId.TryGetValue(key, out localizedPropertyValue))
        return localizedPropertyValue;
      LocalizedProperty localizedProperty = this.GetLocalizedProperty<TEntity>(keySelector, propertyValue, languageId);
      if (localizedProperty != null)
        return new int?(localizedProperty.EntityId);
      TEntity entity = Queryable.FirstOrDefault<TEntity>(DynamicQueryableExtensions.Where<TEntity>(this._nopEngine.Resolve<IRepository<TEntity>>().Table, propertyInfo.Name + " = @0", new object[1]
      {
        (object) propertyValue
      }));
      return this._cachedEntityId[key] = entity?.Id;
    }

    private struct CacheKey
    {
      public string LocaleKeyGroup { get; set; }

      public string LocaleKey { get; set; }

      public int LanguageId { get; set; }

      public string LocaleValue { get; set; }
    }
  }
}
