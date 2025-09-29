using System;
using System.Web.Routing;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Shipping;
using Nop.Core.Plugins;
using Nop.Plugin.Pickup.Zasilkovna.Data;
using Nop.Plugin.Pickup.Zasilkovna.Domain;
using Nop.Plugin.Pickup.Zasilkovna.Services;
using Nop.Services.Common;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Shipping.Pickup;
using Nop.Services.Shipping.Tracking;
using Nop.Services.Tasks;
using Nop.Core.Caching;
using Nop.Services.Configuration;

namespace Nop.Plugin.Pickup.Zasilkovna
{
    public class ZasilkovnaProvider : BasePlugin, IPickupPointProvider , ITask
    {
        #region Fields

        private readonly IAddressService _addressService;
        private readonly ICountryService _countryService;
        private readonly ILocalizationService _localizationService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IStoreContext _storeContext;
        private readonly IZasilkovnaPickupPointService _storePickupPointService;
		private readonly IZasilkovnaTask _zasilkovnaTask;
        private readonly ZasilkovnaPickupPointObjectContext _objectContext;
		private readonly IScheduleTaskService _scheduleTaskService;
		private readonly ICacheManager _cacheManager;
		private readonly ISettingService _settings;


		#endregion

		#region Ctor

		public ZasilkovnaProvider(IAddressService addressService, ICountryService countryService, ILocalizationService localizationService, IStateProvinceService stateProvinceService, IStoreContext storeContext, IZasilkovnaPickupPointService storePickupPointService, IZasilkovnaTask zasilkovnaTask, ZasilkovnaPickupPointObjectContext objectContext, IScheduleTaskService scheduleTaskService, ICacheManager cacheManager, ISettingService settings)
		{
			_addressService = addressService;
			_countryService = countryService;
			_localizationService = localizationService;
			_stateProvinceService = stateProvinceService;
			_storeContext = storeContext;
			_storePickupPointService = storePickupPointService;
			_zasilkovnaTask = zasilkovnaTask;
			_objectContext = objectContext;
			_scheduleTaskService = scheduleTaskService;
			_cacheManager = cacheManager;
			_settings = settings;
		}


		#endregion

		#region Properties

