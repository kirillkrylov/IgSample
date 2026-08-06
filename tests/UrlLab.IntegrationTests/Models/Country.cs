#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Country")]
	public class Country: BaseModel {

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

		[SchemaProperty("Image")]
		public string Image { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("BillingInfo")]
		public string BillingInfo { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("TimeZone")]
		public Guid TimeZoneId { get; set; }

		[LookupProperty("TimeZone")]
		public virtual TimeZone TimeZone { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		/// <summary>
		/// ISO 3166-1 alpha-2
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Alpha2Code")]
		public string Alpha2Code { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountAddress by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAddress">See more about the AccountAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAddress.CountryId))]
		public virtual List<AccountAddress> CollectionOfAccountAddressByCountry { get; set; }

		/// <summary>
		/// Collection of AccountBillingInfo by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountBillingInfo">See more about the AccountBillingInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountBillingInfo.CountryId))]
		public virtual List<AccountBillingInfo> CollectionOfAccountBillingInfoByCountry { get; set; }

		/// <summary>
		/// Collection of Account by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.CountryId))]
		public virtual List<Account> CollectionOfAccountByCountry { get; set; }

		/// <summary>
		/// Collection of AccountOwnership by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountOwnership">See more about the AccountOwnership model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountOwnership.CountryId))]
		public virtual List<AccountOwnership> CollectionOfAccountOwnershipByCountry { get; set; }

		/// <summary>
		/// Collection of BaseAddress by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseAddress">See more about the BaseAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseAddress.CountryId))]
		public virtual List<BaseAddress> CollectionOfBaseAddressByCountry { get; set; }

		/// <summary>
		/// Collection of City by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.City">See more about the City model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.City.CountryId))]
		public virtual List<City> CollectionOfCityByCountry { get; set; }

		/// <summary>
		/// Collection of ContactAddress by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAddress">See more about the ContactAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAddress.CountryId))]
		public virtual List<ContactAddress> CollectionOfContactAddressByCountry { get; set; }

		/// <summary>
		/// Collection of Contact by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.CountryId))]
		public virtual List<Contact> CollectionOfContactByCountry { get; set; }

		/// <summary>
		/// Collection of DialingCode by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DialingCode">See more about the DialingCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DialingCode.CountryId))]
		public virtual List<DialingCode> CollectionOfDialingCodeByCountry { get; set; }

		/// <summary>
		/// Collection of Region by column CountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Region">See more about the Region model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Region.CountryId))]
		public virtual List<Region> CollectionOfRegionByCountry { get; set; }

		/// <summary>
		/// Collection of UsrVendorRequirementRule by column UsrCountryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorRequirementRule">See more about the UsrVendorRequirementRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorRequirementRule.UsrCountryId))]
		public virtual List<UsrVendorRequirementRule> CollectionOfUsrVendorRequirementRuleByUsrCountry { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
