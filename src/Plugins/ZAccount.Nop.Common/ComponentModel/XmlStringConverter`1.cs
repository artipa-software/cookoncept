// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.ComponentModel.XmlStringConverter`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Serialization;

#nullable disable
namespace ZAccount.Nop.Common.ComponentModel
{
  public class XmlStringConverter<TSource> : TypeConverter where TSource : class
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
      if (!(value is string s))
        return base.ConvertFrom(context, culture, value);
      TSource source = default (TSource);
      if (!string.IsNullOrWhiteSpace(s))
      {
        try
        {
          using (StringReader stringReader = new StringReader(s))
            source = (TSource) new XmlSerializer(typeof (TSource)).Deserialize((TextReader) stringReader);
        }
        catch
        {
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
      StringBuilder sb = new StringBuilder();
      using (StringWriter stringWriter = new StringWriter(sb))
      {
        new XmlSerializer(typeof (TSource)).Serialize((TextWriter) stringWriter, value);
        return (object) sb.ToString();
      }
    }
  }
}
