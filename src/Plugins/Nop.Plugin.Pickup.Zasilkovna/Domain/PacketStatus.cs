using Nop.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Pickup.Zasilkovna.Domain
{
	public class PacketStatus : BaseEntity
	{
		public string ZasilkovnaId { get; set; }
		public string Barcode { get; set; }
		public string BarcodeText { get; set; }
		public DateTime CreatedOnUTC { get; set; }
		public int OrderId { get; set; }
	}
}
