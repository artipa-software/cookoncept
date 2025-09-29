// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Extensions.GenericAttributeExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace ZAccount.Nop.Common.Extensions
{
  public static class GenericAttributeExtensions
  {
    public static TVal GetValue<TVal>(this GenericAttribute genericAttribute)
    {
      return genericAttribute == null ? default (TVal) : CommonHelper.To<TVal>((object) genericAttribute.Value);
    }

    public static GenericAttribute GetGenericAttribute<TEntity, TValue>(
      this IGenericAttributeService genericAttributeService,
      TEntity entity,
      string key = null,
      int storeId = 0)
      where TEntity : BaseEntity
    {
      if ((object) entity == null)
        throw new ArgumentNullException(nameof (entity));
      return genericAttributeService.GetGenericAttribute(entity.Id, GenericAttributeExtensions.GetKeyGroup<TEntity>(), key ?? typeof (TValue).Name, storeId);
    }

    public static GenericAttribute GetGenericAttribute(
      this IGenericAttributeService genericAttributeService,
      int entityId,
      string keyGroup,
      string key,
      int storeId = 0)
    {
      IEnumerable<GenericAttribute> attributesForEntity;
      return ((IList<GenericAttribute>) (attributesForEntity = (IEnumerable<GenericAttribute>) genericAttributeService.GetAttributesForEntity(entityId, keyGroup)) != null ? attributesForEntity : Enumerable.Empty<GenericAttribute>()).Where<GenericAttribute>((Func<GenericAttribute, bool>) (ga =>
      {
        if (!ga.Key.Equals(key, StringComparison.InvariantCultureIgnoreCase))
          return false;
        return ga.StoreId == storeId || ga.StoreId == 0;
      })).OrderByDescending<GenericAttribute, int>((Func<GenericAttribute, int>) (ga => ga.StoreId)).FirstOrDefault<GenericAttribute>();
    }

    public static string GetKeyGroup<TEntityType>() where TEntityType : BaseEntity
    {
      return GenericAttributeExtensions.GetKeyGroup(typeof (TEntityType));
    }

    public static string GetKeyGroup(Type entityType) => entityType.Name;

    public static TValue GetGenericAttributeValue<TEntity, TValue>(
      this IGenericAttributeService genericAttributeService,
      TEntity entity,
      string key,
      int storeId = 0)
      where TEntity : BaseEntity
    {
      if (genericAttributeService == null)
        throw new ArgumentNullException(nameof (genericAttributeService));
      if ((object) entity == null)
        throw new ArgumentNullException(nameof (entity));
      return genericAttributeService.GetGenericAttributeValue<TEntity, TValue>(entity.Id, key, storeId);
    }

    public static TValue GetGenericAttributeValue<TEntity, TValue>(
      this IGenericAttributeService genericAttributeService,
      int entityId,
      string key,
      int storeId = 0)
      where TEntity : BaseEntity
    {
      string keyGroup = GenericAttributeExtensions.GetKeyGroup<TEntity>();
      return genericAttributeService.GetGenericAttribute(entityId, keyGroup, key, storeId).GetValue<TValue>();
    }

    public static void SetGenericAttributeValue<TEntity, TValue>(
      this IGenericAttributeService genericAttributeService,
      TEntity entity,
      TValue value,
      int storeId = 0)
      where TEntity : BaseEntity
    {
      if (genericAttributeService == null)
        throw new ArgumentNullException(nameof (genericAttributeService));
      genericAttributeService.SaveAttribute<TValue>((BaseEntity) entity, typeof (TValue).Name, value, storeId);
    }

    public static void DeleteAllGenericAttributes<TEntity>(
      this IGenericAttributeService genericAttributeService,
      TEntity entity,
      int storeId = 0)
      where TEntity : BaseEntity
    {
      if ((object) entity == null)
        throw new ArgumentNullException(nameof (entity));
      IList<GenericAttribute> attributesForEntity = genericAttributeService.GetAttributesForEntity(entity.Id, GenericAttributeExtensions.GetKeyGroup<TEntity>());
      genericAttributeService.DeleteAttributes(attributesForEntity);
    }
  }
}
