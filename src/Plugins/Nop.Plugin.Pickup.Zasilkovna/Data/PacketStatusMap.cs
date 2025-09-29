using Nop.Data.Mapping;
using Nop.Plugin.Pickup.Zasilkovna.Domain;

namespace Nop.Plugin.Pickup.Zasilkovna.Data
{
    public partial class PacketStatusMap : NopEntityTypeConfiguration<PacketStatus>
    {
        public PacketStatusMap()
        {
            this.ToTable("PacketStatus");
            this.HasKey(packet => packet.Id);
			this.Property(packet => packet.ZasilkovnaId).HasMaxLength(100);
		}
    }
}