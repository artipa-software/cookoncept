// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Kendoui.Sort
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

#nullable disable
namespace ZAccount.Nop.Web.Kendoui
{
  public class Sort
  {
    public string Field { get; set; }

    public string Dir { get; set; }

    public string ToExpression() => this.Field + " " + this.Dir;
  }
}
