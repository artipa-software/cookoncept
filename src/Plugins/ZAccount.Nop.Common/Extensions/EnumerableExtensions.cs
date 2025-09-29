// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Extensions.EnumerableExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace ZAccount.Nop.Common.Extensions
{
  public static class EnumerableExtensions
  {
    public static IEnumerable<T> DistinctBy<T, TKey>(
      this IEnumerable<T> source,
      Func<T, TKey> keySelector)
    {
      return source.GroupBy<T, TKey>(keySelector).Select<IGrouping<TKey, T>, T>((Func<IGrouping<TKey, T>, T>) (group => group.First<T>()));
    }

    public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> source, int batchSize)
    {
      List<T> objList = new List<T>(batchSize);
      foreach (T obj in source)
      {
        objList.Add(obj);
        if (objList.Count == batchSize)
        {
          yield return (IEnumerable<T>) objList;
          objList = new List<T>(batchSize);
        }
      }
      if (objList.Count > 0)
        yield return (IEnumerable<T>) objList;
    }
  }
}
