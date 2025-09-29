using System;
using System.Linq;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Data;
using Nop.Plugin.Pickup.Zasilkovna.Domain;
using Nop.Plugin.Pickup.PickupInStore.Domain;
using Nop.Core.Domain.Common;
using Nop.Services.Shipping.Pickup;
using Nop.Services.Common;
using Nop.Core.Domain.Shipping;
using Nop.Services.Localization;

namespace Nop.Plugin.Pickup.Zasilkovna.Services
{
	/// <summary>
	/// Store pickup point service
	/// </summary>
	public partial class StorePickupPointService : IZasilkovnaPickupPointService
	{
		#region Constants

		private const string PICKUP_POINTS = "Nop.zasilkovna.pickuppoint";
		private const string PICKUP_POINT_ALL_KEY = "Nop.zasilkovna.all-{0}-{1}";
		private const string PICKUP_POINT_PATTERN_KEY = "Nop.zasilkovna.";

		#endregion

		#region Fields

		private readonly ICacheManager _cacheManager;
		private readonly IRepository<ZasilkovnaPickupPoint> _storePickupPointRepository;
		private readonly IAddressService _addressService;
		private readonly ILocalizationService _localizationService;

		#endregion

		#region Ctor
		/// <summary>
		/// 
		/// </summary>
		/// <param name="cacheManager"></param>
		/// <param name="storePickupPointRepository"></param>
		/// <param name="addressService"></param>
		/// <param name="localizationService"></param>
		public StorePickupPointService(ICacheManager cacheManager, IRepository<ZasilkovnaPickupPoint> storePickupPointRepository, IAddressService addressService, ILocalizationService localizationService)
		{
			_cacheManager = cacheManager;
			_storePickupPointRepository = storePickupPointRepository;
			_addressService = addressService;
			_localizationService = localizationService;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets all pickup points
		/// </summary>
		/// <param name="storeId">The store identifier; pass 0 to load all records</param>
		/// <param name="pageIndex">Page index</param>
		/// <param name="pageSize">Page size</param>
		/// <returns>Pickup points</returns>
		public virtual IPagedList<ZasilkovnaPickupPoint> GetAllStorePickupPoints(int storeId = 0, int pageIndex = 0, int pageSize = int.MaxValue)
		{

			string key = string.Format(PICKUP_POINT_ALL_KEY, pageIndex, pageSize);
			return _cacheManager.Get(key, () =>
			{
				var query = _storePickupPointRepository.TableNoTracking;
				if (storeId > 0)
					query = query.Where(point => point.StoreId == storeId || point.StoreId == 0);
				query = query.OrderBy(point => point.Name);

				return new PagedList<ZasilkovnaPickupPoint>(query, pageIndex, pageSize);
			});
		}

		/// <summary>
		/// Gets a pickup point
		/// </summary>
		/// <param name="pickupPointId">Pickup point identifier</param>
		/// <returns>Pickup point</returns>
		public virtual ZasilkovnaPickupPoint GetStorePickupPointById(int pickupPointId)
		{
			if (pickupPointId == 0)
				return null;

			return _storePickupPointRepository.GetById(pickupPointId);
		}

		/// <summary>
		/// Inserts a pickup point
		/// </summary>
		/// <param name="pickupPoint">Pickup point</param>
		public virtual void InsertStorePickupPoint(ZasilkovnaPickupPoint pickupPoint)
		{
			if (pickupPoint == null)
				throw new ArgumentNullException("pickupPoint");

			_storePickupPointRepository.Insert(pickupPoint);
			_cacheManager.RemoveByPattern(PICKUP_POINT_PATTERN_KEY);
		}

		/// <summary>
		/// Updates the pickup point
		/// </summary>
		/// <param name="pickupPoint">Pickup point</param>
		public virtual void UpdateStorePickupPoint(ZasilkovnaPickupPoint pickupPoint)
		{
			if (pickupPoint == null)
				throw new ArgumentNullException("pickupPoint");

			_storePickupPointRepository.Update(pickupPoint);
			_cacheManager.RemoveByPattern(PICKUP_POINT_PATTERN_KEY);
		}

		/// <summary>
		/// Deletes a pickup point
		/// </summary>
		/// <param name="pickupPoint">Pickup point</param>
		public virtual void DeleteStorePickupPoint(ZasilkovnaPickupPoint pickupPoint)
		{
			if (pickupPoint == null)
				throw new ArgumentNullException("pickupPoint");

			_storePickupPointRepository.Delete(pickupPoint);
			_cacheManager.RemoveByPattern(PICKUP_POINT_PATTERN_KEY);
		}

		public GetPickupPointsResponse GetStorePickupPoints(Address address, int storeContextId, string systemName)
		{
			return _cacheManager.Get(PICKUP_POINTS, 900, () =>
			{
				var result = new GetPickupPointsResponse();

				foreach (var point in GetAllStorePickupPoints(storeContextId))
				{

					var pointAddress = _addressService.GetAddressById(point.AddressId);
					if (pointAddress != null)
						result.PickupPoints.Add(new PickupPoint
						{
							Id = point.Id.ToString(),
							Name = point.Name,
							Description = point.Description,
							Address = pointAddress.Address1,
							City = pointAddress.City,
							StateAbbreviation = pointAddress.StateProvince != null ? pointAddress.StateProvince.Abbreviation : string.Empty,
							CountryCode = pointAddress.Country != null ? pointAddress.Country.TwoLetterIsoCode : string.Empty,
							ZipPostalCode = pointAddress.ZipPostalCode,
							OpeningHours = point.OpeningHours,
							PickupFee = point.PickupFee,
							Latitude = point.Latitude,
							Longitude = point.Longitude,
							ProviderSystemName = systemName
						});
				}

				if (result.PickupPoints.Count == 0)
					result.AddError(_localizationService.GetResource("Plugins.Pickup.Zasilkovna.NoPickupPoints"));

				return result;

			});
		}

		public ZasilkovnaPickupPoint GetStorePickupPointByAddressId(int addressId)
		{

			if (addressId == 0)
				return null;

			return _storePickupPointRepository.TableNoTracking.FirstOrDefault(e=>e.AddressId == addressId);
		}

		public bool IsBranchExists(ushort id)
		{
			return _storePickupPointRepository.TableNoTracking.Any(e=>e.BranchId == id);
		}

		public ZasilkovnaPickupPoint GetStorePickupPointByBranchId(ushort branchId)
		{
			if (branchId == 0)
				return null;

			return _storePickupPointRepository.Table.FirstOrDefault(e=>e.BranchId == branchId);
		}

		#endregion
	}
}
