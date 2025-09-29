using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Services.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.Pickup.Zasilkovna.Models;
using Nop.Plugin.Pickup.Zasilkovna.Domain;
using Nop.Core.Data;

namespace Nop.Plugin.Pickup.Zasilkovna.Services
{
	public class ZasilkovnaWebAPI : IZasilkovnaAPI
	{
		private readonly ILogger _logger;
		private readonly ZasilkovnaSettings _zasilkovnaSettings;
		private readonly IRepository<PacketStatus> _packageRepository;

		public ZasilkovnaWebAPI(ILogger logger, ZasilkovnaSettings zasilkovnaSettings, IRepository<PacketStatus> packageRepository)
		{
			this._logger = logger;
			_zasilkovnaSettings = zasilkovnaSettings;
			_packageRepository = packageRepository;
		}

		/// <summary>
		/// TODO refactor 
		/// </summary>
		/// <param name="order"></param>
		/// <returns></returns>
		public CreatePacketStatus CreatePacket(OrderPacketViewModel order)
		{
			try
			{
				ZasilkovnaAPI.PacketeryClient gw = new ZasilkovnaAPI.PacketeryClient(new BasicHttpBinding(), new EndpointAddress(_zasilkovnaSettings.ApiEndpoint));

				ZasilkovnaAPI.PacketAttributes attrs = new ZasilkovnaAPI.PacketAttributes();
				attrs.number = order.Number;
				attrs.name = order.Name;
				attrs.surname = order.Surname;
				attrs.email = order.Email;
				attrs.phone = order.Phone;
				attrs.addressId = order.AddressId;
				attrs.cod = decimal.Parse(order.Cod);
				attrs.value = decimal.Parse(order.Value);
				attrs.eshop = order.Eshop;

				ZasilkovnaAPI.PacketIdDetail packet;

				packet = gw.createPacket(_zasilkovnaSettings.ApiPassword, attrs);

				PacketStatus status = new PacketStatus();
				status.Barcode = packet.barcode;
				status.BarcodeText = packet.barcodeText;
				status.OrderId = order.OrderId;
				status.ZasilkovnaId = packet.id.ToString();
				status.CreatedOnUTC = DateTime.Now;

				_packageRepository.Insert(status);

				return new CreatePacketStatus() { Sucess = true };
			}
			catch (FaultException<ZasilkovnaAPI.PacketAttributesFault> e)
			{
				StringBuilder errorMessage = new StringBuilder();

				if (e.Detail != null)
				{
					foreach (var detail in e.Detail.attributes)
					{
						errorMessage.AppendFormat("{0} : {1}", detail.name, detail.fault);
					}
				}
				_logger.Error(e.Message + errorMessage.ToString(), e);
				return new CreatePacketStatus() { ErrorMessage = errorMessage.ToString(), Sucess = false };
			}
			catch (Exception ex)
			{
				_logger.Error(ex.Message, ex);
				return new CreatePacketStatus() { ErrorMessage = ex.Message, Sucess = false };
			}
		}


		private string GetPdfFormat(int format)
		{
			var pdfFormat = string.Empty;
			switch (format)
			{
				case 0: pdfFormat = "A6 on A6";  break;
				case 1: pdfFormat = "A7 on A7"; break;
				case 2: pdfFormat = "A6 on A4"; break;
				case 3: pdfFormat = "A7 on A4"; break;
				case 4: pdfFormat = "105x35mm on A4"; break;
				case 5: pdfFormat = "A8 on A8"; break;
			}

			return pdfFormat;
		}


		public Byte[] PrintPacket(int orderId, int format)
		{
			BasicHttpBinding binding = new BasicHttpBinding();
			binding.MaxReceivedMessageSize = int.MaxValue;

			ZasilkovnaAPI.PacketeryClient gw = new ZasilkovnaAPI.PacketeryClient(binding, new EndpointAddress(_zasilkovnaSettings.ApiEndpoint));
			// get zasilkovna ID
			var package = _packageRepository.TableNoTracking.FirstOrDefault(e => e.OrderId == orderId);

			if(package != null)
			{
				ulong[] zasilkovnaIds = new ulong[1] { UInt64.Parse(package.ZasilkovnaId) };
				var data = gw.packetsLabelsPdf(_zasilkovnaSettings.ApiPassword, zasilkovnaIds,this.GetPdfFormat(format), 0);
				return data;
			}

			return new byte[0];
		}

	}
}
