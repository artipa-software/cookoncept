// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.ComponentModel.JsonStringConverter`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.ComponentModel;
using System.Globalization;

#nullable disable
namespace ZAccount.Nop.Common.ComponentModel
{
  public class JsonStringConverter<TSource> : TypeConverter where TSource : class
  {
    public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
    {
      return sourceType == typeof (string) || base.CanConvertFrom(context, sourceType);
    }

    public override object ConvertFrom(
      ITypeDescriptorContext context,
      CultureInfo culture,
      object value)
    {
      if (!(value is string str))
        return base.ConvertFrom(context, culture, value);
      TSource source = default (TSource);
      if (!string.IsNullOrWhiteSpace(str))
      {
        try
        {
          source = JsonConvert.DeserializeObject<TSource>(str);
        }
        catch (JsonSerializationException ex)
        {
          try
          {
            source = JsonConvert.DeserializeObject<TSource>(str, new JsonSerializerSettings()
            {
              ContractResolver = (IContractResolver) new JsonStringConverter<TSource>.CustomContractResolver<TSource>()
            });
          }
          catch
          {
          }
        }
      }
      return (object) source;
    }

    public override object ConvertTo(
      ITypeDescriptorContext context,
      CultureInfo culture,
      object value,
      Type destinationType)
    {
      if (!(destinationType == typeof (string)))
        return base.ConvertTo(context, culture, value, destinationType);
      if ((object) (value as TSource) == null)
        return (object) string.Empty;
      return (object) JsonConvert.SerializeObject(value, new JsonSerializerSettings()
      {
        ContractResolver = (IContractResolver) new JsonStringConverter<TSource>.CustomContractResolver<TSource>()
      });
    }

    private class CustomContractResolver<T> : DefaultContractResolver
    {
      protected virtual JsonContract CreateContract(Type objectType)
      {
        return typeof (T).IsAssignableFrom(objectType) && !typeof (T).IsArray && typeof (T).GetInterface("IEnumerable") == (Type) null ? (JsonContract) this.CreateObjectContract(objectType) : base.CreateContract(objectType);
      }
    }
  }
}
