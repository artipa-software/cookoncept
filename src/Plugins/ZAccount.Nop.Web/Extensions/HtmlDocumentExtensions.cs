// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Extensions.HtmlDocumentExtensions
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using HtmlAgilityPack;

#nullable disable
namespace ZAccount.Nop.Web.Extensions
{
  public static class HtmlDocumentExtensions
  {
    public static void AppendHeadScriptLink(this HtmlDocument doc, string scriptPath)
    {
      HtmlNode htmlNode1 = doc.DocumentNode.SelectSingleNode("//head");
      HtmlNode node = HtmlNode.CreateNode("<script></script>");
      node.SetAttributeValue("src", scriptPath);
      node.SetAttributeValue("type", "text/javascript");
      HtmlNode htmlNode2 = node;
      htmlNode1.AppendChild(htmlNode2);
    }

    public static void AppendFootScriptLink(this HtmlDocument doc, string scriptPath)
    {
      HtmlNode htmlNode1 = doc.DocumentNode.SelectSingleNode("//body");
      HtmlNode node = HtmlNode.CreateNode("<script></script>");
      node.SetAttributeValue("src", scriptPath);
      node.SetAttributeValue("type", "text/javascript");
      HtmlNode htmlNode2 = node;
      htmlNode1.AppendChild(htmlNode2);
    }

    public static void AppendFootHtml(this HtmlDocument doc, string html)
    {
      doc.DocumentNode.SelectSingleNode("//body").AppendChild(HtmlNode.CreateNode(html));
    }

    public static void AppendHeadCssLink(this HtmlDocument doc, string stylePath)
    {
      HtmlNode htmlNode1 = doc.DocumentNode.SelectSingleNode("//head");
      HtmlNode element = doc.CreateElement("link");
      element.SetAttributeValue("href", stylePath);
      element.SetAttributeValue("rel", "stylesheet");
      element.SetAttributeValue("type", "text/css");
      HtmlNode htmlNode2 = element;
      htmlNode1.AppendChild(htmlNode2);
    }
  }
}
