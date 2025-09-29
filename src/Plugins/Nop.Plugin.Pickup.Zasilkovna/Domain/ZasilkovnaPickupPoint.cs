using Nop.Core;

namespace Nop.Plugin.Pickup.Zasilkovna.Domain
{
    /// <summary>
    /// Represents a pickup point of store
    /// </summary>
    public partial class ZasilkovnaPickupPoint : BaseEntity
    {

		public string ThumbUrl { get; set; }

		public string InfoUrl { get; set; }

		public int BranchId { get; set; }

        /// <summary>
        /// Gets or sets a name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets an address identifier
        /// </summary>
        public int AddressId { get; set; }

        /// <summary>
        /// Gets or sets a fee for the pickup
        /// </summary>
        public decimal PickupFee { get; set; }

        /// <summary>
        /// Gets or sets an oppening hours
        /// </summary>
        public string OpeningHours { get; set; }

        /// <summary>
        /// Gets or sets a store identifier
        /// </summary>
        public int StoreId { get; set; }

		/// <summary>
		/// Gets or sets a latitude
		/// </summary>
		public decimal? Latitude { get; set; }

		/// <summary>
		/// Gets or sets a longitude
		/// </summary>
		public decimal? Longitude { get; set; }
	}
}