using Nop.Core.Domain.Orders;
using Nop.Plugin.Pickup.Zasilkovna.Domain;
using Nop.Plugin.Pickup.Zasilkovna.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Pickup.Zasilkovna.Services
{
	public interface IZasilkovnaAPI
	{
		CreatePacketStatus CreatePacket(OrderPacketViewModel order);
		Byte[] PrintPacket(int orderId,int format);
		
	}
}
