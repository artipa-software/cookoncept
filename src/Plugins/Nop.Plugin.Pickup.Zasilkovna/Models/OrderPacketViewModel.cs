using Nop.Web.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Pickup.Zasilkovna.Models
{
	public class OrderPacketViewModel
	{
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.Number")]
		public string Number { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.Name")]
		public string Name { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.Surname")]
		public string Surname { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.Email")]
		public string Email { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.Phone")]
		public string Phone { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.AddressId")]
		public uint AddressId { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.Cod")]
		public string Cod { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.Value")]
		public string Value { get; set; }
		[NopResourceDisplayName("Plugins.Pickup.Zasilkovna.Fields.Eshop")]
		public string Eshop { get; set; }

		public int OrderId { get; set; }
		public string BranchDescription { get; set; }
		public bool AvailableOnZasilkovna { get; set; }
		public string PdfLabel { get; set; }

	}
}
