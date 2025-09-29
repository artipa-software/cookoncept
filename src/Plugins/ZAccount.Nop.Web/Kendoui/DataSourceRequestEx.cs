// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Kendoui.DataSourceRequestEx
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Newtonsoft.Json;
using Nop.Web.Framework.Kendoui;

#nullable disable
namespace ZAccount.Nop.Web.Kendoui
{
  public class DataSourceRequestEx : DataSourceRequest
  {
    public ZAccount.Nop.Web.Kendoui.Sort[] Sort { get; set; }

    public Filter Filter
    {
      get
      {
        return this.FilterJson == null ? (Filter) null : JsonConvert.DeserializeObject<Filter>(this.FilterJson);
      }
    }

    public string FilterJson { get; set; }
  }
}
