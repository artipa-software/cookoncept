using Nop.Web.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Pickup.Zasilkovna.Models
{
	public class APISettingsViewModel
	{
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.ApiKey")]
		[Required]
		public string ApiKey { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.ApiPassword")]
		public string ApiPassword { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.DefaultShippingFee")]
		public decimal DefaultShippingFee { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.EshopName")]
		public string EshopName { get; set; }


	}
}
