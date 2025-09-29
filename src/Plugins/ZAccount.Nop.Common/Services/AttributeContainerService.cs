// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Services.AttributeContainerService
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Data;
using Nop.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using ZAccount.Nop.Common.Domain;

#nullable disable
namespace ZAccount.Nop.Common.Services
{
  public class AttributeContainerService : IAttributeContainerService
  {
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;

    public AttributeContainerService(
      IGenericAttributeService genericAttributeService,
      IRepository<GenericAttribute> genericAttributeRepository)
    {
      this._genericAttributeService = genericAttributeService;
      this._genericAttributeRepository = genericAttributeRepository;
    }

    public IList<TContainer> GetAll<TContainer>(int storeId) where TContainer : IAttributeContainer, new()
    {
      new TContainer();
      return (IList<TContainer>) null;
    }

    public void LoadAttributes(
      IAttributeContainer container,
      int storeId,
      bool fallbackToDefaultStore = true)
    {
      if (container == null)
        throw new ArgumentNullException(nameof (container));
      IEnumerable<GenericAttribute> attributes = (attributes = (IEnumerable<GenericAttribute>) this._genericAttributeService.GetAttributesForEntity(container.EntityId, container.Metadata.KeyGroup)) != null ? attributes.Join<GenericAttribute, string, string, GenericAttribute>((IEnumerable<string>) container.Metadata.Keys, (Func<GenericAttribute, string>) (att => att.Key.ToLowerInvariant()), (Func<string, string>) (key => key.ToLowerInvariant()), (Func<GenericAttribute, string, GenericAttribute>) ((att, key) => att)).Where<GenericAttribute>((Func<GenericAttribute, bool>) (ga => ga.StoreId == storeId || ga.StoreId == 0)) : Enumerable.Empty<GenericAttribute>();
      attributes = attributes.GroupBy<GenericAttribute, string, GenericAttribute>((Func<GenericAttribute, string>) (att => att.Key.ToLower()), (Func<string, IEnumerable<GenericAttribute>, GenericAttribute>) ((key, attribs) => attributes.OrderByDescending<GenericAttribute, int>((Func<GenericAttribute, int>) (ga => ga.StoreId)).FirstOrDefault<GenericAttribute>()));
      attributes.ToList<GenericAttribute>().ForEach((Action<GenericAttribute>) (ga => container.Attributes[ga.Key] = ga));
      ((IEnumerable<string>) container.Metadata.Keys).Except<string>((IEnumerable<string>) container.Attributes.Keys).Select<string, GenericAttribute>((Func<string, GenericAttribute>) (key => new GenericAttribute()
      {
        EntityId = container.EntityId,
        Key = key,
        KeyGroup = container.Metadata.KeyGroup,
        Value = (string) null,
        StoreId = storeId
      })).ToList<GenericAttribute>().ForEach((Action<GenericAttribute>) (ga => container.Attributes[ga.Key] = ga));
    }

    public void SaveAttribute(IAttributeContainer container, int storeId)
    {
      List<GenericAttribute> list1 = container.Attributes.Join<KeyValuePair<string, GenericAttribute>, string, string, GenericAttribute>((IEnumerable<string>) container.Metadata.Keys, (Func<KeyValuePair<string, GenericAttribute>, string>) (att => att.Key.ToLowerInvariant()), (Func<string, string>) (key => key.ToLowerInvariant()), (Func<KeyValuePair<string, GenericAttribute>, string, GenericAttribute>) ((att, key) => att.Value)).ToList<GenericAttribute>();
      List<GenericAttribute> list2 = list1.Where<GenericAttribute>((Func<GenericAttribute, bool>) (att => string.IsNullOrWhiteSpace(att.Value) && ((BaseEntity) att).Id > 0 && att.StoreId == storeId)).ToList<GenericAttribute>();
      if (list2.Any<GenericAttribute>())
        this._genericAttributeService.DeleteAttributes((IList<GenericAttribute>) list2);
      List<GenericAttribute> list3 = list1.Where<GenericAttribute>((Func<GenericAttribute, bool>) (att => ((BaseEntity) att).Id == 0 && !string.IsNullOrWhiteSpace(att.Value))).ToList<GenericAttribute>();
      if (list3.Any<GenericAttribute>())
        list3.ForEach(new Action<GenericAttribute>(this._genericAttributeService.InsertAttribute));
      List<GenericAttribute> list4 = list1.Except<GenericAttribute>((IEnumerable<GenericAttribute>) list2).Except<GenericAttribute>((IEnumerable<GenericAttribute>) list3).ToList<GenericAttribute>();
      if (!list4.Any<GenericAttribute>())
        return;
      list4.ForEach(new Action<GenericAttribute>(this._genericAttributeService.UpdateAttribute));
    }

    public void DeleteAttributes(IAttributeContainer container, int storeId)
    {
      if (container == null)
        throw new ArgumentNullException(nameof (container));
      this._genericAttributeService.DeleteAttributes((IList<GenericAttribute>) container.Attributes.Where<KeyValuePair<string, GenericAttribute>>((Func<KeyValuePair<string, GenericAttribute>, bool>) (att => ((BaseEntity) att.Value).Id > 0 && att.Value.StoreId == storeId)).Join<KeyValuePair<string, GenericAttribute>, string, string, GenericAttribute>((IEnumerable<string>) container.Metadata.Keys, (Func<KeyValuePair<string, GenericAttribute>, string>) (att => att.Key.ToLowerInvariant()), (Func<string, string>) (key => key.ToLowerInvariant()), (Func<KeyValuePair<string, GenericAttribute>, string, GenericAttribute>) ((att, key) => att.Value)).ToList<GenericAttribute>());
    }
  }
}
