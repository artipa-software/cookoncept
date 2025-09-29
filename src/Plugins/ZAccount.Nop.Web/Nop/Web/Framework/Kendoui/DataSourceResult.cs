// Decompiled with JetBrains decompiler
// Type: Nop.Web.Framework.Kendoui.DataSourceResult
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using System.Collections;

#nullable disable
namespace Nop.Web.Framework.Kendoui
{
  public class DataSourceResult
  {
    public object ExtraData { get; set; }

    public IEnumerable Data { get; set; }

    public object Errors { get; set; }

    public int Total { get; set; }
  }
}
