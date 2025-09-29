// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Web.Extensions.AdminHtmlDocumentExtensions
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

#nullable disable
namespace ZAccount.Nop.Web.Extensions
{
  public static class AdminHtmlDocumentExtensions
  {
    public static HtmlNode InsertPanel(
      this HtmlDocument htmlDocument,
      string panelDisplayName,
      string placeAfterXpath)
    {
      HtmlNode htmlNode = htmlDocument.DocumentNode.SelectSingleNode(placeAfterXpath);
      HtmlNode node = HtmlNode.CreateNode("<div class=\"panel panel-default\"><div class=\"panel-heading\">" + panelDisplayName + "</div><div class=\"panel-body\"></div></div>");
      return htmlNode.ParentNode.InsertAfter(node, htmlNode).SelectSingleNode("//div[contains(@class, 'panel-body')]");
    }

    public static HtmlNode AppendField(
      this HtmlNode panel,
      AdminHtmlDocumentExtensions.FieldInfoHtml newFieldInfo)
    {
      HtmlNode node = HtmlNode.CreateNode("\n<div class=\"form-group\">\n    <div class=\"col-md-3\">\n        <div class=\"label-wrapper\"><label class=\"control-label\" for=\"" + newFieldInfo.Id + "\">" + newFieldInfo.Label + "</label><div title=\"" + newFieldInfo.Hint + "\" data-toggle=\"tooltip\" class=\"ico-help\"><i class=\"fa fa-question-circle\"></i></div></div>\n    </div>\n    <div class=\"col-md-9\">\n        " + newFieldInfo.HtmlControl + "\n    </div>\n</div>\n");
      return panel.AppendChild(node);
    }

    public static HtmlNode AppendParrentField(
      this HtmlNode panel,
      AdminHtmlDocumentExtensions.FieldInfoValue<bool> newFieldInfo)
    {
      string str1 = "parentSetting" + Guid.NewGuid().ToString("N");
      string str2 = newFieldInfo.Id.Replace("_", ".");
      string str3 = "nestedSetting" + Guid.NewGuid().ToString("N");
      HtmlNode node1 = HtmlNode.CreateNode("\n<div class=\"form-group parent-setting parent-setting-advanced opened\" id=\"" + str1 + "\">\n    <div class=\"col-md-3\">\n        <div class=\"label-wrapper\"><label class=\"control-label\" for=\"" + newFieldInfo.Id + "\">" + newFieldInfo.Label + "</label><div title=\"" + newFieldInfo.Hint + "\" data-toggle=\"tooltip\" class=\"ico-help\"><i class=\"fa fa-question-circle\"></i></div></div>\n    </div>\n    <div class=\"col-md-9\">\n        <input" + (newFieldInfo.Value ? " checked=\"checked\"" : string.Empty) + " class=\"check-box\" id=\"" + newFieldInfo.Id + "\" name=\"" + str2 + "\" type=\"checkbox\" value=\"true\">\n    </div>\n</div>");
      panel.AppendChild(node1);
      HtmlNode node2 = HtmlNode.CreateNode("\n<div class=\"nested-setting\" id=\"" + str3 + "\">\n    <script>\n        $(document).ready(function () { \n            function toggleFields() {\n                if ($('#" + newFieldInfo.Id + "').is(':checked')) {\n                    $(\"#" + str3 + " .nested-group\").show();\n                }\n                else {\n                    $(\"#" + str3 + " .nested-group\").hide();\n                }\n            }\n\n            initNestedSetting('" + str2 + "', '" + str1 + "', '" + str3 + "');\n            toggleFields();\n            $('#" + newFieldInfo.Id + "').click(toggleFields);\n        });\n    </script>\n</div>");
      return panel.AppendChild(node2);
    }

    public static HtmlNode AppendNestedField(
      this HtmlNode parentNode,
      AdminHtmlDocumentExtensions.FieldInfoHtml fieldInfo)
    {
      fieldInfo.Id.Replace("_", ".");
      HtmlNode node = HtmlNode.CreateNode("\n<div class=\"form-group advanced-setting nested-group\" id=\"pnl" + fieldInfo.Id + "\" style=\"display: block;\">\n    <div class=\"col-md-3\">\n        <div class=\"label-wrapper\">\n            <label class=\"control-label\" for=\"" + fieldInfo.Id + "\">" + fieldInfo.Label + "</label><div title=\"" + fieldInfo.Hint + "\" data-toggle=\"tooltip\" class=\"ico-help\"><i class=\"fa fa-question-circle\"></i></div>\n        </div>\n    </div>\n    <div class=\"col-md-9\">\n        " + fieldInfo.HtmlControl + "\n    </div>\n</div>");
      return parentNode.SelectSingleNode("//div[contains(@class, 'nested-setting')]").AppendChild(node);
    }

