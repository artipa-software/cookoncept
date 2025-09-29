// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Extensions.ObjectExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

#nullable disable
namespace ZAccount.Nop.Common.Extensions
{
  public static class ObjectExtensions
  {
    private static Lazy<MethodInfo> _lazyMemberwiseCloneInfo = new Lazy<MethodInfo>((Func<MethodInfo>) (() => typeof (object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic)));

    public static T ShallowCopy<T>(this T instance) where T : class
    {
      return ObjectExtensions._lazyMemberwiseCloneInfo.Value.Invoke((object) instance, (object[]) null) as T;
    }

    public static string XmlSerialize<T>(this T instance) where T : class
    {
      using (StringWriter stringWriter = new StringWriter())
      {
        new XmlSerializer(typeof (T)).Serialize((TextWriter) stringWriter, (object) instance);
        return stringWriter.ToString();
      }
    }

    public static T XmlDeserialize<T>(this string serialized)
    {
      using (StringReader stringReader = new StringReader(serialized))
        return (T) new XmlSerializer(typeof (T)).Deserialize((TextReader) stringReader);
    }

    public static ExpandoObject ToExpandoObject(this object obj)
    {
      if (obj == null)
        throw new ArgumentNullException(nameof (obj));
      if (obj is ExpandoObject)
        return obj as ExpandoObject;
      IDictionary<string, object> expandoObject = (IDictionary<string, object>) new ExpandoObject();
      foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(obj.GetType()))
        expandoObject[property.Name] = property.GetValue(obj);
      return (ExpandoObject) expandoObject;
    }
  }
}