		/// <summary>
		/// Gets a shipment tracker
		/// </summary>
		public IShipmentTracker ShipmentTracker
        {
            get { return null; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get pickup points for the address
        /// </summary>
        /// <param name="address">Address</param>
        /// <returns>Represents a response of getting pickup points</returns>
        public GetPickupPointsResponse GetPickupPoints(Address address)
        {
			

			return	_storePickupPointService.GetStorePickupPoints(address, _storeContext.CurrentStore.Id, PluginDescriptor.SystemName);
        }

        /// <summary>
        /// Gets a route for provider configuration
        /// </summary>
        /// <param name="actionName">Action name</param>
        /// <param name="controllerName">Controller name</param>
        /// <param name="routeValues">Route values</param>
        public void GetConfigurationRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
        {
            actionName = "Configure";
            controllerName = "ZasilkovnaPickupInStore";
            routeValues = new RouteValueDictionary { { "Namespaces", "Nop.Plugin.Pickup.Zasilkovna.Controllers" }, { "area", null } };
        }

        /// <summary>
        /// Install the plugin
        /// </summary>
        public override void Install()
        {
            //database objects
            _objectContext.Install();

			// Create Task
			CreateTask();
			

			ZasilkovnaSettings settings = new ZasilkovnaSettings();
			settings.ApiEndpoint = "http://www.zasilkovna.cz/api/soap";
			settings.ApiKey = "";
			settings.ApiPassword = "";
			//settings.EshopName = _storeContext.CurrentStore.Url;
			settings.EshopName = "";
			_settings.SaveSetting(settings);

			//locales
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.AddNew", "Přidat pobočku");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Description", "Popis");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Description.Hint", "Popis");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Name", "Název");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Name.Hint", "Název pobočky");            
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.OpeningHours", "Otevírací doba");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.OpeningHours.Hint", "například (Po - Pá: 09:00 - 19:00 ).");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.PickupFee", "Poplatek");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.PickupFee.Hint", "Dodatečný náklad pro přepravu");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Store", "Obchod");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Store.Hint", "Obchod pro, který bude pobočka dostupná");
            this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.NoPickupPoints", "Nejsou dostupné žádné pobočky");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.ApiPassword", "API heslo");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.ApiPassword.Hint", "API heslo naleznete v administrátorské sekci zásilkovna.cz");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.ApiKey", "API klíč");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.ApiKey.Hint", "klíč naleznete v administrátorské sekci zásilkovna.cz");

			this.AddOrUpdatePluginLocaleResource("Plugins.Feed.Zbozi.GeneralInstructions.CreatePacket", "<br /> <strong>Postup pro podání nové zásilky </strong>: Před podáním nové zásilky překontrolujte všechna pole zda mají odpovídající formát a obsah. V případě,že by nastala chyba při podání zásilky bude detail chyby uveden v systémovém logu. Po podání zásilky je možné vytisknout přepravní štítek.");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Number","Číslo objednávky");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Name", "Jméno");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Surname", "Příjmení");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Email", "Email");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Phone", "Telefoní číslo");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.AddressId", "Id provozovny");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Cod", "Zaokrouhlena cena");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Value", "Cena objednávky");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Eshop", "Název obchodu");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Number.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Name.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Surname.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Email.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Phone.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.AddressId.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Cod.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Value.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Eshop.Hint", "");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.DefaultShippingFee", "Výchozí cena přepravy pro pobočku");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.DefaultShippingFee.Hint", "Výchozí cena se nastaví při prvním importu poboček");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.AddNew", "Přidat novou pobočku");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.ApiSettings", "Nastavení API Zásilkovna");

			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.EshopName", "Název obchodu");
			this.AddOrUpdatePluginLocaleResource("Plugins.Pickup.Zasilkovna.GeneralInstructions", "<strong>Pro využívání zásilkovna API zadejte přístůpové údaje.</strong> <br /> Všechny potřebné údaje máte dostupné v sekci můj účet v systému zásilkovna.cz");



			base.Install();
        }

		private void CreateTask()
		{
			Core.Domain.Tasks.ScheduleTask task = new Core.Domain.Tasks.ScheduleTask();
			task.Enabled = false;
			task.Name = "Zásilkovna.cz aktualizace poboček";
			task.StopOnError = true;
			task.Seconds = 86400;
			Type type = typeof(ZasilkovnaProvider);
			task.Type = type.ToString() + "," + type.Namespace;
			_scheduleTaskService.InsertTask(task);
		}

		/// <summary>
		/// Uninstall the plugin
		/// </summary>
		public override void Uninstall()
        {
            //database objects
            _objectContext.Uninstall();

			// delete task
			DeleteTask();

			// delete settings
			_settings.DeleteSetting<ZasilkovnaSettings>();

			//locales
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.AddNew");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Description");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Description.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Name");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Name.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.OpeningHours");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.OpeningHours.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.PickupFee");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.PickupFee.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Store");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Store.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.NoPickupPoints");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.ApiPassword");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.ApiPassword.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.ApiKey");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.ApiKey.Hint");

			this.DeletePluginLocaleResource("Plugins.Feed.Zbozi.GeneralInstructions.CreatePacket");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Number");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Name");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Surname");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Email");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Phone");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.AddressId");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Cod");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Value");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Eshop");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Number.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Name.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Surname.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Email.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Phone.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.AddressId.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Cod.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Value.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.Eshop.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.DefaultShippingFee");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.DefaultShippingFee.Hint");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.AddNew");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.ApiSettings");

			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.Fields.EshopName");
			this.DeletePluginLocaleResource("Plugins.Pickup.Zasilkovna.GeneralInstructions");




			base.Uninstall();
        }

		private void DeleteTask()
		{
			Type type = typeof(ZasilkovnaProvider);
			var task = _scheduleTaskService.GetTaskByType(type.ToString() + "," + type.Namespace);
			_scheduleTaskService.DeleteTask(task);
		}

		public void Execute()
		{
			/// execute each day for getting actual zasilkovna branches
			_zasilkovnaTask.DownloadZasilkovnaBranches();
		}

		#endregion
	}
}
