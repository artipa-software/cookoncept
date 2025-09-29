// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Kendoui.QueryableExtensions
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;

#nullable disable
namespace ZAccount.Nop.Web.Kendoui
{
  public static class QueryableExtensions
  {
    public static IQueryable<T> Filter<T>(this IQueryable<T> queryable, ZAccount.Nop.Web.Kendoui.Filter filter)
    {
      if (filter != null && filter.Logic != null)
      {
        IList<ZAccount.Nop.Web.Kendoui.Filter> filterList = filter.All();
        object[] array = filterList.Select<ZAccount.Nop.Web.Kendoui.Filter, object>((Func<ZAccount.Nop.Web.Kendoui.Filter, object>) (f => f.Value)).ToArray<object>();
        string expression = filter.ToExpression(filterList);
        queryable = DynamicQueryableExtensions.Where<T>(queryable, expression, array);
      }
      return queryable;
    }

    public static IQueryable<T> Sort<T>(this IQueryable<T> queryable, IEnumerable<ZAccount.Nop.Web.Kendoui.Sort> sort)
    {
      if (sort == null || !sort.Any<ZAccount.Nop.Web.Kendoui.Sort>())
        return queryable;
      string str = string.Join(",", sort.Select<ZAccount.Nop.Web.Kendoui.Sort, string>((Func<ZAccount.Nop.Web.Kendoui.Sort, string>) (s => s.ToExpression())));
      return (IQueryable<T>) DynamicQueryableExtensions.OrderBy<T>(queryable, str, Array.Empty<object>());
    }
  }
}
