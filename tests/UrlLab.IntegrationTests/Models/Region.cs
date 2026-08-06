#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Region")]
	public class Region: BaseModel {

		#region Schema Columns

		[SchemaProperty("CreatedOn")]
		public DateTime CreatedOn { get; set; }

		[SchemaProperty("CreatedBy")]
		public Guid CreatedById { get; set; }

		[LookupProperty("CreatedBy")]
		public virtual Contact CreatedBy { get; set; }

		[SchemaProperty("ModifiedOn")]
		public DateTime ModifiedOn { get; set; }

		[SchemaProperty("ModifiedBy")]
		public Guid ModifiedById { get; set; }

		[LookupProperty("ModifiedBy")]
		public virtual Contact ModifiedBy { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("Country")]
		public Guid CountryId { get; set; }

		[LookupProperty("Country")]
		public virtual Country Country { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("TimeZone")]
		public Guid TimeZoneId { get; set; }

		[LookupProperty("TimeZone")]
		public virtual TimeZone TimeZone { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountAddress by column RegionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAddress">See more about the AccountAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAddress.RegionId))]
		public virtual List<AccountAddress> CollectionOfAccountAddressByRegion { get; set; }

		/// <summary>
		/// Collection of Account by column RegionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.RegionId))]
		public virtual List<Account> CollectionOfAccountByRegion { get; set; }

		/// <summary>
		/// Collection of BaseAddress by column RegionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseAddress">See more about the BaseAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseAddress.RegionId))]
		public virtual List<BaseAddress> CollectionOfBaseAddressByRegion { get; set; }

		/// <summary>
		/// Collection of City by column RegionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.City">See more about the City model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.City.RegionId))]
		public virtual List<City> CollectionOfCityByRegion { get; set; }

		/// <summary>
		/// Collection of ContactAddress by column RegionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAddress">See more about the ContactAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAddress.RegionId))]
		public virtual List<ContactAddress> CollectionOfContactAddressByRegion { get; set; }

		/// <summary>
		/// Collection of Contact by column RegionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.RegionId))]
		public virtual List<Contact> CollectionOfContactByRegion { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
