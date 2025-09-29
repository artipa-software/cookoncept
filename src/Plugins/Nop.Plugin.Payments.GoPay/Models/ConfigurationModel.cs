using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Payments.GoPay.Models
{
    /// <summary>
    /// Represents configuration model
    /// </summary>
    public class ConfigurationModel : BaseNopModel
    {
        #region Ctor

        public ConfigurationModel()
        {
           
        }

        #endregion

        #region Properties

        [NopResourceDisplayName("Plugins.Payments.GoPay.Fields.ClientId")]
        public string ClientId { get; set; }

        [NopResourceDisplayName("Plugins.Payments.GoPay.Fields.ClientSecret")]
        public string ClientSecret { get; set; }

        [NopResourceDisplayName("Plugins.Payments.GoPay.Fields.ApiUrl")]
        public string ApiUrl { get; set; }

        [NopResourceDisplayName("Plugins.Payments.GoPay.Fields.GoId")]
        public long GoId { get; set; }

        [NopResourceDisplayName("Plugins.Payments.GoPay.Fields.NotificationUrl")]
        public string NotificationUrl { get; set; }

        [NopResourceDisplayName("Plugins.Payments.GoPay.Fields.ReturnUrl")]
        public string ReturnUrl { get; set; }

        #endregion
    }
}