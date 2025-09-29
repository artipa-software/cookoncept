using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Pickup.Zasilkovna
{

	/// <remarks/>
	[System.SerializableAttribute()]
	[System.ComponentModel.DesignerCategoryAttribute("code")]
	[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.zasilkovna.cz/api/v3/branch")]
	[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://www.zasilkovna.cz/api/v3/branch", IsNullable = false)]
	public partial class export
	{

		private exportContact[] contactsField;

		private exportBranch[] branchesField;

		/// <remarks/>
		[System.Xml.Serialization.XmlArrayItemAttribute("contact", IsNullable = false)]
		public exportContact[] contacts
		{
			get
			{
				return this.contactsField;
			}
			set
			{
				this.contactsField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlArrayItemAttribute("branch", IsNullable = false)]
		public exportBranch[] branches
		{
			get
			{
				return this.branchesField;
			}
			set
			{
				this.branchesField = value;
			}
		}
	}

	/// <remarks/>
	[System.SerializableAttribute()]
	[System.ComponentModel.DesignerCategoryAttribute("code")]
	[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.zasilkovna.cz/api/v3/branch")]
	public partial class exportContact
	{

		private string countryField;

		private string phoneField;

		private string emailField;

		private string businessHoursField;

		/// <remarks/>
		public string country
		{
			get
			{
				return this.countryField;
			}
			set
			{
				this.countryField = value;
			}
		}

		/// <remarks/>
		public string phone
		{
			get
			{
				return this.phoneField;
			}
			set
			{
				this.phoneField = value;
			}
		}

		/// <remarks/>
		public string email
		{
			get
			{
				return this.emailField;
			}
			set
			{
				this.emailField = value;
			}
		}

		/// <remarks/>
		public string businessHours
		{
			get
			{
				return this.businessHoursField;
			}
			set
			{
				this.businessHoursField = value;
			}
		}
	}

	/// <remarks/>
	[System.SerializableAttribute()]
	[System.ComponentModel.DesignerCategoryAttribute("code")]
	[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.zasilkovna.cz/api/v3/branch")]
	public partial class exportBranch
	{

		private ushort idField;

		private string nameField;

		private string nameStreetField;

		private string specialField;

		private string placeField;

		private string streetField;

		private string cityField;

		private string zipField;

		private string countryField;

		private string currencyField;

		private System.DateTime openSinceField;

		private bool openSinceFieldSpecified;

		private System.DateTime exportedUntilField;

		private bool exportedUntilFieldSpecified;

		private System.DateTime enterableUntilField;

		private bool enterableUntilFieldSpecified;

		private System.DateTime openUntilField;

		private bool openUntilFieldSpecified;

		private string directionsField;

		private string directionsCarField;

		private string directionsPublicField;

		private string wheelchairAccessibleField;

		private decimal latitudeField;

		private decimal longitudeField;

		private string urlField;

		private byte dressingRoomField;

		private byte claimAssistantField;

		private byte packetConsignmentField;

		private byte maxWeightField;

		private string regionField;

		private string districtField;

		private string labelRoutingField;

		private string labelNameField;

		private exportBranchPhoto[] photosField;

		private exportBranchOpeningHours openingHoursField;

		/// <remarks/>
		public ushort id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		/// <remarks/>
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		/// <remarks/>
		public string nameStreet
		{
			get
			{
				return this.nameStreetField;
			}
			set
			{
				this.nameStreetField = value;
			}
		}

		/// <remarks/>
		public string special
		{
			get
			{
				return this.specialField;
			}
			set
			{
				this.specialField = value;
			}
		}

		/// <remarks/>
		public string place
		{
			get
			{
				return this.placeField;
			}
			set
			{
				this.placeField = value;
			}
		}

		/// <remarks/>
		public string street
		{
			get
			{
				return this.streetField;
			}
			set
			{
				this.streetField = value;
			}
		}

		/// <remarks/>
		public string city
		{
			get
			{
				return this.cityField;
			}
			set
			{
				this.cityField = value;
			}
		}

		/// <remarks/>
		public string zip
		{
			get
			{
				return this.zipField;
			}
			set
			{
				this.zipField = value;
			}
		}

		/// <remarks/>
		public string country
		{
			get
			{
				return this.countryField;
			}
			set
			{
				this.countryField = value;
			}
		}

		/// <remarks/>
		public string currency
		{
			get
			{
				return this.currencyField;
			}
			set
			{
				this.currencyField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
		public System.DateTime openSince
		{
			get
			{
				return this.openSinceField;
			}
			set
			{
				this.openSinceField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlIgnoreAttribute()]
		public bool openSinceSpecified
		{
			get
			{
				return this.openSinceFieldSpecified;
			}
			set
			{
				this.openSinceFieldSpecified = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
		public System.DateTime exportedUntil
		{
			get
			{
				return this.exportedUntilField;
			}
			set
			{
				this.exportedUntilField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlIgnoreAttribute()]
		public bool exportedUntilSpecified
		{
			get
			{
				return this.exportedUntilFieldSpecified;
			}
			set
			{
				this.exportedUntilFieldSpecified = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
		public System.DateTime enterableUntil
		{
			get
			{
				return this.enterableUntilField;
			}
			set
			{
				this.enterableUntilField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlIgnoreAttribute()]
		public bool enterableUntilSpecified
		{
			get
			{
				return this.enterableUntilFieldSpecified;
			}
			set
			{
				this.enterableUntilFieldSpecified = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
		public System.DateTime openUntil
		{
			get
			{
				return this.openUntilField;
			}
			set
			{
				this.openUntilField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlIgnoreAttribute()]
		public bool openUntilSpecified
		{
			get
			{
				return this.openUntilFieldSpecified;
			}
			set
			{
				this.openUntilFieldSpecified = value;
			}
		}

		/// <remarks/>
		public string directions
		{
			get
			{
				return this.directionsField;
			}
			set
			{
				this.directionsField = value;
			}
		}

		/// <remarks/>
		public string directionsCar
		{
			get
			{
				return this.directionsCarField;
			}
			set
			{
				this.directionsCarField = value;
			}
		}

		/// <remarks/>
		public string directionsPublic
		{
			get
			{
				return this.directionsPublicField;
			}
			set
			{
				this.directionsPublicField = value;
			}
		}

		/// <remarks/>
		public string wheelchairAccessible
		{
			get
			{
				return this.wheelchairAccessibleField;
			}
			set
			{
				this.wheelchairAccessibleField = value;
			}
		}

		/// <remarks/>
		public decimal latitude
		{
			get
			{
				return this.latitudeField;
			}
			set
			{
				this.latitudeField = value;
			}
		}

		/// <remarks/>
		public decimal longitude
		{
			get
			{
				return this.longitudeField;
			}
			set
			{
				this.longitudeField = value;
			}
		}

		/// <remarks/>
		public string url
		{
			get
			{
				return this.urlField;
			}
			set
			{
				this.urlField = value;
			}
		}

		/// <remarks/>
		public byte dressingRoom
		{
			get
			{
				return this.dressingRoomField;
			}
			set
			{
				this.dressingRoomField = value;
			}
		}

		/// <remarks/>
		public byte claimAssistant
		{
			get
			{
				return this.claimAssistantField;
			}
			set
			{
				this.claimAssistantField = value;
			}
		}

		/// <remarks/>
		public byte packetConsignment
		{
			get
			{
				return this.packetConsignmentField;
			}
			set
			{
				this.packetConsignmentField = value;
			}
		}

		/// <remarks/>
		public byte maxWeight
		{
			get
			{
				return this.maxWeightField;
			}
			set
			{
				this.maxWeightField = value;
			}
		}

		/// <remarks/>
		public string region
		{
			get
			{
				return this.regionField;
			}
			set
			{
				this.regionField = value;
			}
		}

		/// <remarks/>
		public string district
		{
			get
			{
				return this.districtField;
			}
			set
			{
				this.districtField = value;
			}
		}

		/// <remarks/>
		public string labelRouting
		{
			get
			{
				return this.labelRoutingField;
			}
			set
			{
				this.labelRoutingField = value;
			}
		}

		/// <remarks/>
		public string labelName
		{
			get
			{
				return this.labelNameField;
			}
			set
			{
				this.labelNameField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlArrayItemAttribute("photo", IsNullable = false)]
		public exportBranchPhoto[] photos
		{
			get
			{
				return this.photosField;
			}
			set
			{
				this.photosField = value;
			}
		}

		/// <remarks/>
		public exportBranchOpeningHours openingHours
		{
			get
			{
				return this.openingHoursField;
			}
			set
			{
				this.openingHoursField = value;
			}
		}
	}

	/// <remarks/>
	[System.SerializableAttribute()]
	[System.ComponentModel.DesignerCategoryAttribute("code")]
	[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.zasilkovna.cz/api/v3/branch")]
	public partial class exportBranchPhoto
	{

		private string thumbnailField;

		private string normalField;

		/// <remarks/>
		public string thumbnail
		{
			get
			{
				return this.thumbnailField;
			}
			set
			{
				this.thumbnailField = value;
			}
		}

		/// <remarks/>
		public string normal
		{
			get
			{
				return this.normalField;
			}
			set
			{
				this.normalField = value;
			}
		}
	}

	/// <remarks/>
	[System.SerializableAttribute()]
	[System.ComponentModel.DesignerCategoryAttribute("code")]
	[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.zasilkovna.cz/api/v3/branch")]
	public partial class exportBranchOpeningHours
	{

		private string compactShortField;

		private string compactLongField;

		private string tableLongField;

		private exportBranchOpeningHoursRegular regularField;

		private exportBranchOpeningHoursUpcoming upcomingField;

		private exportBranchOpeningHoursException[] exceptionsField;

		/// <remarks/>
		public string compactShort
		{
			get
			{
				return this.compactShortField;
			}
			set
			{
				this.compactShortField = value;
			}
		}

		/// <remarks/>
		public string compactLong
		{
			get
			{
				return this.compactLongField;
			}
			set
			{
				this.compactLongField = value;
			}
		}

		/// <remarks/>
		public string tableLong
		{
			get
			{
				return this.tableLongField;
			}
			set
			{
				this.tableLongField = value;
			}
		}

		/// <remarks/>
		public exportBranchOpeningHoursRegular regular
		{
			get
			{
				return this.regularField;
			}
			set
			{
				this.regularField = value;
			}
		}

		/// <remarks/>
		public exportBranchOpeningHoursUpcoming upcoming
		{
			get
			{
				return this.upcomingField;
			}
			set
			{
				this.upcomingField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlArrayItemAttribute("exception", IsNullable = false)]
		public exportBranchOpeningHoursException[] exceptions
		{
			get
			{
				return this.exceptionsField;
			}
			set
			{
				this.exceptionsField = value;
			}
		}
	}

	/// <remarks/>
	[System.SerializableAttribute()]
	[System.ComponentModel.DesignerCategoryAttribute("code")]
	[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.zasilkovna.cz/api/v3/branch")]
	public partial class exportBranchOpeningHoursRegular
	{

		private string mondayField;

		private string tuesdayField;

		private string wednesdayField;

		private string thursdayField;

		private string fridayField;

		private string saturdayField;

		private string sundayField;

		/// <remarks/>
		public string monday
		{
			get
			{
				return this.mondayField;
			}
			set
			{
				this.mondayField = value;
			}
		}

		/// <remarks/>
		public string tuesday
		{
			get
			{
				return this.tuesdayField;
			}
			set
			{
				this.tuesdayField = value;
			}
		}

		/// <remarks/>
		public string wednesday
		{
			get
			{
				return this.wednesdayField;
			}
			set
			{
				this.wednesdayField = value;
			}
		}

		/// <remarks/>
		public string thursday
		{
			get
			{
				return this.thursdayField;
			}
			set
			{
				this.thursdayField = value;
			}
		}

		/// <remarks/>
		public string friday
		{
			get
			{
				return this.fridayField;
			}
			set
			{
				this.fridayField = value;
			}
		}

		/// <remarks/>
		public string saturday
		{
			get
			{
				return this.saturdayField;
			}
			set
			{
				this.saturdayField = value;
			}
		}

		/// <remarks/>
		public string sunday
		{
			get
			{
				return this.sundayField;
			}
			set
			{
				this.sundayField = value;
			}
		}
	}

	/// <remarks/>
	[System.SerializableAttribute()]
	[System.ComponentModel.DesignerCategoryAttribute("code")]
	[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.zasilkovna.cz/api/v3/branch")]
	public partial class exportBranchOpeningHoursUpcoming
	{

		private string mondayField;

		private string tuesdayField;

		private string wednesdayField;

		private string thursdayField;

		private string fridayField;

		private string saturdayField;

		private object sundayField;

		private System.DateTime startDateField;

		/// <remarks/>
		public string monday
		{
			get
			{
				return this.mondayField;
			}
			set
			{
				this.mondayField = value;
			}
		}

		/// <remarks/>
		public string tuesday
		{
			get
			{
				return this.tuesdayField;
			}
			set
			{
				this.tuesdayField = value;
			}
		}

		/// <remarks/>
		public string wednesday
		{
			get
			{
				return this.wednesdayField;
			}
			set
			{
				this.wednesdayField = value;
			}
		}

		/// <remarks/>
		public string thursday
		{
			get
			{
				return this.thursdayField;
			}
			set
			{
				this.thursdayField = value;
			}
		}

		/// <remarks/>
		public string friday
		{
			get
			{
				return this.fridayField;
			}
			set
			{
				this.fridayField = value;
			}
		}

		/// <remarks/>
		public string saturday
		{
			get
			{
				return this.saturdayField;
			}
			set
			{
				this.saturdayField = value;
			}
		}

		/// <remarks/>
		public object sunday
		{
			get
			{
				return this.sundayField;
			}
			set
			{
				this.sundayField = value;
			}
		}

		/// <remarks/>
		[System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
		public System.DateTime startDate
		{
			get
			{
				return this.startDateField;
			}
			set
			{
				this.startDateField = value;
			}
		}
	}

	/// <remarks/>
	[System.SerializableAttribute()]
	[System.ComponentModel.DesignerCategoryAttribute("code")]
	[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.zasilkovna.cz/api/v3/branch")]
	public partial class exportBranchOpeningHoursException
	{

		private System.DateTime dateField;

		private string hoursField;

		/// <remarks/>
		[System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
		public System.DateTime date
		{
			get
			{
				return this.dateField;
			}
			set
			{
				this.dateField = value;
			}
		}

		/// <remarks/>
		public string hours
		{
			get
			{
				return this.hoursField;
			}
			set
			{
				this.hoursField = value;
			}
		}
	}


}