    public static HtmlNode AppendDropDownMenu(
      this HtmlNode parent,
      AdminHtmlDocumentExtensions.FieldInfoValue<List<SelectListItem>> fieldInfo,
      string additionalAttributes = null,
      Func<SelectListItem, string> additionalItemAttributesFunc = null)
    {
      HtmlNode dropDownMenu = AdminHtmlDocumentExtensions.CreateDropDownMenu(fieldInfo, additionalAttributes, additionalItemAttributesFunc);
      return parent.AppendChild(dropDownMenu);
    }

    public static HtmlNode CreateDropDownMenu(
      AdminHtmlDocumentExtensions.FieldInfoValue<List<SelectListItem>> fieldInfo,
      string additionalAttributes = null,
      Func<SelectListItem, string> additionalItemAttributesFunc = null)
    {
      HtmlNode selectionElement = HtmlNode.CreateNode("<select id=\"" + fieldInfo.Id + "\" name=\"" + fieldInfo.Id + "\" class=\"form-control\" " + additionalAttributes + "\"></select>");
      fieldInfo.Value.ForEach((Action<SelectListItem>) (item => selectionElement.AppendChild(HtmlNode.CreateNode("<option value=\"" + item.Value + "\" " + (item.Selected ? "selected " : string.Empty) + (additionalItemAttributesFunc != null ? additionalItemAttributesFunc(item) : string.Empty) + ">" + item.Text + "</option>"))));
      return selectionElement;
    }

    public static HtmlNode AppendNumberFieldWithUnits(
      this HtmlNode panel,
      AdminHtmlDocumentExtensions.FieldInfoValue<Decimal> fieldInfo,
      string units,
      int decimals = 4,
      long? min = null,
      long? max = null)
    {
      object[] objArray = new object[11]
      {
        (object) fieldInfo.Label,
        (object) fieldInfo.Label,
        (object) fieldInfo.Id,
        (object) fieldInfo.Id,
        (object) fieldInfo.Value,
        (object) fieldInfo.Id,
        null,
        null,
        null,
        null,
        null
      };
      long num;
      string str1;
      if (!min.HasValue)
      {
        str1 = "-79228162514264337593543950335";
      }
      else
      {
        num = min.Value;
        str1 = num.ToString();
      }
      objArray[6] = (object) str1;
      string str2;
      if (!max.HasValue)
      {
        str2 = "79228162514264337593543950335";
      }
      else
      {
        num = max.Value;
        str2 = num.ToString();
      }
      objArray[7] = (object) str2;
      objArray[8] = (object) decimals;
      objArray[9] = (object) units;
      objArray[10] = (object) fieldInfo.Id;
      string str3 = string.Format("\n<input type=\"text\" data-val=\"true\" data-val-number=\"The field {0} must be a number.\" data-val-required=\"The {1} field is required.\" id=\"{2}\" name=\"{3}\" value=\"{4}\" class=\"form-control valid\">\n<script>\n    $(document).ready(function() {{\n        $(\"#{5}\").TouchSpin({{\n            min:{6},\n            max:{7},\n            decimals: {8},\n            forcestepdivisibility: \"none\",\n            verticalbuttons: true,\n            verticalupclass: \"glyphicon glyphicon-chevron-up\",\n            verticaldownclass: \"glyphicon glyphicon-chevron-down\",\n            buttondown_class: \"btn\",\n            buttonup_class: \"btn\",\n            postfix: \"{9}\"\n        }});\n    }});\n</script>\n<span class=\"field-validation-valid\" data-valmsg-for=\"{10}\" data-valmsg-replace=\"true\"></span>\n", objArray);
      HtmlNode panel1 = panel;
      AdminHtmlDocumentExtensions.FieldInfoHtml newFieldInfo = new AdminHtmlDocumentExtensions.FieldInfoHtml();
      newFieldInfo.Id = fieldInfo.Id;
      newFieldInfo.Hint = fieldInfo.Hint;
      newFieldInfo.Label = fieldInfo.Label;
      newFieldInfo.HtmlControl = str3;
      return panel1.AppendField(newFieldInfo);
    }

