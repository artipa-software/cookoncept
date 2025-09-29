using Nop.Core.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Pickup.Zasilkovna
{
	public class ZasilkovnaSettings : ISettings
	{
		public string ApiKey { get; set; }
		public string ApiPassword { get; set; }
		public string ApiEndpoint { get; set; }
		public string EshopName { get; set; }
		public decimal DefaultShippingFee { get; set; }
	}
}
