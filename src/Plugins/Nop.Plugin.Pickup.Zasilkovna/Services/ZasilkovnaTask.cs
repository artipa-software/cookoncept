using Nop.Core.Domain.Common;
using Nop.Services.Common;
using Nop.Services.Directory;
using Nop.Services.Localization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Nop.Plugin.Pickup.Zasilkovna.Services
{
	public class ZasilkovnaTask : IZasilkovnaTask
	{

		private readonly IZasilkovnaPickupPointService _zasilkovna;
		private readonly IAddressService _addressService;
		private readonly ICountryService _countryService;
		private readonly ILocalizationService _localizationService;
		private readonly IStateProvinceService _stateProvinceService;
		private readonly ZasilkovnaSettings _zasilkovnaSettings;

		public ZasilkovnaTask(IZasilkovnaPickupPointService zasilkovna, IAddressService addressService, ICountryService countryService, ILocalizationService localizationService, IStateProvinceService stateProvinceService, ZasilkovnaSettings settings)
		{
			_zasilkovna = zasilkovna;
			_addressService = addressService;
			_countryService = countryService;
			_localizationService = localizationService;
			_stateProvinceService = stateProvinceService;
			_zasilkovnaSettings = settings;
		}

		public void DownloadZasilkovnaBranches()
		{

			string url = string.Format("http://www.zasilkovna.cz/api/v3/{0}/branch.xml",_zasilkovnaSettings.ApiKey);
			string xml;
			using (var webClient = new WebClient())
			{
				webClient.Encoding = Encoding.UTF8;
				xml = webClient.DownloadString(url);
			}

			export result = null;
			XmlSerializer serializer = new XmlSerializer(typeof(export));
			using (TextReader reader = new StringReader(xml))
			{
			   result = (export)serializer.Deserialize(reader);
			}


			if(result != null)
			{
				foreach(var branch in result.branches)
				{

					// check if branch is exists
					if (_zasilkovna.IsBranchExists(branch.id))
					{
						// update
						var pickUpPoint = _zasilkovna.GetStorePickupPointByBranchId(branch.id);
						if(pickUpPoint != null)
						{
							pickUpPoint.Description = branch.directions + " " + branch.directionsCar;
							pickUpPoint.Name = branch.labelName;

							if (branch.photos.Count() > 0)
							{
								pickUpPoint.ThumbUrl = branch.photos[0].thumbnail;
							}

							pickUpPoint.OpeningHours = branch.openingHours.compactShort;
							_zasilkovna.UpdateStorePickupPoint(pickUpPoint);
						}
					}
					else
					{
						var country = _countryService.GetCountryByTwoLetterIsoCode(branch.country);

						var address = new Address
						{
							Address1 = branch.nameStreet,
							City = branch.city,
							Company = branch.place,
							CountryId = country != null ? (int?)country.Id : null,
							StateProvinceId = null,
							ZipPostalCode = branch.zip,
							CreatedOnUtc = DateTime.UtcNow,

						};

						_addressService.InsertAddress(address);

						Domain.ZasilkovnaPickupPoint pickupPoint = new Domain.ZasilkovnaPickupPoint();
						pickupPoint.AddressId = address.Id;
						pickupPoint.Description = branch.directions + " " + branch.directionsCar;
						pickupPoint.Name = branch.labelName;

						if(branch.photos.Count() > 0)
						{
							pickupPoint.ThumbUrl = branch.photos[0].thumbnail;
						}
						pickupPoint.InfoUrl = branch.url;
						pickupPoint.OpeningHours = branch.openingHours.compactShort;
						pickupPoint.Latitude = branch.latitude;
						pickupPoint.Longitude = branch.longitude;
						pickupPoint.PickupFee = _zasilkovnaSettings.DefaultShippingFee;
						pickupPoint.BranchId = branch.id;
					
						_zasilkovna.InsertStorePickupPoint(pickupPoint);
					}
					
				}
			}

		}
	}
}
