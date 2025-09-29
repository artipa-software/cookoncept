// Decompiled with JetBrains decompiler
// Type: Nop.Web.Framework.Kendoui.DataSourceRequest
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

#nullable disable
namespace Nop.Web.Framework.Kendoui
{
  public class DataSourceRequest
  {
    public DataSourceRequest()
    {
      this.Page = 1;
      this.PageSize = 10;
    }

    public int Page { get; set; }

    public int PageSize { get; set; }
  }
}
