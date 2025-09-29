// Decompiled with JetBrains decompiler
// Type: Nop.Web.Framework.Kendoui.ModelStateExtensions
// Assembly: ZAccount.Nop.Web, Version=43.0.6.0, Culture=neutral, PublicKeyToken=null
// MVID: DCA795E6-F74D-42AF-9A64-9248BCB767C6
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Web.dll

using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Nop.Web.Framework.Kendoui
{
  public static class ModelStateExtensions
  {
    private static Dictionary<string, object> SerializeModelState(ModelStateEntry modelState)
    {
      List<string> stringList = new List<string>();
      for (int index = 0; index < modelState.Errors.Count; ++index)
      {
        ModelError error = modelState.Errors[index];
        if (!string.IsNullOrEmpty(error.ErrorMessage))
          stringList.Add(error.ErrorMessage);
      }
      return new Dictionary<string, object>()
      {
        ["errors"] = (object) stringList.ToArray()
      };
    }

    public static object SerializeErrors(this ModelStateDictionary modelStateDictionary)
    {
      return (object) modelStateDictionary.Where<KeyValuePair<string, ModelStateEntry>>((Func<KeyValuePair<string, ModelStateEntry>, bool>) (entry => entry.Value.Errors.Any<ModelError>())).ToDictionary<KeyValuePair<string, ModelStateEntry>, string, Dictionary<string, object>>((Func<KeyValuePair<string, ModelStateEntry>, string>) (entry => entry.Key), (Func<KeyValuePair<string, ModelStateEntry>, Dictionary<string, object>>) (entry => ModelStateExtensions.SerializeModelState(entry.Value)));
    }

    public static object ToDataSourceResult(this ModelStateDictionary modelState)
    {
      return !modelState.IsValid ? modelState.SerializeErrors() : (object) null;
    }
  }
}
