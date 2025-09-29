using Nop.Data.Mapping;
using Nop.Plugin.Pickup.Zasilkovna.Domain;

namespace Nop.Plugin.Pickup.Zasilkovna.Data
{
    public partial class ZasilkovnaPickupPointMap : NopEntityTypeConfiguration<ZasilkovnaPickupPoint>
    {
        public ZasilkovnaPickupPointMap()
        {
            this.ToTable("ZasilkovnaPickupPoint");
            this.HasKey(point => point.Id);
            this.Property(point => point.PickupFee).HasPrecision(18, 4);
			this.Property(point => point.Latitude).HasPrecision(18, 4);
			this.Property(point => point.Longitude).HasPrecision(18, 4);
		}
    }
}