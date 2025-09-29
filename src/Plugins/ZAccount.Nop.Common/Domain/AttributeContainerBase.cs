// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Domain.AttributeContainerBase
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Common;
using System.Collections.Generic;

#nullable disable
namespace ZAccount.Nop.Common.Domain
{
  public abstract class AttributeContainerBase : IAttributeContainer
  {
    public AttributeContainerBase(IAttributeMetadata attributeMetadata)
    {
      this.Metadata = attributeMetadata;
    }

    public IAttributeMetadata Metadata { get; }

    public IDictionary<string, GenericAttribute> Attributes
    {
      get => (IDictionary<string, GenericAttribute>) new Dictionary<string, GenericAttribute>();
    }

    public int EntityId { get; set; }

    public int StoreId { get; set; }

    protected TVal GetAttributeValue<TVal>(string key)
    {
      GenericAttribute genericAttribute;
      return this.Attributes.TryGetValue(key, out genericAttribute) ? CommonHelper.To<TVal>((object) genericAttribute.Value) : default (TVal);
    }

    protected void SetAttributeValue<TVal>(string key, TVal value)
    {
      string str = value.ToString();
      GenericAttribute attribute = this.Attributes[key];
      if (attribute.StoreId == 0 && this.StoreId > 0 && attribute.Value != str)
        this.Attributes[key] = new GenericAttribute()
        {
          EntityId = attribute.EntityId,
          KeyGroup = attribute.KeyGroup,
          Key = attribute.Key,
          StoreId = this.StoreId
        };
      this.Attributes[key].Value = str;
    }
  }
}
