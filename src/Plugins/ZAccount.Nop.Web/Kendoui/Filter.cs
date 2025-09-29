// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Kendoui.Filter
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace ZAccount.Nop.Web.Kendoui
{
  public class Filter
  {
    private static readonly IDictionary<string, string> operators = (IDictionary<string, string>) new Dictionary<string, string>()
    {
      {
        "eq",
        "="
      },
      {
        "neq",
        "!="
      },
      {
        "lt",
        "<"
      },
      {
        "lte",
        "<="
      },
      {
        "gt",
        ">"
      },
      {
        "gte",
        ">="
      },
      {
        "startswith",
        "StartsWith"
      },
      {
        "endswith",
        "EndsWith"
      },
      {
        "contains",
        "Contains"
      },
      {
        "doesnotcontain",
        "DoesNotContain"
      }
    };

    public string Field { get; set; }

    public string Operator { get; set; }

    public object Value { get; set; }

    public string Logic { get; set; }

    public IEnumerable<Filter> Filters { get; set; }

    public IList<Filter> All()
    {
      List<Filter> filters = new List<Filter>();
      this.Collect((IList<Filter>) filters);
      return (IList<Filter>) filters;
    }

    private void Collect(IList<Filter> filters)
    {
      if (this.Filters != null && this.Filters.Any<Filter>())
      {
        foreach (Filter filter in this.Filters)
          filters.Add(filter);
      }
      else
        filters.Add(this);
    }

    public string ToExpression(IList<Filter> filters)
    {
      if (this.Filters != null && this.Filters.Any<Filter>())
        return "(" + string.Join(" " + this.Logic + " ", this.Filters.Select<Filter, string>((Func<Filter, string>) (filter => filter.ToExpression(filters))).ToArray<string>()) + ")";
      int num = filters.IndexOf(this);
      string str1 = Filter.operators[this.Operator];
      switch (str1)
      {
        case "Contains":
          return string.Format("{0}.IndexOf(@{1}) >= 0", (object) this.Field, (object) num);
        case "DoesNotContain":
          return string.Format("{0}.IndexOf(@{1}) < 0", (object) this.Field, (object) num);
        case "=":
          string str2 = this.Value as string;
          break;
      }
      return str1 == "StartsWith" || str1 == "EndsWith" || str1 == "Equals" ? string.Format("{0}.{1}(@{2})", (object) this.Field, (object) str1, (object) num) : string.Format("{0} {1} @{2}", (object) this.Field, (object) str1, (object) num);
    }

    public string ToSqlExpression(IList<Filter> filters)
    {
      if (this.Filters != null && this.Filters.Any<Filter>())
        return "(" + string.Join(" " + this.Logic + " ", this.Filters.Select<Filter, string>((Func<Filter, string>) (filter => filter.ToSqlExpression(filters)))) + ")";
      int num = filters.IndexOf(this);
      string str = Filter.operators[this.Operator];
      switch (str)
      {
        case "Contains":
          return string.Format("{0} LIKE '%'+@{1}+'%'", (object) this.Field, (object) num);
        case "DoesNotContain":
          return string.Format("{0} NOT LIKE '%'+@{1}+'%'", (object) this.Field, (object) num);
        case "StartsWith":
          return string.Format("{0} LIKE @{1}+'%'", (object) this.Field, (object) num);
        case "EndsWith":
          return string.Format("{0} LIKE '%'+@{1}", (object) this.Field, (object) num);
        default:
          return string.Format("{0} {1} @{2}", (object) this.Field, (object) str, (object) num);
      }
    }
  }
}
