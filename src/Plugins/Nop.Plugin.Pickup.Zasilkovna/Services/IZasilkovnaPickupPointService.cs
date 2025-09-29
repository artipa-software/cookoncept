using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Plugin.Pickup.PickupInStore.Domain;
using Nop.Plugin.Pickup.Zasilkovna.Domain;
using Nop.Services.Shipping.Pickup;

namespace Nop.Plugin.Pickup.Zasilkovna.Services
{
    /// <summary>
    /// Store pickup point service interface
    /// </summary>
    public partial interface IZasilkovnaPickupPointService
    {
        /// <summary>
        /// Gets all pickup points
        /// </summary>
        /// <param name="storeId">The store identifier; pass 0 to load all records</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Pickup points</returns>
        IPagedList<ZasilkovnaPickupPoint> GetAllStorePickupPoints(int storeId = 0, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets a pickup point
        /// </summary>
        /// <param name="pickupPointId">Pickup point identifier</param>
        /// <returns>Pickup point</returns>
        ZasilkovnaPickupPoint GetStorePickupPointById(int pickupPointId);

        /// <summary>
        /// Inserts a pickup point
        /// </summary>
        /// <param name="pickupPoint">Pickup point</param>
        void InsertStorePickupPoint(ZasilkovnaPickupPoint pickupPoint);

        /// <summary>
        /// Updates a pickup point
        /// </summary>
        /// <param name="pickupPoint">Pickup point</param>
        void UpdateStorePickupPoint(ZasilkovnaPickupPoint pickupPoint);

		/// <summary>
		/// Gets a pickup point by address Id
		/// </summary>
		/// <param name="pickupPointId">Pickup point identifier</param>
		/// <returns>Pickup point</returns>

		ZasilkovnaPickupPoint GetStorePickupPointByAddressId(int addressId);

		/// <summary>
		/// Deletes a pickup point
		/// </summary>
		/// <param name="pickupPoint">Pickup point</param>
		void DeleteStorePickupPoint(ZasilkovnaPickupPoint pickupPoint);

		bool IsBranchExists(ushort id);

		ZasilkovnaPickupPoint GetStorePickupPointByBranchId(ushort branchId);

		GetPickupPointsResponse GetStorePickupPoints(Address address, int storeContextId,string systemName);
	}
}
