using Autofac;
using Nop.Core.Configuration;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using Nop.Services.Messages;

namespace Nop.Plugin.Pickup.Zasilkovna.Infrastructure
{
    /// <summary>
    /// Represents a plugin dependency registrar
    /// </summary>
    public class DependencyRegistrar : IDependencyRegistrar
    {
        /// <summary>
        /// Register services and interfaces
        /// </summary>
        /// <param name="builder">Container builder</param>
        /// <param name="typeFinder">Type finder</param>
        /// <param name="config">Config</param>
        public void Register(ContainerBuilder builder, ITypeFinder typeFinder, NopConfig config)
        {
            builder.RegisterType<ZasilkovnaTask>().As<IZasilkovnaTask>().InstancePerLifetimeScope();
            builder.RegisterType<ZasilkovnaWebAPI>().As<IZasilkovnaAPI>().InstancePerLifetimeScope();
            //data context
            this.RegisterPluginDataContext<ZasilkovnaPickupPointObjectContext>(builder, "nop_object_context_pickup_in_zasilkovna");

            //override required repository with our custom context
            builder.RegisterType<EfRepository<ZasilkovnaPickupPoint>>()
                .As<IRepository<ZasilkovnaPickupPoint>>()
                .WithParameter(ResolvedParameter.ForNamed<IDbContext>("nop_object_context_pickup_in_zasilkovna"))
                .InstancePerLifetimeScope();


            builder.RegisterType<EfRepository<PacketStatus>>()
            .As<IRepository<PacketStatus>>()
            .WithParameter(ResolvedParameter.ForNamed<IDbContext>("nop_object_context_pickup_in_zasilkovna"))
            .InstancePerLifetimeScope();

            builder.RegisterType<StorePickupPointService>().As<IZasilkovnaPickupPointService>()
                    .WithParameter(ResolvedParameter.ForNamed<ICacheManager>("nop_cache_static")).InstancePerLifetimeScope();

            builder.RegisterType<ZasilkovnaWebAPI>().As<IZasilkovnaAPI>().InstancePerLifetimeScope();
        }

        /// <summary>
        /// Order of this dependency registrar implementation
        /// </summary>
        public int Order => 2;
    }
}