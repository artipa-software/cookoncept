// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Extensions.DateTimeExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using System;
using System.Globalization;

#nullable disable
namespace ZAccount.Nop.Common.Extensions
{
  public static class DateTimeExtensions
  {
    public static string ToIso8601WithoutSeconds(this DateTime dateTime)
    {
      return dateTime.Kind != DateTimeKind.Utc ? dateTime.ToString("yyyy-MM-ddTHH:mmzzz", (IFormatProvider) CultureInfo.InvariantCulture) : dateTime.ToString("yyyy-MM-ddTHH:mmZ", (IFormatProvider) CultureInfo.InvariantCulture);
    }
  }
}