    public static HtmlNode AppendDateField(
      this HtmlNode panel,
      AdminHtmlDocumentExtensions.FieldInfoValue<DateTime> fieldInfo,
      int? minDate = null,
      int? maxDate = null,
      string langCode = null,
      string dateFormat = null)
    {
      string[] strArray = new string[21];
      strArray[0] = "\n            <input type=\"text\" data-val=\"true\" data-val-required=\"The ";
      strArray[1] = fieldInfo.Label;
      strArray[2] = " field is required.\" id=\"";
      strArray[3] = fieldInfo.Id;
      strArray[4] = "\" name=\"";
      strArray[5] = fieldInfo.Id;
      strArray[6] = "\" value=\"";
      DateTime date = fieldInfo.Value;
      date = date.Date;
      strArray[7] = date.ToString("d");
      strArray[8] = "\" class=\"form-control valid\">\n            <script>\n                $(document).ready(function() {\n                    $(\"#";
      strArray[9] = fieldInfo.Id;
      strArray[10] = "\").datepicker($.extend({}, $.datepicker.regional[\"";
      strArray[11] = langCode;
      strArray[12] = "\"], {\n                        dateFormat: ";
      strArray[13] = dateFormat != null ? string.Format("\"{0}\"", (object) maxDate) : "$.datepicker.regional[\"\"].dateFormat";
      strArray[14] = ",\n                        ";
      strArray[15] = minDate.HasValue ? string.Format("minDate: {0}, ", (object) minDate) : string.Empty;
      strArray[16] = "\n                        ";
      strArray[17] = maxDate.HasValue ? string.Format("maxDate: {0}, ", (object) maxDate) : string.Empty;
      strArray[18] = "                        \n                        beforeShow: function(input, inst) {\n                            setTimeout(function(){\n                                $('.ui-datepicker').css('z-index', 99999999999999);\n                            }, 0);\n                        }\n                    }));\n                });\n            </script>\n            <span class=\"field-validation-valid\" data-valmsg-for=\"";
      strArray[19] = fieldInfo.Id;
      strArray[20] = "\" data-valmsg-replace=\"true\"></span>\n            ";
      string str = string.Concat(strArray);
      HtmlNode panel1 = panel;
      AdminHtmlDocumentExtensions.FieldInfoHtml newFieldInfo = new AdminHtmlDocumentExtensions.FieldInfoHtml();
      newFieldInfo.Id = fieldInfo.Id;
      newFieldInfo.Hint = fieldInfo.Hint;
      newFieldInfo.Label = fieldInfo.Label;
      newFieldInfo.HtmlControl = str;
      return panel1.AppendField(newFieldInfo);
    }

    public static void AppendScript(this HtmlNode parent, string script)
    {
      HtmlNode node = HtmlNode.CreateNode("<script>" + script + "</script>");
      parent.AppendChild(node);
    }

    public static void InsertField(
      this HtmlDocument htmlDocument,
      string templateFieldId,
      string placeAfterFieldId,
      AdminHtmlDocumentExtensions.FieldInfoValue<string> newField)
    {
      HtmlNode node1 = htmlDocument.DocumentNode.SelectSingleNode("//label[@for='" + placeAfterFieldId + "']/ancestor::div[contains(@class, 'panel-body')][1]");
      HtmlNode node2 = HtmlNode.CreateNode(node1.GetFormGroup(templateFieldId).OuterHtml.Replace(templateFieldId, newField.Id));
      HtmlNode htmlNode1 = node2.SelectSingleNode("//input");
      if (htmlNode1 != null)
      {
        htmlNode1.SetAttributeValue("value", AdminHtmlDocumentExtensions.GetEmptyWhenNull(newField.Value));
      }
      else
      {
        HtmlNode htmlNode2;
        if ((htmlNode2 = node2.SelectSingleNode("//div[contains(@class, 'form-text-row')]")) != null)
          htmlNode2.InnerHtml = AdminHtmlDocumentExtensions.GetEmptyWhenNull(newField.Value);
      }
      node2.SetFieldLabelText(newField.Label);
      node2.SelectSingleNode("//div[contains(@class, 'ico-help')]").SetAttributeValue("title", AdminHtmlDocumentExtensions.GetEmptyWhenNull(newField.Hint));
      HtmlNode formGroup = node1.GetFormGroup(placeAfterFieldId);
      node1.InsertAfter(node2, formGroup);
    }

    private static string GetEmptyWhenNull(string val) => val != null ? val : string.Empty;

    public static void SetFieldLabelText(this HtmlNode node, string labelText)
    {
      node.SelectSingleNode("//label").InnerHtml = AdminHtmlDocumentExtensions.GetEmptyWhenNull(labelText);
    }

    public static void SetFieldHintText(this HtmlNode node, string hintText)
    {
      node.SelectSingleNode("//div[contains(@class, 'ico-help')]").SetAttributeValue("title", AdminHtmlDocumentExtensions.GetEmptyWhenNull(hintText));
    }

    public static HtmlNode GetFieldControlPlaceHolder(this HtmlNode node)
    {
      return node.SelectSingleNode("//div[contains(@class, 'col-md-9')]");
    }

    public static HtmlNode GetFormGroup(this HtmlNode node, string fieldId)
    {
      return node.SelectSingleNode("//label[@for='" + fieldId + "']/ancestor::div[contains(@class, 'form-group')]");
    }

    public static void SetFieldValue(this HtmlNode node, string value)
    {
      node.SelectSingleNode("//input[@value]").Attributes[nameof (value)].Value = value;
    }

    public abstract class FieldInfo
    {
      public string Id { get; set; }

      public string Label { get; set; }

      public string Hint { get; set; }
    }

    public class FieldInfoValue<TVal> : AdminHtmlDocumentExtensions.FieldInfo
    {
      public TVal Value { get; set; }
    }

    public class FieldInfoHtml : AdminHtmlDocumentExtensions.FieldInfo
    {
      public string HtmlControl { get; set; }
    }
  }
}
