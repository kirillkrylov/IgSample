#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Contact")]
	public class Contact: BaseModel {

		#region Schema Columns

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Dear")]
		public string Dear { get; set; }

		[SchemaProperty("SalutationType")]
		public Guid SalutationTypeId { get; set; }

		[LookupProperty("SalutationType")]
		public virtual ContactSalutationType SalutationType { get; set; }

		[SchemaProperty("Gender")]
		public Guid GenderId { get; set; }

		[LookupProperty("Gender")]
		public virtual Gender Gender { get; set; }

		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		[SchemaProperty("DecisionRole")]
		public Guid DecisionRoleId { get; set; }

		[LookupProperty("DecisionRole")]
		public virtual ContactDecisionRole DecisionRole { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual ContactType Type { get; set; }

		[SchemaProperty("Job")]
		public Guid JobId { get; set; }

		[LookupProperty("Job")]
		public virtual Job Job { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("JobTitle")]
		public string JobTitle { get; set; }

		[SchemaProperty("Department")]
		public Guid DepartmentId { get; set; }

		[LookupProperty("Department")]
		public virtual Department Department { get; set; }

		[SchemaProperty("BirthDate")]
		public DateTime BirthDate { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Phone")]
		public string Phone { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MobilePhone")]
		public string MobilePhone { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HomePhone")]
		public string HomePhone { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Skype")]
		public string Skype { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Email")]
		public string Email { get; set; }

		[SchemaProperty("AddressType")]
		public Guid AddressTypeId { get; set; }

		[LookupProperty("AddressType")]
		public virtual AddressType AddressType { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Address")]
		public string Address { get; set; }

		[SchemaProperty("City")]
		public Guid CityId { get; set; }

		[LookupProperty("City")]
		public virtual City City { get; set; }

		[SchemaProperty("Region")]
		public Guid RegionId { get; set; }

		[LookupProperty("Region")]
		public virtual Region Region { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Zip")]
		public string Zip { get; set; }

		[SchemaProperty("Country")]
		public Guid CountryId { get; set; }

		[LookupProperty("Country")]
		public virtual Country Country { get; set; }

		[SchemaProperty("DoNotUseEmail")]
		public bool DoNotUseEmail { get; set; }

		[SchemaProperty("DoNotUseCall")]
		public bool DoNotUseCall { get; set; }

		[SchemaProperty("DoNotUseFax")]
		public bool DoNotUseFax { get; set; }

		[SchemaProperty("DoNotUseSms")]
		public bool DoNotUseSms { get; set; }

		[SchemaProperty("DoNotUseMail")]
		public bool DoNotUseMail { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Facebook")]
		public string Facebook { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LinkedIn")]
		public string LinkedIn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Twitter")]
		public string Twitter { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FacebookId")]
		public string FacebookId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LinkedInId")]
		public string LinkedInId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("TwitterId")]
		public string TwitterId { get; set; }

		/// <summary>
		/// Twitter Account for Data Access
		/// </summary>
		[SchemaProperty("TwitterAFDA")]
		public Guid TwitterAFDAId { get; set; }

		/// <inheritdoc cref="TwitterAFDAId"/>
		[LookupProperty("TwitterAFDA")]
		public virtual SocialAccount TwitterAFDA { get; set; }

		/// <summary>
		/// Facebook Account for Data Access
		/// </summary>
		[SchemaProperty("FacebookAFDA")]
		public Guid FacebookAFDAId { get; set; }

		/// <inheritdoc cref="FacebookAFDAId"/>
		[LookupProperty("FacebookAFDA")]
		public virtual SocialAccount FacebookAFDA { get; set; }

		/// <summary>
		/// LinkedIn Account for Data Access
		/// </summary>
		[SchemaProperty("LinkedInAFDA")]
		public Guid LinkedInAFDAId { get; set; }

		/// <inheritdoc cref="LinkedInAFDAId"/>
		[LookupProperty("LinkedInAFDA")]
		public virtual SocialAccount LinkedInAFDA { get; set; }

		[SchemaProperty("Photo")]
		public string PhotoId { get; set; }

		[LookupProperty("Photo")]
		public virtual SysImage Photo { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("GPSN")]
		public string GPSN { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("GPSE")]
		public string GPSE { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Surname")]
		public string Surname { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("GivenName")]
		public string GivenName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MiddleName")]
		public string MiddleName { get; set; }

		[SchemaProperty("Confirmed")]
		public bool Confirmed { get; set; }

		[SchemaProperty("Completeness")]
		public int Completeness { get; set; }

		[SchemaProperty("Language")]
		public Guid LanguageId { get; set; }

		[LookupProperty("Language")]
		public virtual SysLanguage Language { get; set; }

		[SchemaProperty("Age")]
		public int Age { get; set; }

		/// <summary>
		/// Is Email Confirmed
		/// </summary>
		[SchemaProperty("IsEmailConfirmed")]
		public bool IsEmailConfirmed { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AcademyURL by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AcademyURL">See more about the AcademyURL model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AcademyURL.CreatedById))]
		public virtual List<AcademyURL> CollectionOfAcademyURLByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AcademyURL by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AcademyURL">See more about the AcademyURL model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AcademyURL.ModifiedById))]
		public virtual List<AcademyURL> CollectionOfAcademyURLByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccessControlWhitelist by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccessControlWhitelist">See more about the AccessControlWhitelist model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccessControlWhitelist.CreatedById))]
		public virtual List<AccessControlWhitelist> CollectionOfAccessControlWhitelistByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccessControlWhitelist by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccessControlWhitelist">See more about the AccessControlWhitelist model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccessControlWhitelist.ModifiedById))]
		public virtual List<AccessControlWhitelist> CollectionOfAccessControlWhitelistByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountAddress by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAddress">See more about the AccountAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAddress.CreatedById))]
		public virtual List<AccountAddress> CollectionOfAccountAddressByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountAddress by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAddress">See more about the AccountAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAddress.ModifiedById))]
		public virtual List<AccountAddress> CollectionOfAccountAddressByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountAlternativeName by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAlternativeName">See more about the AccountAlternativeName model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAlternativeName.CreatedById))]
		public virtual List<AccountAlternativeName> CollectionOfAccountAlternativeNameByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountAlternativeName by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAlternativeName">See more about the AccountAlternativeName model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAlternativeName.ModifiedById))]
		public virtual List<AccountAlternativeName> CollectionOfAccountAlternativeNameByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountAnniversary by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAnniversary">See more about the AccountAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAnniversary.CreatedById))]
		public virtual List<AccountAnniversary> CollectionOfAccountAnniversaryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountAnniversary by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAnniversary">See more about the AccountAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAnniversary.ModifiedById))]
		public virtual List<AccountAnniversary> CollectionOfAccountAnniversaryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountAnnualRevenue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAnnualRevenue">See more about the AccountAnnualRevenue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAnnualRevenue.CreatedById))]
		public virtual List<AccountAnnualRevenue> CollectionOfAccountAnnualRevenueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountAnnualRevenue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAnnualRevenue">See more about the AccountAnnualRevenue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAnnualRevenue.ModifiedById))]
		public virtual List<AccountAnnualRevenue> CollectionOfAccountAnnualRevenueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountBillingInfo by column AccountManagerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountBillingInfo">See more about the AccountBillingInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountBillingInfo.AccountManagerId))]
		public virtual List<AccountBillingInfo> CollectionOfAccountBillingInfoByAccountManager { get; set; }

		/// <summary>
		/// Collection of AccountBillingInfo by column ChiefAccountantId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountBillingInfo">See more about the AccountBillingInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountBillingInfo.ChiefAccountantId))]
		public virtual List<AccountBillingInfo> CollectionOfAccountBillingInfoByChiefAccountant { get; set; }

		/// <summary>
		/// Collection of AccountBillingInfo by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountBillingInfo">See more about the AccountBillingInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountBillingInfo.CreatedById))]
		public virtual List<AccountBillingInfo> CollectionOfAccountBillingInfoByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountBillingInfo by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountBillingInfo">See more about the AccountBillingInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountBillingInfo.ModifiedById))]
		public virtual List<AccountBillingInfo> CollectionOfAccountBillingInfoByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Account by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.CreatedById))]
		public virtual List<Account> CollectionOfAccountByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Account by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.ModifiedById))]
		public virtual List<Account> CollectionOfAccountByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Account by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.OwnerId))]
		public virtual List<Account> CollectionOfAccountByOwner { get; set; }

		/// <summary>
		/// Collection of Account by column PrimaryContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.PrimaryContactId))]
		public virtual List<Account> CollectionOfAccountByPrimaryContact { get; set; }

		/// <summary>
		/// Collection of AccountCategory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountCategory">See more about the AccountCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountCategory.CreatedById))]
		public virtual List<AccountCategory> CollectionOfAccountCategoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountCategory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountCategory">See more about the AccountCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountCategory.ModifiedById))]
		public virtual List<AccountCategory> CollectionOfAccountCategoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountCommunication by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountCommunication">See more about the AccountCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountCommunication.CreatedById))]
		public virtual List<AccountCommunication> CollectionOfAccountCommunicationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountCommunication by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountCommunication">See more about the AccountCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountCommunication.ModifiedById))]
		public virtual List<AccountCommunication> CollectionOfAccountCommunicationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountDuplicate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountDuplicate">See more about the AccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountDuplicate.CreatedById))]
		public virtual List<AccountDuplicate> CollectionOfAccountDuplicateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountDuplicate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountDuplicate">See more about the AccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountDuplicate.ModifiedById))]
		public virtual List<AccountDuplicate> CollectionOfAccountDuplicateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountEmployeesNumber by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountEmployeesNumber">See more about the AccountEmployeesNumber model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountEmployeesNumber.CreatedById))]
		public virtual List<AccountEmployeesNumber> CollectionOfAccountEmployeesNumberByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountEmployeesNumber by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountEmployeesNumber">See more about the AccountEmployeesNumber model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountEmployeesNumber.ModifiedById))]
		public virtual List<AccountEmployeesNumber> CollectionOfAccountEmployeesNumberByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountEnrichedData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountEnrichedData">See more about the AccountEnrichedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountEnrichedData.CreatedById))]
		public virtual List<AccountEnrichedData> CollectionOfAccountEnrichedDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountEnrichedData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountEnrichedData">See more about the AccountEnrichedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountEnrichedData.ModifiedById))]
		public virtual List<AccountEnrichedData> CollectionOfAccountEnrichedDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFile">See more about the AccountFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFile.CreatedById))]
		public virtual List<AccountFile> CollectionOfAccountFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFile">See more about the AccountFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFile.LockedById))]
		public virtual List<AccountFile> CollectionOfAccountFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of AccountFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFile">See more about the AccountFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFile.ModifiedById))]
		public virtual List<AccountFile> CollectionOfAccountFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFolder">See more about the AccountFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFolder.CreatedById))]
		public virtual List<AccountFolder> CollectionOfAccountFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFolder">See more about the AccountFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFolder.ModifiedById))]
		public virtual List<AccountFolder> CollectionOfAccountFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountIndustry by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountIndustry">See more about the AccountIndustry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountIndustry.CreatedById))]
		public virtual List<AccountIndustry> CollectionOfAccountIndustryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountIndustry by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountIndustry">See more about the AccountIndustry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountIndustry.ModifiedById))]
		public virtual List<AccountIndustry> CollectionOfAccountIndustryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountInFolder">See more about the AccountInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountInFolder.CreatedById))]
		public virtual List<AccountInFolder> CollectionOfAccountInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountInFolder">See more about the AccountInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountInFolder.ModifiedById))]
		public virtual List<AccountInFolder> CollectionOfAccountInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountInTag">See more about the AccountInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountInTag.CreatedById))]
		public virtual List<AccountInTag> CollectionOfAccountInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountInTag">See more about the AccountInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountInTag.ModifiedById))]
		public virtual List<AccountInTag> CollectionOfAccountInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountOrganizationChart by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountOrganizationChart">See more about the AccountOrganizationChart model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountOrganizationChart.CreatedById))]
		public virtual List<AccountOrganizationChart> CollectionOfAccountOrganizationChartByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountOrganizationChart by column ManagerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountOrganizationChart">See more about the AccountOrganizationChart model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountOrganizationChart.ManagerId))]
		public virtual List<AccountOrganizationChart> CollectionOfAccountOrganizationChartByManager { get; set; }

		/// <summary>
		/// Collection of AccountOrganizationChart by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountOrganizationChart">See more about the AccountOrganizationChart model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountOrganizationChart.ModifiedById))]
		public virtual List<AccountOrganizationChart> CollectionOfAccountOrganizationChartByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountOwnership by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountOwnership">See more about the AccountOwnership model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountOwnership.CreatedById))]
		public virtual List<AccountOwnership> CollectionOfAccountOwnershipByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountOwnership by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountOwnership">See more about the AccountOwnership model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountOwnership.ModifiedById))]
		public virtual List<AccountOwnership> CollectionOfAccountOwnershipByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountTag">See more about the AccountTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountTag.CreatedById))]
		public virtual List<AccountTag> CollectionOfAccountTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountTag">See more about the AccountTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountTag.ModifiedById))]
		public virtual List<AccountTag> CollectionOfAccountTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AccountType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountType">See more about the AccountType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountType.CreatedById))]
		public virtual List<AccountType> CollectionOfAccountTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AccountType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountType">See more about the AccountType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountType.ModifiedById))]
		public virtual List<AccountType> CollectionOfAccountTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActiveUsersStatistics by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActiveUsersStatistics">See more about the ActiveUsersStatistics model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActiveUsersStatistics.CreatedById))]
		public virtual List<ActiveUsersStatistics> CollectionOfActiveUsersStatisticsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActiveUsersStatistics by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActiveUsersStatistics">See more about the ActiveUsersStatistics model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActiveUsersStatistics.ModifiedById))]
		public virtual List<ActiveUsersStatistics> CollectionOfActiveUsersStatisticsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Activity by column AuthorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.AuthorId))]
		public virtual List<Activity> CollectionOfActivityByAuthor { get; set; }

		/// <summary>
		/// Collection of Activity by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.ContactId))]
		public virtual List<Activity> CollectionOfActivityByContact { get; set; }

		/// <summary>
		/// Collection of Activity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.CreatedById))]
		public virtual List<Activity> CollectionOfActivityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Activity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.ModifiedById))]
		public virtual List<Activity> CollectionOfActivityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Activity by column OrganizerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.OrganizerId))]
		public virtual List<Activity> CollectionOfActivityByOrganizer { get; set; }

		/// <summary>
		/// Collection of Activity by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.OwnerId))]
		public virtual List<Activity> CollectionOfActivityByOwner { get; set; }

		/// <summary>
		/// Collection of Activity by column SenderContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.SenderContactId))]
		public virtual List<Activity> CollectionOfActivityBySenderContact { get; set; }

		/// <summary>
		/// Collection of ActivityCategory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCategory">See more about the ActivityCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCategory.CreatedById))]
		public virtual List<ActivityCategory> CollectionOfActivityCategoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityCategory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCategory">See more about the ActivityCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCategory.ModifiedById))]
		public virtual List<ActivityCategory> CollectionOfActivityCategoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityCategoryResultEntry by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCategoryResultEntry">See more about the ActivityCategoryResultEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCategoryResultEntry.CreatedById))]
		public virtual List<ActivityCategoryResultEntry> CollectionOfActivityCategoryResultEntryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityCategoryResultEntry by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCategoryResultEntry">See more about the ActivityCategoryResultEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCategoryResultEntry.ModifiedById))]
		public virtual List<ActivityCategoryResultEntry> CollectionOfActivityCategoryResultEntryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityCorrespondence by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCorrespondence">See more about the ActivityCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCorrespondence.CreatedById))]
		public virtual List<ActivityCorrespondence> CollectionOfActivityCorrespondenceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityCorrespondence by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCorrespondence">See more about the ActivityCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCorrespondence.ModifiedById))]
		public virtual List<ActivityCorrespondence> CollectionOfActivityCorrespondenceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFile">See more about the ActivityFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFile.CreatedById))]
		public virtual List<ActivityFile> CollectionOfActivityFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFile">See more about the ActivityFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFile.LockedById))]
		public virtual List<ActivityFile> CollectionOfActivityFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of ActivityFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFile">See more about the ActivityFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFile.ModifiedById))]
		public virtual List<ActivityFile> CollectionOfActivityFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFolder">See more about the ActivityFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFolder.CreatedById))]
		public virtual List<ActivityFolder> CollectionOfActivityFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFolder">See more about the ActivityFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFolder.ModifiedById))]
		public virtual List<ActivityFolder> CollectionOfActivityFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityInFolder">See more about the ActivityInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityInFolder.CreatedById))]
		public virtual List<ActivityInFolder> CollectionOfActivityInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityInFolder">See more about the ActivityInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityInFolder.ModifiedById))]
		public virtual List<ActivityInFolder> CollectionOfActivityInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityInTag">See more about the ActivityInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityInTag.CreatedById))]
		public virtual List<ActivityInTag> CollectionOfActivityInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityInTag">See more about the ActivityInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityInTag.ModifiedById))]
		public virtual List<ActivityInTag> CollectionOfActivityInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityParticipant by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityParticipant">See more about the ActivityParticipant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityParticipant.CreatedById))]
		public virtual List<ActivityParticipant> CollectionOfActivityParticipantByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityParticipant by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityParticipant">See more about the ActivityParticipant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityParticipant.ModifiedById))]
		public virtual List<ActivityParticipant> CollectionOfActivityParticipantByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityParticipant by column ParticipantId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityParticipant">See more about the ActivityParticipant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityParticipant.ParticipantId))]
		public virtual List<ActivityParticipant> CollectionOfActivityParticipantByParticipant { get; set; }

		/// <summary>
		/// Collection of ActivityParticipantRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityParticipantRole">See more about the ActivityParticipantRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityParticipantRole.CreatedById))]
		public virtual List<ActivityParticipantRole> CollectionOfActivityParticipantRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityParticipantRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityParticipantRole">See more about the ActivityParticipantRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityParticipantRole.ModifiedById))]
		public virtual List<ActivityParticipantRole> CollectionOfActivityParticipantRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityPriority by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityPriority">See more about the ActivityPriority model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityPriority.CreatedById))]
		public virtual List<ActivityPriority> CollectionOfActivityPriorityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityPriority by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityPriority">See more about the ActivityPriority model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityPriority.ModifiedById))]
		public virtual List<ActivityPriority> CollectionOfActivityPriorityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityResult by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityResult">See more about the ActivityResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityResult.CreatedById))]
		public virtual List<ActivityResult> CollectionOfActivityResultByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityResult by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityResult">See more about the ActivityResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityResult.ModifiedById))]
		public virtual List<ActivityResult> CollectionOfActivityResultByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityResultCategory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityResultCategory">See more about the ActivityResultCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityResultCategory.CreatedById))]
		public virtual List<ActivityResultCategory> CollectionOfActivityResultCategoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityResultCategory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityResultCategory">See more about the ActivityResultCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityResultCategory.ModifiedById))]
		public virtual List<ActivityResultCategory> CollectionOfActivityResultCategoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityStatus">See more about the ActivityStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityStatus.CreatedById))]
		public virtual List<ActivityStatus> CollectionOfActivityStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityStatus">See more about the ActivityStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityStatus.ModifiedById))]
		public virtual List<ActivityStatus> CollectionOfActivityStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivitySynchronizer by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivitySynchronizer">See more about the ActivitySynchronizer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivitySynchronizer.CreatedById))]
		public virtual List<ActivitySynchronizer> CollectionOfActivitySynchronizerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivitySynchronizer by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivitySynchronizer">See more about the ActivitySynchronizer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivitySynchronizer.ModifiedById))]
		public virtual List<ActivitySynchronizer> CollectionOfActivitySynchronizerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivitySyncSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivitySyncSettings">See more about the ActivitySyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivitySyncSettings.CreatedById))]
		public virtual List<ActivitySyncSettings> CollectionOfActivitySyncSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivitySyncSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivitySyncSettings">See more about the ActivitySyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivitySyncSettings.ModifiedById))]
		public virtual List<ActivitySyncSettings> CollectionOfActivitySyncSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityTag">See more about the ActivityTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityTag.CreatedById))]
		public virtual List<ActivityTag> CollectionOfActivityTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityTag">See more about the ActivityTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityTag.ModifiedById))]
		public virtual List<ActivityTag> CollectionOfActivityTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityType">See more about the ActivityType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityType.CreatedById))]
		public virtual List<ActivityType> CollectionOfActivityTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityType">See more about the ActivityType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityType.ModifiedById))]
		public virtual List<ActivityType> CollectionOfActivityTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ActivityTypeStatusEntry by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityTypeStatusEntry">See more about the ActivityTypeStatusEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityTypeStatusEntry.CreatedById))]
		public virtual List<ActivityTypeStatusEntry> CollectionOfActivityTypeStatusEntryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ActivityTypeStatusEntry by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityTypeStatusEntry">See more about the ActivityTypeStatusEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityTypeStatusEntry.ModifiedById))]
		public virtual List<ActivityTypeStatusEntry> CollectionOfActivityTypeStatusEntryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AdditionalParam by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AdditionalParam">See more about the AdditionalParam model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AdditionalParam.CreatedById))]
		public virtual List<AdditionalParam> CollectionOfAdditionalParamByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AdditionalParam by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AdditionalParam">See more about the AdditionalParam model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AdditionalParam.ModifiedById))]
		public virtual List<AdditionalParam> CollectionOfAdditionalParamByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AddressType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AddressType">See more about the AddressType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AddressType.CreatedById))]
		public virtual List<AddressType> CollectionOfAddressTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AddressType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AddressType">See more about the AddressType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AddressType.ModifiedById))]
		public virtual List<AddressType> CollectionOfAddressTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AdminUnitFeatureState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AdminUnitFeatureState">See more about the AdminUnitFeatureState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AdminUnitFeatureState.CreatedById))]
		public virtual List<AdminUnitFeatureState> CollectionOfAdminUnitFeatureStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AdminUnitFeatureState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AdminUnitFeatureState">See more about the AdminUnitFeatureState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AdminUnitFeatureState.ModifiedById))]
		public virtual List<AdminUnitFeatureState> CollectionOfAdminUnitFeatureStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AIManagement by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AIManagement">See more about the AIManagement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AIManagement.CreatedById))]
		public virtual List<AIManagement> CollectionOfAIManagementByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AIManagement by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AIManagement">See more about the AIManagement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AIManagement.ModifiedById))]
		public virtual List<AIManagement> CollectionOfAIManagementByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AIPlatformEntityEvents by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AIPlatformEntityEvents">See more about the AIPlatformEntityEvents model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AIPlatformEntityEvents.CreatedById))]
		public virtual List<AIPlatformEntityEvents> CollectionOfAIPlatformEntityEventsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AIPlatformEntityEvents by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AIPlatformEntityEvents">See more about the AIPlatformEntityEvents model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AIPlatformEntityEvents.ModifiedById))]
		public virtual List<AIPlatformEntityEvents> CollectionOfAIPlatformEntityEventsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AnniversaryType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AnniversaryType">See more about the AnniversaryType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AnniversaryType.CreatedById))]
		public virtual List<AnniversaryType> CollectionOfAnniversaryTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AnniversaryType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AnniversaryType">See more about the AnniversaryType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AnniversaryType.ModifiedById))]
		public virtual List<AnniversaryType> CollectionOfAnniversaryTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AppFeature by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AppFeature">See more about the AppFeature model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AppFeature.CreatedById))]
		public virtual List<AppFeature> CollectionOfAppFeatureByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AppFeature by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AppFeature">See more about the AppFeature model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AppFeature.ModifiedById))]
		public virtual List<AppFeature> CollectionOfAppFeatureByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AppFeatureState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AppFeatureState">See more about the AppFeatureState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AppFeatureState.CreatedById))]
		public virtual List<AppFeatureState> CollectionOfAppFeatureStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AppFeatureState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AppFeatureState">See more about the AppFeatureState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AppFeatureState.ModifiedById))]
		public virtual List<AppFeatureState> CollectionOfAppFeatureStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ApplicationMainMenu by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationMainMenu">See more about the ApplicationMainMenu model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationMainMenu.CreatedById))]
		public virtual List<ApplicationMainMenu> CollectionOfApplicationMainMenuByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ApplicationMainMenu by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationMainMenu">See more about the ApplicationMainMenu model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationMainMenu.ModifiedById))]
		public virtual List<ApplicationMainMenu> CollectionOfApplicationMainMenuByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ApplySession by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplySession">See more about the ApplySession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplySession.CreatedById))]
		public virtual List<ApplySession> CollectionOfApplySessionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ApplySession by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplySession">See more about the ApplySession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplySession.ModifiedById))]
		public virtual List<ApplySession> CollectionOfApplySessionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ApplyTranslationParameters by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplyTranslationParameters">See more about the ApplyTranslationParameters model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplyTranslationParameters.CreatedById))]
		public virtual List<ApplyTranslationParameters> CollectionOfApplyTranslationParametersByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ApplyTranslationParameters by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplyTranslationParameters">See more about the ApplyTranslationParameters model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplyTranslationParameters.ModifiedById))]
		public virtual List<ApplyTranslationParameters> CollectionOfApplyTranslationParametersByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Attribute by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Attribute">See more about the Attribute model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Attribute.CreatedById))]
		public virtual List<Attribute> CollectionOfAttributeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Attribute by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Attribute">See more about the Attribute model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Attribute.ModifiedById))]
		public virtual List<Attribute> CollectionOfAttributeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AttributeReferenceSchema by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AttributeReferenceSchema">See more about the AttributeReferenceSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AttributeReferenceSchema.CreatedById))]
		public virtual List<AttributeReferenceSchema> CollectionOfAttributeReferenceSchemaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AttributeReferenceSchema by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AttributeReferenceSchema">See more about the AttributeReferenceSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AttributeReferenceSchema.ModifiedById))]
		public virtual List<AttributeReferenceSchema> CollectionOfAttributeReferenceSchemaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AttributeValue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AttributeValue">See more about the AttributeValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AttributeValue.CreatedById))]
		public virtual List<AttributeValue> CollectionOfAttributeValueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AttributeValue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AttributeValue">See more about the AttributeValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AttributeValue.ModifiedById))]
		public virtual List<AttributeValue> CollectionOfAttributeValueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of AzureOpenAIModel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AzureOpenAIModel">See more about the AzureOpenAIModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AzureOpenAIModel.CreatedById))]
		public virtual List<AzureOpenAIModel> CollectionOfAzureOpenAIModelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of AzureOpenAIModel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AzureOpenAIModel">See more about the AzureOpenAIModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AzureOpenAIModel.ModifiedById))]
		public virtual List<AzureOpenAIModel> CollectionOfAzureOpenAIModelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseAddress by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseAddress">See more about the BaseAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseAddress.CreatedById))]
		public virtual List<BaseAddress> CollectionOfBaseAddressByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseAddress by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseAddress">See more about the BaseAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseAddress.ModifiedById))]
		public virtual List<BaseAddress> CollectionOfBaseAddressByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseAnniversary by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseAnniversary">See more about the BaseAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseAnniversary.CreatedById))]
		public virtual List<BaseAnniversary> CollectionOfBaseAnniversaryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseAnniversary by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseAnniversary">See more about the BaseAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseAnniversary.ModifiedById))]
		public virtual List<BaseAnniversary> CollectionOfBaseAnniversaryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseCodeImageLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCodeImageLookup">See more about the BaseCodeImageLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCodeImageLookup.CreatedById))]
		public virtual List<BaseCodeImageLookup> CollectionOfBaseCodeImageLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseCodeImageLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCodeImageLookup">See more about the BaseCodeImageLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCodeImageLookup.ModifiedById))]
		public virtual List<BaseCodeImageLookup> CollectionOfBaseCodeImageLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseCodeLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCodeLookup">See more about the BaseCodeLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCodeLookup.CreatedById))]
		public virtual List<BaseCodeLookup> CollectionOfBaseCodeLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseCodeLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCodeLookup">See more about the BaseCodeLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCodeLookup.ModifiedById))]
		public virtual List<BaseCodeLookup> CollectionOfBaseCodeLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseCommunication by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCommunication">See more about the BaseCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCommunication.CreatedById))]
		public virtual List<BaseCommunication> CollectionOfBaseCommunicationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseCommunication by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCommunication">See more about the BaseCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCommunication.ModifiedById))]
		public virtual List<BaseCommunication> CollectionOfBaseCommunicationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseCopilotIntent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCopilotIntent">See more about the BaseCopilotIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCopilotIntent.CreatedById))]
		public virtual List<BaseCopilotIntent> CollectionOfBaseCopilotIntentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseCopilotIntent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCopilotIntent">See more about the BaseCopilotIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCopilotIntent.ModifiedById))]
		public virtual List<BaseCopilotIntent> CollectionOfBaseCopilotIntentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseEnrichedData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEnrichedData">See more about the BaseEnrichedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEnrichedData.CreatedById))]
		public virtual List<BaseEnrichedData> CollectionOfBaseEnrichedDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseEnrichedData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEnrichedData">See more about the BaseEnrichedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEnrichedData.ModifiedById))]
		public virtual List<BaseEnrichedData> CollectionOfBaseEnrichedDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntity">See more about the BaseEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntity.CreatedById))]
		public virtual List<BaseEntity> CollectionOfBaseEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntity">See more about the BaseEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntity.ModifiedById))]
		public virtual List<BaseEntity> CollectionOfBaseEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntityInStage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityInStage">See more about the BaseEntityInStage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityInStage.CreatedById))]
		public virtual List<BaseEntityInStage> CollectionOfBaseEntityInStageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntityInStage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityInStage">See more about the BaseEntityInStage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityInStage.ModifiedById))]
		public virtual List<BaseEntityInStage> CollectionOfBaseEntityInStageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntityInStage by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityInStage">See more about the BaseEntityInStage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityInStage.OwnerId))]
		public virtual List<BaseEntityInStage> CollectionOfBaseEntityInStageByOwner { get; set; }

		/// <summary>
		/// Collection of BaseEntityInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityInTag">See more about the BaseEntityInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityInTag.CreatedById))]
		public virtual List<BaseEntityInTag> CollectionOfBaseEntityInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntityInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityInTag">See more about the BaseEntityInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityInTag.ModifiedById))]
		public virtual List<BaseEntityInTag> CollectionOfBaseEntityInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntityNotes by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityNotes">See more about the BaseEntityNotes model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityNotes.CreatedById))]
		public virtual List<BaseEntityNotes> CollectionOfBaseEntityNotesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntityNotes by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityNotes">See more about the BaseEntityNotes model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityNotes.ModifiedById))]
		public virtual List<BaseEntityNotes> CollectionOfBaseEntityNotesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntityWithPosition by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityWithPosition">See more about the BaseEntityWithPosition model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityWithPosition.CreatedById))]
		public virtual List<BaseEntityWithPosition> CollectionOfBaseEntityWithPositionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseEntityWithPosition by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityWithPosition">See more about the BaseEntityWithPosition model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityWithPosition.ModifiedById))]
		public virtual List<BaseEntityWithPosition> CollectionOfBaseEntityWithPositionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseFolder">See more about the BaseFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseFolder.CreatedById))]
		public virtual List<BaseFolder> CollectionOfBaseFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseFolder">See more about the BaseFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseFolder.ModifiedById))]
		public virtual List<BaseFolder> CollectionOfBaseFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseHierarchicalLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseHierarchicalLookup">See more about the BaseHierarchicalLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseHierarchicalLookup.CreatedById))]
		public virtual List<BaseHierarchicalLookup> CollectionOfBaseHierarchicalLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseHierarchicalLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseHierarchicalLookup">See more about the BaseHierarchicalLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseHierarchicalLookup.ModifiedById))]
		public virtual List<BaseHierarchicalLookup> CollectionOfBaseHierarchicalLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseImageLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseImageLookup">See more about the BaseImageLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseImageLookup.CreatedById))]
		public virtual List<BaseImageLookup> CollectionOfBaseImageLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseImageLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseImageLookup">See more about the BaseImageLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseImageLookup.ModifiedById))]
		public virtual List<BaseImageLookup> CollectionOfBaseImageLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseItemInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseItemInFolder">See more about the BaseItemInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseItemInFolder.CreatedById))]
		public virtual List<BaseItemInFolder> CollectionOfBaseItemInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseItemInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseItemInFolder">See more about the BaseItemInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseItemInFolder.ModifiedById))]
		public virtual List<BaseItemInFolder> CollectionOfBaseItemInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseLczEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseLczEntity">See more about the BaseLczEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseLczEntity.CreatedById))]
		public virtual List<BaseLczEntity> CollectionOfBaseLczEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseLczEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseLczEntity">See more about the BaseLczEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseLczEntity.ModifiedById))]
		public virtual List<BaseLczEntity> CollectionOfBaseLczEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseLookup">See more about the BaseLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseLookup.CreatedById))]
		public virtual List<BaseLookup> CollectionOfBaseLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseLookup">See more about the BaseLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseLookup.ModifiedById))]
		public virtual List<BaseLookup> CollectionOfBaseLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseMessageHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseMessageHistory">See more about the BaseMessageHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseMessageHistory.CreatedById))]
		public virtual List<BaseMessageHistory> CollectionOfBaseMessageHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseMessageHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseMessageHistory">See more about the BaseMessageHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseMessageHistory.ModifiedById))]
		public virtual List<BaseMessageHistory> CollectionOfBaseMessageHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseProductEntry by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseProductEntry">See more about the BaseProductEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseProductEntry.CreatedById))]
		public virtual List<BaseProductEntry> CollectionOfBaseProductEntryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseProductEntry by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseProductEntry">See more about the BaseProductEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseProductEntry.ModifiedById))]
		public virtual List<BaseProductEntry> CollectionOfBaseProductEntryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseProductInterest by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseProductInterest">See more about the BaseProductInterest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseProductInterest.CreatedById))]
		public virtual List<BaseProductInterest> CollectionOfBaseProductInterestByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseProductInterest by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseProductInterest">See more about the BaseProductInterest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseProductInterest.ModifiedById))]
		public virtual List<BaseProductInterest> CollectionOfBaseProductInterestByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseTag">See more about the BaseTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseTag.CreatedById))]
		public virtual List<BaseTag> CollectionOfBaseTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseTag">See more about the BaseTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseTag.ModifiedById))]
		public virtual List<BaseTag> CollectionOfBaseTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseValueLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseValueLookup">See more about the BaseValueLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseValueLookup.CreatedById))]
		public virtual List<BaseValueLookup> CollectionOfBaseValueLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseValueLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseValueLookup">See more about the BaseValueLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseValueLookup.ModifiedById))]
		public virtual List<BaseValueLookup> CollectionOfBaseValueLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseVisa by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseVisa">See more about the BaseVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseVisa.CreatedById))]
		public virtual List<BaseVisa> CollectionOfBaseVisaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BaseVisa by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseVisa">See more about the BaseVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseVisa.ModifiedById))]
		public virtual List<BaseVisa> CollectionOfBaseVisaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BaseVisa by column SetById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseVisa">See more about the BaseVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseVisa.SetById))]
		public virtual List<BaseVisa> CollectionOfBaseVisaBySetBy { get; set; }

		/// <summary>
		/// Collection of Brand by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Brand">See more about the Brand model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Brand.CreatedById))]
		public virtual List<Brand> CollectionOfBrandByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Brand by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Brand">See more about the Brand model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Brand.ModifiedById))]
		public virtual List<Brand> CollectionOfBrandByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BufferedImportEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BufferedImportEntity">See more about the BufferedImportEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BufferedImportEntity.CreatedById))]
		public virtual List<BufferedImportEntity> CollectionOfBufferedImportEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BufferedImportEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BufferedImportEntity">See more about the BufferedImportEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BufferedImportEntity.ModifiedById))]
		public virtual List<BufferedImportEntity> CollectionOfBufferedImportEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of BuildTypeEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BuildTypeEntity">See more about the BuildTypeEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BuildTypeEntity.CreatedById))]
		public virtual List<BuildTypeEntity> CollectionOfBuildTypeEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of BuildTypeEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BuildTypeEntity">See more about the BuildTypeEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BuildTypeEntity.ModifiedById))]
		public virtual List<BuildTypeEntity> CollectionOfBuildTypeEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Calendar by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Calendar">See more about the Calendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Calendar.CreatedById))]
		public virtual List<Calendar> CollectionOfCalendarByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Calendar by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Calendar">See more about the Calendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Calendar.ModifiedById))]
		public virtual List<Calendar> CollectionOfCalendarByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Call by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Call">See more about the Call model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Call.ContactId))]
		public virtual List<Call> CollectionOfCallByContact { get; set; }

		/// <summary>
		/// Collection of Call by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Call">See more about the Call model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Call.CreatedById))]
		public virtual List<Call> CollectionOfCallByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Call by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Call">See more about the Call model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Call.ModifiedById))]
		public virtual List<Call> CollectionOfCallByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CallDirection by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallDirection">See more about the CallDirection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallDirection.CreatedById))]
		public virtual List<CallDirection> CollectionOfCallDirectionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CallDirection by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallDirection">See more about the CallDirection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallDirection.ModifiedById))]
		public virtual List<CallDirection> CollectionOfCallDirectionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CallEventInbox by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallEventInbox">See more about the CallEventInbox model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallEventInbox.CreatedById))]
		public virtual List<CallEventInbox> CollectionOfCallEventInboxByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CallEventInbox by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallEventInbox">See more about the CallEventInbox model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallEventInbox.ModifiedById))]
		public virtual List<CallEventInbox> CollectionOfCallEventInboxByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CallFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFile">See more about the CallFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFile.CreatedById))]
		public virtual List<CallFile> CollectionOfCallFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CallFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFile">See more about the CallFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFile.LockedById))]
		public virtual List<CallFile> CollectionOfCallFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of CallFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFile">See more about the CallFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFile.ModifiedById))]
		public virtual List<CallFile> CollectionOfCallFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CallFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFolder">See more about the CallFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFolder.CreatedById))]
		public virtual List<CallFolder> CollectionOfCallFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CallFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFolder">See more about the CallFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFolder.ModifiedById))]
		public virtual List<CallFolder> CollectionOfCallFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CallInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallInFolder">See more about the CallInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallInFolder.CreatedById))]
		public virtual List<CallInFolder> CollectionOfCallInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CallInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallInFolder">See more about the CallInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallInFolder.ModifiedById))]
		public virtual List<CallInFolder> CollectionOfCallInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CallInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallInTag">See more about the CallInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallInTag.CreatedById))]
		public virtual List<CallInTag> CollectionOfCallInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CallInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallInTag">See more about the CallInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallInTag.ModifiedById))]
		public virtual List<CallInTag> CollectionOfCallInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CallTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallTag">See more about the CallTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallTag.CreatedById))]
		public virtual List<CallTag> CollectionOfCallTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CallTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallTag">See more about the CallTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallTag.ModifiedById))]
		public virtual List<CallTag> CollectionOfCallTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CallTopic by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallTopic">See more about the CallTopic model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallTopic.CreatedById))]
		public virtual List<CallTopic> CollectionOfCallTopicByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CallTopic by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallTopic">See more about the CallTopic model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallTopic.ModifiedById))]
		public virtual List<CallTopic> CollectionOfCallTopicByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChangeLogEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChangeLogEntity">See more about the ChangeLogEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChangeLogEntity.CreatedById))]
		public virtual List<ChangeLogEntity> CollectionOfChangeLogEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChangeLogEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChangeLogEntity">See more about the ChangeLogEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChangeLogEntity.ModifiedById))]
		public virtual List<ChangeLogEntity> CollectionOfChangeLogEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Channel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Channel">See more about the Channel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Channel.CreatedById))]
		public virtual List<Channel> CollectionOfChannelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Channel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Channel">See more about the Channel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Channel.ModifiedById))]
		public virtual List<Channel> CollectionOfChannelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChannelProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChannelProvider">See more about the ChannelProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChannelProvider.CreatedById))]
		public virtual List<ChannelProvider> CollectionOfChannelProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChannelProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChannelProvider">See more about the ChannelProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChannelProvider.ModifiedById))]
		public virtual List<ChannelProvider> CollectionOfChannelProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChartAggregationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChartAggregationType">See more about the ChartAggregationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChartAggregationType.CreatedById))]
		public virtual List<ChartAggregationType> CollectionOfChartAggregationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChartAggregationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChartAggregationType">See more about the ChartAggregationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChartAggregationType.ModifiedById))]
		public virtual List<ChartAggregationType> CollectionOfChartAggregationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChartProperty by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChartProperty">See more about the ChartProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChartProperty.CreatedById))]
		public virtual List<ChartProperty> CollectionOfChartPropertyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChartProperty by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChartProperty">See more about the ChartProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChartProperty.ModifiedById))]
		public virtual List<ChartProperty> CollectionOfChartPropertyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChatClosureReason by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatClosureReason">See more about the ChatClosureReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatClosureReason.CreatedById))]
		public virtual List<ChatClosureReason> CollectionOfChatClosureReasonByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChatClosureReason by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatClosureReason">See more about the ChatClosureReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatClosureReason.ModifiedById))]
		public virtual List<ChatClosureReason> CollectionOfChatClosureReasonByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChatMessages by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatMessages">See more about the ChatMessages model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatMessages.CreatedById))]
		public virtual List<ChatMessages> CollectionOfChatMessagesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChatMessages by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatMessages">See more about the ChatMessages model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatMessages.ModifiedById))]
		public virtual List<ChatMessages> CollectionOfChatMessagesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChatQueue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatQueue">See more about the ChatQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatQueue.CreatedById))]
		public virtual List<ChatQueue> CollectionOfChatQueueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChatQueue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatQueue">See more about the ChatQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatQueue.ModifiedById))]
		public virtual List<ChatQueue> CollectionOfChatQueueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChatQueueOperator by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatQueueOperator">See more about the ChatQueueOperator model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatQueueOperator.CreatedById))]
		public virtual List<ChatQueueOperator> CollectionOfChatQueueOperatorByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChatQueueOperator by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatQueueOperator">See more about the ChatQueueOperator model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatQueueOperator.ModifiedById))]
		public virtual List<ChatQueueOperator> CollectionOfChatQueueOperatorByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ChunkProcessResult by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChunkProcessResult">See more about the ChunkProcessResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChunkProcessResult.CreatedById))]
		public virtual List<ChunkProcessResult> CollectionOfChunkProcessResultByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ChunkProcessResult by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChunkProcessResult">See more about the ChunkProcessResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChunkProcessResult.ModifiedById))]
		public virtual List<ChunkProcessResult> CollectionOfChunkProcessResultByModifiedBy { get; set; }

		/// <summary>
		/// Collection of City by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.City">See more about the City model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.City.CreatedById))]
		public virtual List<City> CollectionOfCityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of City by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.City">See more about the City model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.City.ModifiedById))]
		public virtual List<City> CollectionOfCityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Command by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Command">See more about the Command model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Command.CreatedById))]
		public virtual List<Command> CollectionOfCommandByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Command by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Command">See more about the Command model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Command.ModifiedById))]
		public virtual List<Command> CollectionOfCommandByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CommandParams by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CommandParams">See more about the CommandParams model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CommandParams.CreatedById))]
		public virtual List<CommandParams> CollectionOfCommandParamsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CommandParams by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CommandParams">See more about the CommandParams model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CommandParams.ModifiedById))]
		public virtual List<CommandParams> CollectionOfCommandParamsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Comment by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Comment">See more about the Comment model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Comment.ContactId))]
		public virtual List<Comment> CollectionOfCommentByContact { get; set; }

		/// <summary>
		/// Collection of Comment by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Comment">See more about the Comment model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Comment.CreatedById))]
		public virtual List<Comment> CollectionOfCommentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Comment by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Comment">See more about the Comment model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Comment.ModifiedById))]
		public virtual List<Comment> CollectionOfCommentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Communication by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Communication">See more about the Communication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Communication.CreatedById))]
		public virtual List<Communication> CollectionOfCommunicationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Communication by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Communication">See more about the Communication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Communication.ModifiedById))]
		public virtual List<Communication> CollectionOfCommunicationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CommunicationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CommunicationType">See more about the CommunicationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CommunicationType.CreatedById))]
		public virtual List<CommunicationType> CollectionOfCommunicationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CommunicationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CommunicationType">See more about the CommunicationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CommunicationType.ModifiedById))]
		public virtual List<CommunicationType> CollectionOfCommunicationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CompetitorProduct by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CompetitorProduct">See more about the CompetitorProduct model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CompetitorProduct.CreatedById))]
		public virtual List<CompetitorProduct> CollectionOfCompetitorProductByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CompetitorProduct by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CompetitorProduct">See more about the CompetitorProduct model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CompetitorProduct.ModifiedById))]
		public virtual List<CompetitorProduct> CollectionOfCompetitorProductByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CompilationHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CompilationHistory">See more about the CompilationHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CompilationHistory.CreatedById))]
		public virtual List<CompilationHistory> CollectionOfCompilationHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CompilationHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CompilationHistory">See more about the CompilationHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CompilationHistory.ModifiedById))]
		public virtual List<CompilationHistory> CollectionOfCompilationHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Completeness by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Completeness">See more about the Completeness model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Completeness.CreatedById))]
		public virtual List<Completeness> CollectionOfCompletenessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Completeness by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Completeness">See more about the Completeness model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Completeness.ModifiedById))]
		public virtual List<Completeness> CollectionOfCompletenessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CompletenessParameter by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CompletenessParameter">See more about the CompletenessParameter model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CompletenessParameter.CreatedById))]
		public virtual List<CompletenessParameter> CollectionOfCompletenessParameterByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CompletenessParameter by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CompletenessParameter">See more about the CompletenessParameter model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CompletenessParameter.ModifiedById))]
		public virtual List<CompletenessParameter> CollectionOfCompletenessParameterByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ComTypebyCommunication by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ComTypebyCommunication">See more about the ComTypebyCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ComTypebyCommunication.CreatedById))]
		public virtual List<ComTypebyCommunication> CollectionOfComTypebyCommunicationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ComTypebyCommunication by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ComTypebyCommunication">See more about the ComTypebyCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ComTypebyCommunication.ModifiedById))]
		public virtual List<ComTypebyCommunication> CollectionOfComTypebyCommunicationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ConfActivityLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfActivityLog">See more about the ConfActivityLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfActivityLog.CreatedById))]
		public virtual List<ConfActivityLog> CollectionOfConfActivityLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ConfActivityLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfActivityLog">See more about the ConfActivityLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfActivityLog.ModifiedById))]
		public virtual List<ConfActivityLog> CollectionOfConfActivityLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ConfActivityStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfActivityStatus">See more about the ConfActivityStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfActivityStatus.CreatedById))]
		public virtual List<ConfActivityStatus> CollectionOfConfActivityStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ConfActivityStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfActivityStatus">See more about the ConfActivityStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfActivityStatus.ModifiedById))]
		public virtual List<ConfActivityStatus> CollectionOfConfActivityStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ConfElementType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfElementType">See more about the ConfElementType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfElementType.CreatedById))]
		public virtual List<ConfElementType> CollectionOfConfElementTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ConfElementType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfElementType">See more about the ConfElementType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfElementType.ModifiedById))]
		public virtual List<ConfElementType> CollectionOfConfElementTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ConfOperation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfOperation">See more about the ConfOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfOperation.CreatedById))]
		public virtual List<ConfOperation> CollectionOfConfOperationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ConfOperation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfOperation">See more about the ConfOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfOperation.ModifiedById))]
		public virtual List<ConfOperation> CollectionOfConfOperationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ConnectedOAuthClientApp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConnectedOAuthClientApp">See more about the ConnectedOAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConnectedOAuthClientApp.CreatedById))]
		public virtual List<ConnectedOAuthClientApp> CollectionOfConnectedOAuthClientAppByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ConnectedOAuthClientApp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConnectedOAuthClientApp">See more about the ConnectedOAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConnectedOAuthClientApp.ModifiedById))]
		public virtual List<ConnectedOAuthClientApp> CollectionOfConnectedOAuthClientAppByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ConnectionType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConnectionType">See more about the ConnectionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConnectionType.CreatedById))]
		public virtual List<ConnectionType> CollectionOfConnectionTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ConnectionType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConnectionType">See more about the ConnectionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConnectionType.ModifiedById))]
		public virtual List<ConnectionType> CollectionOfConnectionTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Consent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Consent">See more about the Consent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Consent.CreatedById))]
		public virtual List<Consent> CollectionOfConsentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Consent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Consent">See more about the Consent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Consent.ModifiedById))]
		public virtual List<Consent> CollectionOfConsentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactAddress by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAddress">See more about the ContactAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAddress.ContactId))]
		public virtual List<ContactAddress> CollectionOfContactAddressByContact { get; set; }

		/// <summary>
		/// Collection of ContactAddress by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAddress">See more about the ContactAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAddress.CreatedById))]
		public virtual List<ContactAddress> CollectionOfContactAddressByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactAddress by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAddress">See more about the ContactAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAddress.ModifiedById))]
		public virtual List<ContactAddress> CollectionOfContactAddressByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactAnniversary by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAnniversary">See more about the ContactAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAnniversary.ContactId))]
		public virtual List<ContactAnniversary> CollectionOfContactAnniversaryByContact { get; set; }

		/// <summary>
		/// Collection of ContactAnniversary by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAnniversary">See more about the ContactAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAnniversary.CreatedById))]
		public virtual List<ContactAnniversary> CollectionOfContactAnniversaryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactAnniversary by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAnniversary">See more about the ContactAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAnniversary.ModifiedById))]
		public virtual List<ContactAnniversary> CollectionOfContactAnniversaryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Contact by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.CreatedById))]
		public virtual List<Contact> CollectionOfContactByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Contact by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.ModifiedById))]
		public virtual List<Contact> CollectionOfContactByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Contact by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.OwnerId))]
		public virtual List<Contact> CollectionOfContactByOwner { get; set; }

		/// <summary>
		/// Collection of ContactCareer by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCareer">See more about the ContactCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCareer.ContactId))]
		public virtual List<ContactCareer> CollectionOfContactCareerByContact { get; set; }

		/// <summary>
		/// Collection of ContactCareer by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCareer">See more about the ContactCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCareer.CreatedById))]
		public virtual List<ContactCareer> CollectionOfContactCareerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactCareer by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCareer">See more about the ContactCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCareer.ModifiedById))]
		public virtual List<ContactCareer> CollectionOfContactCareerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactCommunication by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCommunication">See more about the ContactCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCommunication.ContactId))]
		public virtual List<ContactCommunication> CollectionOfContactCommunicationByContact { get; set; }

		/// <summary>
		/// Collection of ContactCommunication by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCommunication">See more about the ContactCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCommunication.CreatedById))]
		public virtual List<ContactCommunication> CollectionOfContactCommunicationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactCommunication by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCommunication">See more about the ContactCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCommunication.ModifiedById))]
		public virtual List<ContactCommunication> CollectionOfContactCommunicationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactCorrespondence by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCorrespondence">See more about the ContactCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCorrespondence.ContactId))]
		public virtual List<ContactCorrespondence> CollectionOfContactCorrespondenceByContact { get; set; }

		/// <summary>
		/// Collection of ContactCorrespondence by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCorrespondence">See more about the ContactCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCorrespondence.CreatedById))]
		public virtual List<ContactCorrespondence> CollectionOfContactCorrespondenceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactCorrespondence by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCorrespondence">See more about the ContactCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCorrespondence.ModifiedById))]
		public virtual List<ContactCorrespondence> CollectionOfContactCorrespondenceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactDecisionRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactDecisionRole">See more about the ContactDecisionRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactDecisionRole.CreatedById))]
		public virtual List<ContactDecisionRole> CollectionOfContactDecisionRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactDecisionRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactDecisionRole">See more about the ContactDecisionRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactDecisionRole.ModifiedById))]
		public virtual List<ContactDecisionRole> CollectionOfContactDecisionRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactDuplicate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactDuplicate">See more about the ContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactDuplicate.CreatedById))]
		public virtual List<ContactDuplicate> CollectionOfContactDuplicateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactDuplicate by column Entity1Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactDuplicate">See more about the ContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactDuplicate.Entity1Id))]
		public virtual List<ContactDuplicate> CollectionOfContactDuplicateByEntity1 { get; set; }

		/// <summary>
		/// Collection of ContactDuplicate by column Entity2Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactDuplicate">See more about the ContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactDuplicate.Entity2Id))]
		public virtual List<ContactDuplicate> CollectionOfContactDuplicateByEntity2 { get; set; }

		/// <summary>
		/// Collection of ContactDuplicate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactDuplicate">See more about the ContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactDuplicate.ModifiedById))]
		public virtual List<ContactDuplicate> CollectionOfContactDuplicateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactFile by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFile">See more about the ContactFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFile.ContactId))]
		public virtual List<ContactFile> CollectionOfContactFileByContact { get; set; }

		/// <summary>
		/// Collection of ContactFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFile">See more about the ContactFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFile.CreatedById))]
		public virtual List<ContactFile> CollectionOfContactFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFile">See more about the ContactFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFile.LockedById))]
		public virtual List<ContactFile> CollectionOfContactFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of ContactFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFile">See more about the ContactFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFile.ModifiedById))]
		public virtual List<ContactFile> CollectionOfContactFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFolder">See more about the ContactFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFolder.CreatedById))]
		public virtual List<ContactFolder> CollectionOfContactFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFolder">See more about the ContactFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFolder.ModifiedById))]
		public virtual List<ContactFolder> CollectionOfContactFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactIdentity by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactIdentity">See more about the ContactIdentity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactIdentity.ContactId))]
		public virtual List<ContactIdentity> CollectionOfContactIdentityByContact { get; set; }

		/// <summary>
		/// Collection of ContactIdentity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactIdentity">See more about the ContactIdentity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactIdentity.CreatedById))]
		public virtual List<ContactIdentity> CollectionOfContactIdentityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactIdentity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactIdentity">See more about the ContactIdentity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactIdentity.ModifiedById))]
		public virtual List<ContactIdentity> CollectionOfContactIdentityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactInFolder by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactInFolder">See more about the ContactInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactInFolder.ContactId))]
		public virtual List<ContactInFolder> CollectionOfContactInFolderByContact { get; set; }

		/// <summary>
		/// Collection of ContactInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactInFolder">See more about the ContactInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactInFolder.CreatedById))]
		public virtual List<ContactInFolder> CollectionOfContactInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactInFolder">See more about the ContactInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactInFolder.ModifiedById))]
		public virtual List<ContactInFolder> CollectionOfContactInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactInTag">See more about the ContactInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactInTag.CreatedById))]
		public virtual List<ContactInTag> CollectionOfContactInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactInTag">See more about the ContactInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactInTag.EntityId))]
		public virtual List<ContactInTag> CollectionOfContactInTagByEntity { get; set; }

		/// <summary>
		/// Collection of ContactInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactInTag">See more about the ContactInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactInTag.ModifiedById))]
		public virtual List<ContactInTag> CollectionOfContactInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactSalutationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactSalutationType">See more about the ContactSalutationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactSalutationType.CreatedById))]
		public virtual List<ContactSalutationType> CollectionOfContactSalutationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactSalutationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactSalutationType">See more about the ContactSalutationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactSalutationType.ModifiedById))]
		public virtual List<ContactSalutationType> CollectionOfContactSalutationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactsProductInterest by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactsProductInterest">See more about the ContactsProductInterest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactsProductInterest.ContactId))]
		public virtual List<ContactsProductInterest> CollectionOfContactsProductInterestByContact { get; set; }

		/// <summary>
		/// Collection of ContactsProductInterest by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactsProductInterest">See more about the ContactsProductInterest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactsProductInterest.CreatedById))]
		public virtual List<ContactsProductInterest> CollectionOfContactsProductInterestByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactsProductInterest by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactsProductInterest">See more about the ContactsProductInterest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactsProductInterest.ModifiedById))]
		public virtual List<ContactsProductInterest> CollectionOfContactsProductInterestByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactSyncSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactSyncSettings">See more about the ContactSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactSyncSettings.CreatedById))]
		public virtual List<ContactSyncSettings> CollectionOfContactSyncSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactSyncSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactSyncSettings">See more about the ContactSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactSyncSettings.ModifiedById))]
		public virtual List<ContactSyncSettings> CollectionOfContactSyncSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactTag">See more about the ContactTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactTag.CreatedById))]
		public virtual List<ContactTag> CollectionOfContactTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactTag">See more about the ContactTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactTag.ModifiedById))]
		public virtual List<ContactTag> CollectionOfContactTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContactType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactType">See more about the ContactType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactType.CreatedById))]
		public virtual List<ContactType> CollectionOfContactTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContactType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactType">See more about the ContactType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactType.ModifiedById))]
		public virtual List<ContactType> CollectionOfContactTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlock by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlock">See more about the ContentBlock model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlock.CreatedById))]
		public virtual List<ContentBlock> CollectionOfContentBlockByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlock by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlock">See more about the ContentBlock model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlock.ModifiedById))]
		public virtual List<ContentBlock> CollectionOfContentBlockByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlockFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockFile">See more about the ContentBlockFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockFile.CreatedById))]
		public virtual List<ContentBlockFile> CollectionOfContentBlockFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlockFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockFile">See more about the ContentBlockFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockFile.LockedById))]
		public virtual List<ContentBlockFile> CollectionOfContentBlockFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlockFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockFile">See more about the ContentBlockFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockFile.ModifiedById))]
		public virtual List<ContentBlockFile> CollectionOfContentBlockFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlockInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockInTag">See more about the ContentBlockInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockInTag.CreatedById))]
		public virtual List<ContentBlockInTag> CollectionOfContentBlockInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlockInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockInTag">See more about the ContentBlockInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockInTag.ModifiedById))]
		public virtual List<ContentBlockInTag> CollectionOfContentBlockInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlockTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockTag">See more about the ContentBlockTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockTag.CreatedById))]
		public virtual List<ContentBlockTag> CollectionOfContentBlockTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContentBlockTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockTag">See more about the ContentBlockTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockTag.ModifiedById))]
		public virtual List<ContentBlockTag> CollectionOfContentBlockTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContentBuilderCustomerFont by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBuilderCustomerFont">See more about the ContentBuilderCustomerFont model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBuilderCustomerFont.CreatedById))]
		public virtual List<ContentBuilderCustomerFont> CollectionOfContentBuilderCustomerFontByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContentBuilderCustomerFont by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBuilderCustomerFont">See more about the ContentBuilderCustomerFont model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBuilderCustomerFont.ModifiedById))]
		public virtual List<ContentBuilderCustomerFont> CollectionOfContentBuilderCustomerFontByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContentBuilderFontSet by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBuilderFontSet">See more about the ContentBuilderFontSet model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBuilderFontSet.CreatedById))]
		public virtual List<ContentBuilderFontSet> CollectionOfContentBuilderFontSetByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContentBuilderFontSet by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBuilderFontSet">See more about the ContentBuilderFontSet model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBuilderFontSet.ModifiedById))]
		public virtual List<ContentBuilderFontSet> CollectionOfContentBuilderFontSetByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContentUserBlock by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentUserBlock">See more about the ContentUserBlock model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentUserBlock.CreatedById))]
		public virtual List<ContentUserBlock> CollectionOfContentUserBlockByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContentUserBlock by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentUserBlock">See more about the ContentUserBlock model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentUserBlock.ModifiedById))]
		public virtual List<ContentUserBlock> CollectionOfContentUserBlockByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContextElement by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContextElement">See more about the ContextElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContextElement.CreatedById))]
		public virtual List<ContextElement> CollectionOfContextElementByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContextElement by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContextElement">See more about the ContextElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContextElement.ModifiedById))]
		public virtual List<ContextElement> CollectionOfContextElementByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ContextHelp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContextHelp">See more about the ContextHelp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContextHelp.CreatedById))]
		public virtual List<ContextHelp> CollectionOfContextHelpByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ContextHelp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContextHelp">See more about the ContextHelp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContextHelp.ModifiedById))]
		public virtual List<ContextHelp> CollectionOfContextHelpByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotAction by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAction">See more about the CopilotAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAction.CreatedById))]
		public virtual List<CopilotAction> CollectionOfCopilotActionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotAction by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAction">See more about the CopilotAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAction.ModifiedById))]
		public virtual List<CopilotAction> CollectionOfCopilotActionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotActionType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotActionType">See more about the CopilotActionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotActionType.CreatedById))]
		public virtual List<CopilotActionType> CollectionOfCopilotActionTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotActionType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotActionType">See more about the CopilotActionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotActionType.ModifiedById))]
		public virtual List<CopilotActionType> CollectionOfCopilotActionTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotAgent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAgent">See more about the CopilotAgent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAgent.CreatedById))]
		public virtual List<CopilotAgent> CollectionOfCopilotAgentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotAgent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAgent">See more about the CopilotAgent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAgent.ModifiedById))]
		public virtual List<CopilotAgent> CollectionOfCopilotAgentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotAgentSubSkill by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAgentSubSkill">See more about the CopilotAgentSubSkill model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAgentSubSkill.CreatedById))]
		public virtual List<CopilotAgentSubSkill> CollectionOfCopilotAgentSubSkillByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotAgentSubSkill by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAgentSubSkill">See more about the CopilotAgentSubSkill model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAgentSubSkill.ModifiedById))]
		public virtual List<CopilotAgentSubSkill> CollectionOfCopilotAgentSubSkillByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotClientQuota by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotClientQuota">See more about the CopilotClientQuota model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotClientQuota.CreatedById))]
		public virtual List<CopilotClientQuota> CollectionOfCopilotClientQuotaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotClientQuota by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotClientQuota">See more about the CopilotClientQuota model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotClientQuota.ModifiedById))]
		public virtual List<CopilotClientQuota> CollectionOfCopilotClientQuotaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntCapability by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntCapability">See more about the CopilotIntCapability model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntCapability.CreatedById))]
		public virtual List<CopilotIntCapability> CollectionOfCopilotIntCapabilityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntCapability by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntCapability">See more about the CopilotIntCapability model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntCapability.ModifiedById))]
		public virtual List<CopilotIntCapability> CollectionOfCopilotIntCapabilityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntent">See more about the CopilotIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntent.CreatedById))]
		public virtual List<CopilotIntent> CollectionOfCopilotIntentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntent">See more about the CopilotIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntent.ModifiedById))]
		public virtual List<CopilotIntent> CollectionOfCopilotIntentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentMode">See more about the CopilotIntentMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentMode.CreatedById))]
		public virtual List<CopilotIntentMode> CollectionOfCopilotIntentModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentMode">See more about the CopilotIntentMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentMode.ModifiedById))]
		public virtual List<CopilotIntentMode> CollectionOfCopilotIntentModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentPageQuickLinks by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentPageQuickLinks">See more about the CopilotIntentPageQuickLinks model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentPageQuickLinks.CreatedById))]
		public virtual List<CopilotIntentPageQuickLinks> CollectionOfCopilotIntentPageQuickLinksByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentPageQuickLinks by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentPageQuickLinks">See more about the CopilotIntentPageQuickLinks model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentPageQuickLinks.ModifiedById))]
		public virtual List<CopilotIntentPageQuickLinks> CollectionOfCopilotIntentPageQuickLinksByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentParameter by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentParameter">See more about the CopilotIntentParameter model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentParameter.CreatedById))]
		public virtual List<CopilotIntentParameter> CollectionOfCopilotIntentParameterByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentParameter by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentParameter">See more about the CopilotIntentParameter model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentParameter.ModifiedById))]
		public virtual List<CopilotIntentParameter> CollectionOfCopilotIntentParameterByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentStatus">See more about the CopilotIntentStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentStatus.CreatedById))]
		public virtual List<CopilotIntentStatus> CollectionOfCopilotIntentStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentStatus">See more about the CopilotIntentStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentStatus.ModifiedById))]
		public virtual List<CopilotIntentStatus> CollectionOfCopilotIntentStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentType">See more about the CopilotIntentType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentType.CreatedById))]
		public virtual List<CopilotIntentType> CollectionOfCopilotIntentTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotIntentType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntentType">See more about the CopilotIntentType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntentType.ModifiedById))]
		public virtual List<CopilotIntentType> CollectionOfCopilotIntentTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotMessageEnt by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageEnt">See more about the CopilotMessageEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageEnt.CreatedById))]
		public virtual List<CopilotMessageEnt> CollectionOfCopilotMessageEntByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotMessageEnt by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageEnt">See more about the CopilotMessageEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageEnt.ModifiedById))]
		public virtual List<CopilotMessageEnt> CollectionOfCopilotMessageEntByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotMessageRoleEnt by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageRoleEnt">See more about the CopilotMessageRoleEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageRoleEnt.CreatedById))]
		public virtual List<CopilotMessageRoleEnt> CollectionOfCopilotMessageRoleEntByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotMessageRoleEnt by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageRoleEnt">See more about the CopilotMessageRoleEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageRoleEnt.ModifiedById))]
		public virtual List<CopilotMessageRoleEnt> CollectionOfCopilotMessageRoleEntByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotPrompt by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotPrompt">See more about the CopilotPrompt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotPrompt.CreatedById))]
		public virtual List<CopilotPrompt> CollectionOfCopilotPromptByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotPrompt by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotPrompt">See more about the CopilotPrompt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotPrompt.ModifiedById))]
		public virtual List<CopilotPrompt> CollectionOfCopilotPromptByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotRequestEnt by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotRequestEnt">See more about the CopilotRequestEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotRequestEnt.CreatedById))]
		public virtual List<CopilotRequestEnt> CollectionOfCopilotRequestEntByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotRequestEnt by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotRequestEnt">See more about the CopilotRequestEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotRequestEnt.ModifiedById))]
		public virtual List<CopilotRequestEnt> CollectionOfCopilotRequestEntByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotSessionEnt by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionEnt">See more about the CopilotSessionEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionEnt.CreatedById))]
		public virtual List<CopilotSessionEnt> CollectionOfCopilotSessionEntByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotSessionEnt by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionEnt">See more about the CopilotSessionEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionEnt.ModifiedById))]
		public virtual List<CopilotSessionEnt> CollectionOfCopilotSessionEntByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotSessionStateEnt by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionStateEnt">See more about the CopilotSessionStateEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionStateEnt.CreatedById))]
		public virtual List<CopilotSessionStateEnt> CollectionOfCopilotSessionStateEntByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotSessionStateEnt by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionStateEnt">See more about the CopilotSessionStateEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionStateEnt.ModifiedById))]
		public virtual List<CopilotSessionStateEnt> CollectionOfCopilotSessionStateEntByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotSysCapability by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSysCapability">See more about the CopilotSysCapability model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSysCapability.CreatedById))]
		public virtual List<CopilotSysCapability> CollectionOfCopilotSysCapabilityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotSysCapability by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSysCapability">See more about the CopilotSysCapability model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSysCapability.ModifiedById))]
		public virtual List<CopilotSysCapability> CollectionOfCopilotSysCapabilityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CopilotToolCallEnt by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotToolCallEnt">See more about the CopilotToolCallEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotToolCallEnt.CreatedById))]
		public virtual List<CopilotToolCallEnt> CollectionOfCopilotToolCallEntByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CopilotToolCallEnt by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotToolCallEnt">See more about the CopilotToolCallEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotToolCallEnt.ModifiedById))]
		public virtual List<CopilotToolCallEnt> CollectionOfCopilotToolCallEntByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Country by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Country">See more about the Country model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Country.CreatedById))]
		public virtual List<Country> CollectionOfCountryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Country by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Country">See more about the Country model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Country.ModifiedById))]
		public virtual List<Country> CollectionOfCountryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CreatioAIIntentFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile">See more about the CreatioAIIntentFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile.CreatedById))]
		public virtual List<CreatioAIIntentFile> CollectionOfCreatioAIIntentFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CreatioAIIntentFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile">See more about the CreatioAIIntentFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile.LockedById))]
		public virtual List<CreatioAIIntentFile> CollectionOfCreatioAIIntentFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of CreatioAIIntentFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile">See more about the CreatioAIIntentFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile.ModifiedById))]
		public virtual List<CreatioAIIntentFile> CollectionOfCreatioAIIntentFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CreatioAISessionFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAISessionFile">See more about the CreatioAISessionFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAISessionFile.CreatedById))]
		public virtual List<CreatioAISessionFile> CollectionOfCreatioAISessionFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CreatioAISessionFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAISessionFile">See more about the CreatioAISessionFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAISessionFile.LockedById))]
		public virtual List<CreatioAISessionFile> CollectionOfCreatioAISessionFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of CreatioAISessionFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAISessionFile">See more about the CreatioAISessionFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAISessionFile.ModifiedById))]
		public virtual List<CreatioAISessionFile> CollectionOfCreatioAISessionFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CSPMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CSPMode">See more about the CSPMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CSPMode.CreatedById))]
		public virtual List<CSPMode> CollectionOfCSPModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CSPMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CSPMode">See more about the CSPMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CSPMode.ModifiedById))]
		public virtual List<CSPMode> CollectionOfCSPModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CTISearchResult by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CTISearchResult">See more about the CTISearchResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CTISearchResult.ContactId))]
		public virtual List<CTISearchResult> CollectionOfCTISearchResultByContact { get; set; }

		/// <summary>
		/// Collection of CTISearchResult by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CTISearchResult">See more about the CTISearchResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CTISearchResult.CreatedById))]
		public virtual List<CTISearchResult> CollectionOfCTISearchResultByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CTISearchResult by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CTISearchResult">See more about the CTISearchResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CTISearchResult.ModifiedById))]
		public virtual List<CTISearchResult> CollectionOfCTISearchResultByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Currency by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Currency">See more about the Currency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Currency.CreatedById))]
		public virtual List<Currency> CollectionOfCurrencyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Currency by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Currency">See more about the Currency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Currency.ModifiedById))]
		public virtual List<Currency> CollectionOfCurrencyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CurrencyRate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CurrencyRate">See more about the CurrencyRate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CurrencyRate.CreatedById))]
		public virtual List<CurrencyRate> CollectionOfCurrencyRateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CurrencyRate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CurrencyRate">See more about the CurrencyRate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CurrencyRate.ModifiedById))]
		public virtual List<CurrencyRate> CollectionOfCurrencyRateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of CustomLlmModel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CustomLlmModel">See more about the CustomLlmModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CustomLlmModel.CreatedById))]
		public virtual List<CustomLlmModel> CollectionOfCustomLlmModelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of CustomLlmModel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CustomLlmModel">See more about the CustomLlmModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CustomLlmModel.ModifiedById))]
		public virtual List<CustomLlmModel> CollectionOfCustomLlmModelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DashboardItemType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DashboardItemType">See more about the DashboardItemType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DashboardItemType.CreatedById))]
		public virtual List<DashboardItemType> CollectionOfDashboardItemTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DashboardItemType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DashboardItemType">See more about the DashboardItemType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DashboardItemType.ModifiedById))]
		public virtual List<DashboardItemType> CollectionOfDashboardItemTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DayInCalendar by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayInCalendar">See more about the DayInCalendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayInCalendar.CreatedById))]
		public virtual List<DayInCalendar> CollectionOfDayInCalendarByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DayInCalendar by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayInCalendar">See more about the DayInCalendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayInCalendar.ModifiedById))]
		public virtual List<DayInCalendar> CollectionOfDayInCalendarByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DayOff by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayOff">See more about the DayOff model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayOff.ContactId))]
		public virtual List<DayOff> CollectionOfDayOffByContact { get; set; }

		/// <summary>
		/// Collection of DayOff by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayOff">See more about the DayOff model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayOff.CreatedById))]
		public virtual List<DayOff> CollectionOfDayOffByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DayOff by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayOff">See more about the DayOff model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayOff.ModifiedById))]
		public virtual List<DayOff> CollectionOfDayOffByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DayOfWeek by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayOfWeek">See more about the DayOfWeek model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayOfWeek.CreatedById))]
		public virtual List<DayOfWeek> CollectionOfDayOfWeekByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DayOfWeek by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayOfWeek">See more about the DayOfWeek model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayOfWeek.ModifiedById))]
		public virtual List<DayOfWeek> CollectionOfDayOfWeekByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DayType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayType">See more about the DayType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayType.CreatedById))]
		public virtual List<DayType> CollectionOfDayTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DayType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayType">See more about the DayType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayType.ModifiedById))]
		public virtual List<DayType> CollectionOfDayTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DeadlineCalcSchemas by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeadlineCalcSchemas">See more about the DeadlineCalcSchemas model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeadlineCalcSchemas.CreatedById))]
		public virtual List<DeadlineCalcSchemas> CollectionOfDeadlineCalcSchemasByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DeadlineCalcSchemas by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeadlineCalcSchemas">See more about the DeadlineCalcSchemas model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeadlineCalcSchemas.ModifiedById))]
		public virtual List<DeadlineCalcSchemas> CollectionOfDeadlineCalcSchemasByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DeduplicateExecLocker by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicateExecLocker">See more about the DeduplicateExecLocker model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicateExecLocker.CreatedById))]
		public virtual List<DeduplicateExecLocker> CollectionOfDeduplicateExecLockerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DeduplicateExecLocker by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicateExecLocker">See more about the DeduplicateExecLocker model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicateExecLocker.ModifiedById))]
		public virtual List<DeduplicateExecLocker> CollectionOfDeduplicateExecLockerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DeduplicateMergeRules by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicateMergeRules">See more about the DeduplicateMergeRules model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicateMergeRules.CreatedById))]
		public virtual List<DeduplicateMergeRules> CollectionOfDeduplicateMergeRulesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DeduplicateMergeRules by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicateMergeRules">See more about the DeduplicateMergeRules model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicateMergeRules.ModifiedById))]
		public virtual List<DeduplicateMergeRules> CollectionOfDeduplicateMergeRulesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DeduplicateOperation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicateOperation">See more about the DeduplicateOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicateOperation.CreatedById))]
		public virtual List<DeduplicateOperation> CollectionOfDeduplicateOperationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DeduplicateOperation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicateOperation">See more about the DeduplicateOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicateOperation.ModifiedById))]
		public virtual List<DeduplicateOperation> CollectionOfDeduplicateOperationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DeduplicationFavoriteColumns by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicationFavoriteColumns">See more about the DeduplicationFavoriteColumns model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicationFavoriteColumns.CreatedById))]
		public virtual List<DeduplicationFavoriteColumns> CollectionOfDeduplicationFavoriteColumnsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DeduplicationFavoriteColumns by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicationFavoriteColumns">See more about the DeduplicationFavoriteColumns model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicationFavoriteColumns.ModifiedById))]
		public virtual List<DeduplicationFavoriteColumns> CollectionOfDeduplicationFavoriteColumnsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Department by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Department">See more about the Department model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Department.CreatedById))]
		public virtual List<Department> CollectionOfDepartmentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Department by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Department">See more about the Department model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Department.ModifiedById))]
		public virtual List<Department> CollectionOfDepartmentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Desktop by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Desktop">See more about the Desktop model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Desktop.CreatedById))]
		public virtual List<Desktop> CollectionOfDesktopByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Desktop by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Desktop">See more about the Desktop model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Desktop.ModifiedById))]
		public virtual List<Desktop> CollectionOfDesktopByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DFSyncExceptions by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DFSyncExceptions">See more about the DFSyncExceptions model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DFSyncExceptions.CreatedById))]
		public virtual List<DFSyncExceptions> CollectionOfDFSyncExceptionsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DFSyncExceptions by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DFSyncExceptions">See more about the DFSyncExceptions model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DFSyncExceptions.ModifiedById))]
		public virtual List<DFSyncExceptions> CollectionOfDFSyncExceptionsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DFSyncUnlimited by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DFSyncUnlimited">See more about the DFSyncUnlimited model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DFSyncUnlimited.CreatedById))]
		public virtual List<DFSyncUnlimited> CollectionOfDFSyncUnlimitedByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DFSyncUnlimited by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DFSyncUnlimited">See more about the DFSyncUnlimited model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DFSyncUnlimited.ModifiedById))]
		public virtual List<DFSyncUnlimited> CollectionOfDFSyncUnlimitedByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Diagram by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Diagram">See more about the Diagram model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Diagram.CreatedById))]
		public virtual List<Diagram> CollectionOfDiagramByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Diagram by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Diagram">See more about the Diagram model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Diagram.ModifiedById))]
		public virtual List<Diagram> CollectionOfDiagramByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DiagramElement by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DiagramElement">See more about the DiagramElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DiagramElement.CreatedById))]
		public virtual List<DiagramElement> CollectionOfDiagramElementByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DiagramElement by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DiagramElement">See more about the DiagramElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DiagramElement.ModifiedById))]
		public virtual List<DiagramElement> CollectionOfDiagramElementByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DialingCode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DialingCode">See more about the DialingCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DialingCode.CreatedById))]
		public virtual List<DialingCode> CollectionOfDialingCodeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DialingCode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DialingCode">See more about the DialingCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DialingCode.ModifiedById))]
		public virtual List<DialingCode> CollectionOfDialingCodeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DisableDefValue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DisableDefValue">See more about the DisableDefValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DisableDefValue.CreatedById))]
		public virtual List<DisableDefValue> CollectionOfDisableDefValueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DisableDefValue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DisableDefValue">See more about the DisableDefValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DisableDefValue.ModifiedById))]
		public virtual List<DisableDefValue> CollectionOfDisableDefValueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DisplayDateFormat by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DisplayDateFormat">See more about the DisplayDateFormat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DisplayDateFormat.CreatedById))]
		public virtual List<DisplayDateFormat> CollectionOfDisplayDateFormatByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DisplayDateFormat by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DisplayDateFormat">See more about the DisplayDateFormat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DisplayDateFormat.ModifiedById))]
		public virtual List<DisplayDateFormat> CollectionOfDisplayDateFormatByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DistributionType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DistributionType">See more about the DistributionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DistributionType.CreatedById))]
		public virtual List<DistributionType> CollectionOfDistributionTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DistributionType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DistributionType">See more about the DistributionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DistributionType.ModifiedById))]
		public virtual List<DistributionType> CollectionOfDistributionTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesHistory">See more about the DuplicatesHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesHistory.CreatedById))]
		public virtual List<DuplicatesHistory> CollectionOfDuplicatesHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesHistory">See more about the DuplicatesHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesHistory.ModifiedById))]
		public virtual List<DuplicatesHistory> CollectionOfDuplicatesHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesReference by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesReference">See more about the DuplicatesReference model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesReference.CreatedById))]
		public virtual List<DuplicatesReference> CollectionOfDuplicatesReferenceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesReference by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesReference">See more about the DuplicatesReference model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesReference.ModifiedById))]
		public virtual List<DuplicatesReference> CollectionOfDuplicatesReferenceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRule">See more about the DuplicatesRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRule.CreatedById))]
		public virtual List<DuplicatesRule> CollectionOfDuplicatesRuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRule">See more about the DuplicatesRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRule.ModifiedById))]
		public virtual List<DuplicatesRule> CollectionOfDuplicatesRuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleFolder">See more about the DuplicatesRuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleFolder.CreatedById))]
		public virtual List<DuplicatesRuleFolder> CollectionOfDuplicatesRuleFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleFolder">See more about the DuplicatesRuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleFolder.ModifiedById))]
		public virtual List<DuplicatesRuleFolder> CollectionOfDuplicatesRuleFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleInFolder">See more about the DuplicatesRuleInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleInFolder.CreatedById))]
		public virtual List<DuplicatesRuleInFolder> CollectionOfDuplicatesRuleInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleInFolder">See more about the DuplicatesRuleInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleInFolder.ModifiedById))]
		public virtual List<DuplicatesRuleInFolder> CollectionOfDuplicatesRuleInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleInTag">See more about the DuplicatesRuleInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleInTag.CreatedById))]
		public virtual List<DuplicatesRuleInTag> CollectionOfDuplicatesRuleInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleInTag">See more about the DuplicatesRuleInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleInTag.ModifiedById))]
		public virtual List<DuplicatesRuleInTag> CollectionOfDuplicatesRuleInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleTag">See more about the DuplicatesRuleTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleTag.CreatedById))]
		public virtual List<DuplicatesRuleTag> CollectionOfDuplicatesRuleTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleTag">See more about the DuplicatesRuleTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleTag.ModifiedById))]
		public virtual List<DuplicatesRuleTag> CollectionOfDuplicatesRuleTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesSearchParameter by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesSearchParameter">See more about the DuplicatesSearchParameter model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesSearchParameter.CreatedById))]
		public virtual List<DuplicatesSearchParameter> CollectionOfDuplicatesSearchParameterByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicatesSearchParameter by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesSearchParameter">See more about the DuplicatesSearchParameter model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesSearchParameter.ModifiedById))]
		public virtual List<DuplicatesSearchParameter> CollectionOfDuplicatesSearchParameterByModifiedBy { get; set; }

		/// <summary>
		/// Collection of DuplicateStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicateStatus">See more about the DuplicateStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicateStatus.CreatedById))]
		public virtual List<DuplicateStatus> CollectionOfDuplicateStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of DuplicateStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicateStatus">See more about the DuplicateStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicateStatus.ModifiedById))]
		public virtual List<DuplicateStatus> CollectionOfDuplicateStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EditPageModification by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EditPageModification">See more about the EditPageModification model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EditPageModification.CreatedById))]
		public virtual List<EditPageModification> CollectionOfEditPageModificationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EditPageModification by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EditPageModification">See more about the EditPageModification model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EditPageModification.ModifiedById))]
		public virtual List<EditPageModification> CollectionOfEditPageModificationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailDefRights by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailDefRights">See more about the EmailDefRights model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailDefRights.CreatedById))]
		public virtual List<EmailDefRights> CollectionOfEmailDefRightsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailDefRights by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailDefRights">See more about the EmailDefRights model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailDefRights.ModifiedById))]
		public virtual List<EmailDefRights> CollectionOfEmailDefRightsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailFolderColumnValuesSetting by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting">See more about the EmailFolderColumnValuesSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting.ContactId))]
		public virtual List<EmailFolderColumnValuesSetting> CollectionOfEmailFolderColumnValuesSettingByContact { get; set; }

		/// <summary>
		/// Collection of EmailFolderColumnValuesSetting by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting">See more about the EmailFolderColumnValuesSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting.CreatedById))]
		public virtual List<EmailFolderColumnValuesSetting> CollectionOfEmailFolderColumnValuesSettingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailFolderColumnValuesSetting by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting">See more about the EmailFolderColumnValuesSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting.ModifiedById))]
		public virtual List<EmailFolderColumnValuesSetting> CollectionOfEmailFolderColumnValuesSettingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailMessageData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMessageData">See more about the EmailMessageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMessageData.CreatedById))]
		public virtual List<EmailMessageData> CollectionOfEmailMessageDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailMessageData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMessageData">See more about the EmailMessageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMessageData.ModifiedById))]
		public virtual List<EmailMessageData> CollectionOfEmailMessageDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailMessageData by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMessageData">See more about the EmailMessageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMessageData.OwnerId))]
		public virtual List<EmailMessageData> CollectionOfEmailMessageDataByOwner { get; set; }

		/// <summary>
		/// Collection of EmailMetadata by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMetadata">See more about the EmailMetadata model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMetadata.CreatedById))]
		public virtual List<EmailMetadata> CollectionOfEmailMetadataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailMetadata by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMetadata">See more about the EmailMetadata model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMetadata.ModifiedById))]
		public virtual List<EmailMetadata> CollectionOfEmailMetadataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailProtocol by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailProtocol">See more about the EmailProtocol model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailProtocol.CreatedById))]
		public virtual List<EmailProtocol> CollectionOfEmailProtocolByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailProtocol by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailProtocol">See more about the EmailProtocol model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailProtocol.ModifiedById))]
		public virtual List<EmailProtocol> CollectionOfEmailProtocolByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailRelation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailRelation">See more about the EmailRelation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailRelation.CreatedById))]
		public virtual List<EmailRelation> CollectionOfEmailRelationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailRelation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailRelation">See more about the EmailRelation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailRelation.ModifiedById))]
		public virtual List<EmailRelation> CollectionOfEmailRelationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailSendStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailSendStatus">See more about the EmailSendStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailSendStatus.CreatedById))]
		public virtual List<EmailSendStatus> CollectionOfEmailSendStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailSendStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailSendStatus">See more about the EmailSendStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailSendStatus.ModifiedById))]
		public virtual List<EmailSendStatus> CollectionOfEmailSendStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailSynchronizedKey by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailSynchronizedKey">See more about the EmailSynchronizedKey model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailSynchronizedKey.CreatedById))]
		public virtual List<EmailSynchronizedKey> CollectionOfEmailSynchronizedKeyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailSynchronizedKey by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailSynchronizedKey">See more about the EmailSynchronizedKey model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailSynchronizedKey.ModifiedById))]
		public virtual List<EmailSynchronizedKey> CollectionOfEmailSynchronizedKeyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailSyncQueue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailSyncQueue">See more about the EmailSyncQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailSyncQueue.CreatedById))]
		public virtual List<EmailSyncQueue> CollectionOfEmailSyncQueueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailSyncQueue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailSyncQueue">See more about the EmailSyncQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailSyncQueue.ModifiedById))]
		public virtual List<EmailSyncQueue> CollectionOfEmailSyncQueueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateActivity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateActivity">See more about the EmailTemplateActivity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateActivity.CreatedById))]
		public virtual List<EmailTemplateActivity> CollectionOfEmailTemplateActivityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateActivity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateActivity">See more about the EmailTemplateActivity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateActivity.ModifiedById))]
		public virtual List<EmailTemplateActivity> CollectionOfEmailTemplateActivityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplate">See more about the EmailTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplate.CreatedById))]
		public virtual List<EmailTemplate> CollectionOfEmailTemplateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplate">See more about the EmailTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplate.ModifiedById))]
		public virtual List<EmailTemplate> CollectionOfEmailTemplateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFile">See more about the EmailTemplateFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFile.CreatedById))]
		public virtual List<EmailTemplateFile> CollectionOfEmailTemplateFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFile">See more about the EmailTemplateFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFile.LockedById))]
		public virtual List<EmailTemplateFile> CollectionOfEmailTemplateFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFile">See more about the EmailTemplateFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFile.ModifiedById))]
		public virtual List<EmailTemplateFile> CollectionOfEmailTemplateFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFolder">See more about the EmailTemplateFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFolder.CreatedById))]
		public virtual List<EmailTemplateFolder> CollectionOfEmailTemplateFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFolder">See more about the EmailTemplateFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFolder.ModifiedById))]
		public virtual List<EmailTemplateFolder> CollectionOfEmailTemplateFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateInFolder">See more about the EmailTemplateInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateInFolder.CreatedById))]
		public virtual List<EmailTemplateInFolder> CollectionOfEmailTemplateInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateInFolder">See more about the EmailTemplateInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateInFolder.ModifiedById))]
		public virtual List<EmailTemplateInFolder> CollectionOfEmailTemplateInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateInTag">See more about the EmailTemplateInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateInTag.CreatedById))]
		public virtual List<EmailTemplateInTag> CollectionOfEmailTemplateInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateInTag">See more about the EmailTemplateInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateInTag.ModifiedById))]
		public virtual List<EmailTemplateInTag> CollectionOfEmailTemplateInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateLang by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateLang">See more about the EmailTemplateLang model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateLang.CreatedById))]
		public virtual List<EmailTemplateLang> CollectionOfEmailTemplateLangByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateLang by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateLang">See more about the EmailTemplateLang model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateLang.ModifiedById))]
		public virtual List<EmailTemplateLang> CollectionOfEmailTemplateLangByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateMacros by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateMacros">See more about the EmailTemplateMacros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateMacros.CreatedById))]
		public virtual List<EmailTemplateMacros> CollectionOfEmailTemplateMacrosByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateMacros by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateMacros">See more about the EmailTemplateMacros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateMacros.ModifiedById))]
		public virtual List<EmailTemplateMacros> CollectionOfEmailTemplateMacrosByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateRecipientType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateRecipientType">See more about the EmailTemplateRecipientType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateRecipientType.CreatedById))]
		public virtual List<EmailTemplateRecipientType> CollectionOfEmailTemplateRecipientTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateRecipientType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateRecipientType">See more about the EmailTemplateRecipientType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateRecipientType.ModifiedById))]
		public virtual List<EmailTemplateRecipientType> CollectionOfEmailTemplateRecipientTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateSendFlag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateSendFlag">See more about the EmailTemplateSendFlag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateSendFlag.CreatedById))]
		public virtual List<EmailTemplateSendFlag> CollectionOfEmailTemplateSendFlagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateSendFlag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateSendFlag">See more about the EmailTemplateSendFlag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateSendFlag.ModifiedById))]
		public virtual List<EmailTemplateSendFlag> CollectionOfEmailTemplateSendFlagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateTag">See more about the EmailTemplateTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateTag.CreatedById))]
		public virtual List<EmailTemplateTag> CollectionOfEmailTemplateTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailTemplateTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateTag">See more about the EmailTemplateTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateTag.ModifiedById))]
		public virtual List<EmailTemplateTag> CollectionOfEmailTemplateTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmailType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailType">See more about the EmailType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailType.CreatedById))]
		public virtual List<EmailType> CollectionOfEmailTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmailType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailType">See more about the EmailType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailType.ModifiedById))]
		public virtual List<EmailType> CollectionOfEmailTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Employee by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Employee">See more about the Employee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Employee.ContactId))]
		public virtual List<Employee> CollectionOfEmployeeByContact { get; set; }

		/// <summary>
		/// Collection of Employee by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Employee">See more about the Employee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Employee.CreatedById))]
		public virtual List<Employee> CollectionOfEmployeeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Employee by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Employee">See more about the Employee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Employee.ModifiedById))]
		public virtual List<Employee> CollectionOfEmployeeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Employee by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Employee">See more about the Employee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Employee.OwnerId))]
		public virtual List<Employee> CollectionOfEmployeeByOwner { get; set; }

		/// <summary>
		/// Collection of EmployeeCareer by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeCareer">See more about the EmployeeCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeCareer.CreatedById))]
		public virtual List<EmployeeCareer> CollectionOfEmployeeCareerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeCareer by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeCareer">See more about the EmployeeCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeCareer.ModifiedById))]
		public virtual List<EmployeeCareer> CollectionOfEmployeeCareerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFile">See more about the EmployeeFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFile.CreatedById))]
		public virtual List<EmployeeFile> CollectionOfEmployeeFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFile">See more about the EmployeeFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFile.LockedById))]
		public virtual List<EmployeeFile> CollectionOfEmployeeFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFile">See more about the EmployeeFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFile.ModifiedById))]
		public virtual List<EmployeeFile> CollectionOfEmployeeFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFolder">See more about the EmployeeFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFolder.CreatedById))]
		public virtual List<EmployeeFolder> CollectionOfEmployeeFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFolder">See more about the EmployeeFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFolder.ModifiedById))]
		public virtual List<EmployeeFolder> CollectionOfEmployeeFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeInFolder">See more about the EmployeeInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeInFolder.CreatedById))]
		public virtual List<EmployeeInFolder> CollectionOfEmployeeInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeInFolder">See more about the EmployeeInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeInFolder.ModifiedById))]
		public virtual List<EmployeeInFolder> CollectionOfEmployeeInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeInTag">See more about the EmployeeInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeInTag.CreatedById))]
		public virtual List<EmployeeInTag> CollectionOfEmployeeInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeInTag">See more about the EmployeeInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeInTag.ModifiedById))]
		public virtual List<EmployeeInTag> CollectionOfEmployeeInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeJob by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeJob">See more about the EmployeeJob model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeJob.CreatedById))]
		public virtual List<EmployeeJob> CollectionOfEmployeeJobByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeJob by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeJob">See more about the EmployeeJob model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeJob.ModifiedById))]
		public virtual List<EmployeeJob> CollectionOfEmployeeJobByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeTag">See more about the EmployeeTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeTag.CreatedById))]
		public virtual List<EmployeeTag> CollectionOfEmployeeTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EmployeeTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeTag">See more about the EmployeeTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeTag.ModifiedById))]
		public virtual List<EmployeeTag> CollectionOfEmployeeTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EnrchEmailData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchEmailData">See more about the EnrchEmailData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchEmailData.CreatedById))]
		public virtual List<EnrchEmailData> CollectionOfEnrchEmailDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EnrchEmailData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchEmailData">See more about the EnrchEmailData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchEmailData.ModifiedById))]
		public virtual List<EnrchEmailData> CollectionOfEnrchEmailDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EnrchFoundAccount by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchFoundAccount">See more about the EnrchFoundAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchFoundAccount.CreatedById))]
		public virtual List<EnrchFoundAccount> CollectionOfEnrchFoundAccountByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EnrchFoundAccount by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchFoundAccount">See more about the EnrchFoundAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchFoundAccount.ModifiedById))]
		public virtual List<EnrchFoundAccount> CollectionOfEnrchFoundAccountByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EnrchFoundContact by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchFoundContact">See more about the EnrchFoundContact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchFoundContact.ContactId))]
		public virtual List<EnrchFoundContact> CollectionOfEnrchFoundContactByContact { get; set; }

		/// <summary>
		/// Collection of EnrchFoundContact by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchFoundContact">See more about the EnrchFoundContact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchFoundContact.CreatedById))]
		public virtual List<EnrchFoundContact> CollectionOfEnrchFoundContactByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EnrchFoundContact by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchFoundContact">See more about the EnrchFoundContact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchFoundContact.ModifiedById))]
		public virtual List<EnrchFoundContact> CollectionOfEnrchFoundContactByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EnrchProcessedData by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchProcessedData">See more about the EnrchProcessedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchProcessedData.ContactId))]
		public virtual List<EnrchProcessedData> CollectionOfEnrchProcessedDataByContact { get; set; }

		/// <summary>
		/// Collection of EnrchProcessedData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchProcessedData">See more about the EnrchProcessedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchProcessedData.CreatedById))]
		public virtual List<EnrchProcessedData> CollectionOfEnrchProcessedDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EnrchProcessedData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchProcessedData">See more about the EnrchProcessedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchProcessedData.ModifiedById))]
		public virtual List<EnrchProcessedData> CollectionOfEnrchProcessedDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EnrchRejectedData by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchRejectedData">See more about the EnrchRejectedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchRejectedData.ContactId))]
		public virtual List<EnrchRejectedData> CollectionOfEnrchRejectedDataByContact { get; set; }

		/// <summary>
		/// Collection of EnrchRejectedData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchRejectedData">See more about the EnrchRejectedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchRejectedData.CreatedById))]
		public virtual List<EnrchRejectedData> CollectionOfEnrchRejectedDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EnrchRejectedData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchRejectedData">See more about the EnrchRejectedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchRejectedData.ModifiedById))]
		public virtual List<EnrchRejectedData> CollectionOfEnrchRejectedDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EnrchTextEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchTextEntity">See more about the EnrchTextEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchTextEntity.CreatedById))]
		public virtual List<EnrchTextEntity> CollectionOfEnrchTextEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EnrchTextEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchTextEntity">See more about the EnrchTextEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchTextEntity.ModifiedById))]
		public virtual List<EnrchTextEntity> CollectionOfEnrchTextEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EnrchTypeMapping by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchTypeMapping">See more about the EnrchTypeMapping model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchTypeMapping.CreatedById))]
		public virtual List<EnrchTypeMapping> CollectionOfEnrchTypeMappingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EnrchTypeMapping by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchTypeMapping">See more about the EnrchTypeMapping model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchTypeMapping.ModifiedById))]
		public virtual List<EnrchTypeMapping> CollectionOfEnrchTypeMappingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EntityConnBinding by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntityConnBinding">See more about the EntityConnBinding model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntityConnBinding.CreatedById))]
		public virtual List<EntityConnBinding> CollectionOfEntityConnBindingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EntityConnBinding by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntityConnBinding">See more about the EntityConnBinding model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntityConnBinding.ModifiedById))]
		public virtual List<EntityConnBinding> CollectionOfEntityConnBindingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EntityConnection by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntityConnection">See more about the EntityConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntityConnection.CreatedById))]
		public virtual List<EntityConnection> CollectionOfEntityConnectionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EntityConnection by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntityConnection">See more about the EntityConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntityConnection.ModifiedById))]
		public virtual List<EntityConnection> CollectionOfEntityConnectionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EntityEditPagesUITypes by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntityEditPagesUITypes">See more about the EntityEditPagesUITypes model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntityEditPagesUITypes.CreatedById))]
		public virtual List<EntityEditPagesUITypes> CollectionOfEntityEditPagesUITypesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EntityEditPagesUITypes by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntityEditPagesUITypes">See more about the EntityEditPagesUITypes model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntityEditPagesUITypes.ModifiedById))]
		public virtual List<EntityEditPagesUITypes> CollectionOfEntityEditPagesUITypesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EntitySchemaRecRightOperation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntitySchemaRecRightOperation">See more about the EntitySchemaRecRightOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntitySchemaRecRightOperation.CreatedById))]
		public virtual List<EntitySchemaRecRightOperation> CollectionOfEntitySchemaRecRightOperationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EntitySchemaRecRightOperation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntitySchemaRecRightOperation">See more about the EntitySchemaRecRightOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntitySchemaRecRightOperation.ModifiedById))]
		public virtual List<EntitySchemaRecRightOperation> CollectionOfEntitySchemaRecRightOperationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EntitySynchronizer by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntitySynchronizer">See more about the EntitySynchronizer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntitySynchronizer.CreatedById))]
		public virtual List<EntitySynchronizer> CollectionOfEntitySynchronizerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EntitySynchronizer by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntitySynchronizer">See more about the EntitySynchronizer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntitySynchronizer.ModifiedById))]
		public virtual List<EntitySynchronizer> CollectionOfEntitySynchronizerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EntityTypeLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntityTypeLookup">See more about the EntityTypeLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntityTypeLookup.CreatedById))]
		public virtual List<EntityTypeLookup> CollectionOfEntityTypeLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EntityTypeLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntityTypeLookup">See more about the EntityTypeLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntityTypeLookup.ModifiedById))]
		public virtual List<EntityTypeLookup> CollectionOfEntityTypeLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of EntryPoint by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntryPoint">See more about the EntryPoint model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntryPoint.CreatedById))]
		public virtual List<EntryPoint> CollectionOfEntryPointByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EntryPoint by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntryPoint">See more about the EntryPoint model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntryPoint.ModifiedById))]
		public virtual List<EntryPoint> CollectionOfEntryPointByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ESDuplicateEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESDuplicateEntity">See more about the ESDuplicateEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESDuplicateEntity.CreatedById))]
		public virtual List<ESDuplicateEntity> CollectionOfESDuplicateEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ESDuplicateEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESDuplicateEntity">See more about the ESDuplicateEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESDuplicateEntity.ModifiedById))]
		public virtual List<ESDuplicateEntity> CollectionOfESDuplicateEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ESNNotification by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESNNotification">See more about the ESNNotification model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESNNotification.CreatedById))]
		public virtual List<ESNNotification> CollectionOfESNNotificationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ESNNotification by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESNNotification">See more about the ESNNotification model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESNNotification.ModifiedById))]
		public virtual List<ESNNotification> CollectionOfESNNotificationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ESNNotification by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESNNotification">See more about the ESNNotification model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESNNotification.OwnerId))]
		public virtual List<ESNNotification> CollectionOfESNNotificationByOwner { get; set; }

		/// <summary>
		/// Collection of EsnNotificationSettings by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EsnNotificationSettings">See more about the EsnNotificationSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EsnNotificationSettings.ContactId))]
		public virtual List<EsnNotificationSettings> CollectionOfEsnNotificationSettingsByContact { get; set; }

		/// <summary>
		/// Collection of EsnNotificationSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EsnNotificationSettings">See more about the EsnNotificationSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EsnNotificationSettings.CreatedById))]
		public virtual List<EsnNotificationSettings> CollectionOfEsnNotificationSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of EsnNotificationSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EsnNotificationSettings">See more about the EsnNotificationSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EsnNotificationSettings.ModifiedById))]
		public virtual List<EsnNotificationSettings> CollectionOfEsnNotificationSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ESNNotificationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESNNotificationType">See more about the ESNNotificationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESNNotificationType.CreatedById))]
		public virtual List<ESNNotificationType> CollectionOfESNNotificationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ESNNotificationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESNNotificationType">See more about the ESNNotificationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESNNotificationType.ModifiedById))]
		public virtual List<ESNNotificationType> CollectionOfESNNotificationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExcelFileDataInLookups by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExcelFileDataInLookups">See more about the ExcelFileDataInLookups model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExcelFileDataInLookups.CreatedById))]
		public virtual List<ExcelFileDataInLookups> CollectionOfExcelFileDataInLookupsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExcelFileDataInLookups by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExcelFileDataInLookups">See more about the ExcelFileDataInLookups model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExcelFileDataInLookups.ModifiedById))]
		public virtual List<ExcelFileDataInLookups> CollectionOfExcelFileDataInLookupsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExcelImport by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExcelImport">See more about the ExcelImport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExcelImport.CreatedById))]
		public virtual List<ExcelImport> CollectionOfExcelImportByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExcelImport by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExcelImport">See more about the ExcelImport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExcelImport.ModifiedById))]
		public virtual List<ExcelImport> CollectionOfExcelImportByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExcelImportLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExcelImportLog">See more about the ExcelImportLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExcelImportLog.CreatedById))]
		public virtual List<ExcelImportLog> CollectionOfExcelImportLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExcelImportLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExcelImportLog">See more about the ExcelImportLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExcelImportLog.ModifiedById))]
		public virtual List<ExcelImportLog> CollectionOfExcelImportLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccess by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccess">See more about the ExternalAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccess.CreatedById))]
		public virtual List<ExternalAccess> CollectionOfExternalAccessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccess by column GrantorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccess">See more about the ExternalAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccess.GrantorId))]
		public virtual List<ExternalAccess> CollectionOfExternalAccessByGrantor { get; set; }

		/// <summary>
		/// Collection of ExternalAccess by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccess">See more about the ExternalAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccess.ModifiedById))]
		public virtual List<ExternalAccess> CollectionOfExternalAccessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessClient by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessClient">See more about the ExternalAccessClient model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessClient.CreatedById))]
		public virtual List<ExternalAccessClient> CollectionOfExternalAccessClientByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessClient by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessClient">See more about the ExternalAccessClient model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessClient.ModifiedById))]
		public virtual List<ExternalAccessClient> CollectionOfExternalAccessClientByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFile">See more about the ExternalAccessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFile.CreatedById))]
		public virtual List<ExternalAccessFile> CollectionOfExternalAccessFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFile">See more about the ExternalAccessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFile.LockedById))]
		public virtual List<ExternalAccessFile> CollectionOfExternalAccessFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFile">See more about the ExternalAccessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFile.ModifiedById))]
		public virtual List<ExternalAccessFile> CollectionOfExternalAccessFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFolder">See more about the ExternalAccessFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFolder.CreatedById))]
		public virtual List<ExternalAccessFolder> CollectionOfExternalAccessFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFolder">See more about the ExternalAccessFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFolder.ModifiedById))]
		public virtual List<ExternalAccessFolder> CollectionOfExternalAccessFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessInFolder">See more about the ExternalAccessInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessInFolder.CreatedById))]
		public virtual List<ExternalAccessInFolder> CollectionOfExternalAccessInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessInFolder">See more about the ExternalAccessInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessInFolder.ModifiedById))]
		public virtual List<ExternalAccessInFolder> CollectionOfExternalAccessInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessInTag">See more about the ExternalAccessInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessInTag.CreatedById))]
		public virtual List<ExternalAccessInTag> CollectionOfExternalAccessInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessInTag">See more about the ExternalAccessInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessInTag.ModifiedById))]
		public virtual List<ExternalAccessInTag> CollectionOfExternalAccessInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessRequestLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessRequestLog">See more about the ExternalAccessRequestLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessRequestLog.CreatedById))]
		public virtual List<ExternalAccessRequestLog> CollectionOfExternalAccessRequestLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessRequestLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessRequestLog">See more about the ExternalAccessRequestLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessRequestLog.ModifiedById))]
		public virtual List<ExternalAccessRequestLog> CollectionOfExternalAccessRequestLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessRequestLog by column RequestedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessRequestLog">See more about the ExternalAccessRequestLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessRequestLog.RequestedById))]
		public virtual List<ExternalAccessRequestLog> CollectionOfExternalAccessRequestLogByRequestedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessTag">See more about the ExternalAccessTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessTag.CreatedById))]
		public virtual List<ExternalAccessTag> CollectionOfExternalAccessTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ExternalAccessTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessTag">See more about the ExternalAccessTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessTag.ModifiedById))]
		public virtual List<ExternalAccessTag> CollectionOfExternalAccessTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Favorites by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Favorites">See more about the Favorites model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Favorites.ContactId))]
		public virtual List<Favorites> CollectionOfFavoritesByContact { get; set; }

		/// <summary>
		/// Collection of Feature by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Feature">See more about the Feature model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Feature.CreatedById))]
		public virtual List<Feature> CollectionOfFeatureByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Feature by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Feature">See more about the Feature model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Feature.ModifiedById))]
		public virtual List<Feature> CollectionOfFeatureByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FeedFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FeedFile">See more about the FeedFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FeedFile.CreatedById))]
		public virtual List<FeedFile> CollectionOfFeedFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FeedFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FeedFile">See more about the FeedFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FeedFile.LockedById))]
		public virtual List<FeedFile> CollectionOfFeedFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of FeedFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FeedFile">See more about the FeedFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FeedFile.ModifiedById))]
		public virtual List<FeedFile> CollectionOfFeedFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of File by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.File">See more about the File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.File.CreatedById))]
		public virtual List<File> CollectionOfFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of File by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.File">See more about the File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.File.LockedById))]
		public virtual List<File> CollectionOfFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of File by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.File">See more about the File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.File.ModifiedById))]
		public virtual List<File> CollectionOfFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileExtension by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileExtension">See more about the FileExtension model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileExtension.CreatedById))]
		public virtual List<FileExtension> CollectionOfFileExtensionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileExtension by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileExtension">See more about the FileExtension model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileExtension.ModifiedById))]
		public virtual List<FileExtension> CollectionOfFileExtensionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileFolder">See more about the FileFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileFolder.CreatedById))]
		public virtual List<FileFolder> CollectionOfFileFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileFolder">See more about the FileFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileFolder.ModifiedById))]
		public virtual List<FileFolder> CollectionOfFileFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileGroup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileGroup">See more about the FileGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileGroup.CreatedById))]
		public virtual List<FileGroup> CollectionOfFileGroupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileGroup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileGroup">See more about the FileGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileGroup.ModifiedById))]
		public virtual List<FileGroup> CollectionOfFileGroupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileImportParameters by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileImportParameters">See more about the FileImportParameters model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileImportParameters.CreatedById))]
		public virtual List<FileImportParameters> CollectionOfFileImportParametersByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileImportParameters by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileImportParameters">See more about the FileImportParameters model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileImportParameters.ModifiedById))]
		public virtual List<FileImportParameters> CollectionOfFileImportParametersByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileImportTemplate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileImportTemplate">See more about the FileImportTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileImportTemplate.CreatedById))]
		public virtual List<FileImportTemplate> CollectionOfFileImportTemplateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileImportTemplate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileImportTemplate">See more about the FileImportTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileImportTemplate.ModifiedById))]
		public virtual List<FileImportTemplate> CollectionOfFileImportTemplateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileInFolder">See more about the FileInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileInFolder.CreatedById))]
		public virtual List<FileInFolder> CollectionOfFileInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileInFolder">See more about the FileInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileInFolder.ModifiedById))]
		public virtual List<FileInFolder> CollectionOfFileInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileLink by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileLink">See more about the FileLink model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileLink.CreatedById))]
		public virtual List<FileLink> CollectionOfFileLinkByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileLink by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileLink">See more about the FileLink model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileLink.ModifiedById))]
		public virtual List<FileLink> CollectionOfFileLinkByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileSecurityExcludedUri by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecurityExcludedUri">See more about the FileSecurityExcludedUri model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecurityExcludedUri.CreatedById))]
		public virtual List<FileSecurityExcludedUri> CollectionOfFileSecurityExcludedUriByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileSecurityExcludedUri by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecurityExcludedUri">See more about the FileSecurityExcludedUri model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecurityExcludedUri.ModifiedById))]
		public virtual List<FileSecurityExcludedUri> CollectionOfFileSecurityExcludedUriByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileSecurityMimeTypeExtension by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecurityMimeTypeExtension">See more about the FileSecurityMimeTypeExtension model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecurityMimeTypeExtension.CreatedById))]
		public virtual List<FileSecurityMimeTypeExtension> CollectionOfFileSecurityMimeTypeExtensionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileSecurityMimeTypeExtension by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecurityMimeTypeExtension">See more about the FileSecurityMimeTypeExtension model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecurityMimeTypeExtension.ModifiedById))]
		public virtual List<FileSecurityMimeTypeExtension> CollectionOfFileSecurityMimeTypeExtensionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileSecurityMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecurityMode">See more about the FileSecurityMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecurityMode.CreatedById))]
		public virtual List<FileSecurityMode> CollectionOfFileSecurityModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileSecurityMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecurityMode">See more about the FileSecurityMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecurityMode.ModifiedById))]
		public virtual List<FileSecurityMode> CollectionOfFileSecurityModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileSecuritySignatureExtension by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecuritySignatureExtension">See more about the FileSecuritySignatureExtension model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecuritySignatureExtension.CreatedById))]
		public virtual List<FileSecuritySignatureExtension> CollectionOfFileSecuritySignatureExtensionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileSecuritySignatureExtension by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecuritySignatureExtension">See more about the FileSecuritySignatureExtension model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecuritySignatureExtension.ModifiedById))]
		public virtual List<FileSecuritySignatureExtension> CollectionOfFileSecuritySignatureExtensionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FileType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileType">See more about the FileType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileType.CreatedById))]
		public virtual List<FileType> CollectionOfFileTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FileType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileType">See more about the FileType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileType.ModifiedById))]
		public virtual List<FileType> CollectionOfFileTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FinishedSyncSession by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FinishedSyncSession">See more about the FinishedSyncSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FinishedSyncSession.CreatedById))]
		public virtual List<FinishedSyncSession> CollectionOfFinishedSyncSessionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FinishedSyncSession by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FinishedSyncSession">See more about the FinishedSyncSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FinishedSyncSession.ModifiedById))]
		public virtual List<FinishedSyncSession> CollectionOfFinishedSyncSessionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FolderFavorite by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderFavorite">See more about the FolderFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderFavorite.CreatedById))]
		public virtual List<FolderFavorite> CollectionOfFolderFavoriteByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FolderFavorite by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderFavorite">See more about the FolderFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderFavorite.ModifiedById))]
		public virtual List<FolderFavorite> CollectionOfFolderFavoriteByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FolderRelatedElConfig by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderRelatedElConfig">See more about the FolderRelatedElConfig model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderRelatedElConfig.CreatedById))]
		public virtual List<FolderRelatedElConfig> CollectionOfFolderRelatedElConfigByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FolderRelatedElConfig by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderRelatedElConfig">See more about the FolderRelatedElConfig model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderRelatedElConfig.ModifiedById))]
		public virtual List<FolderRelatedElConfig> CollectionOfFolderRelatedElConfigByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FolderTree by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTree">See more about the FolderTree model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTree.CreatedById))]
		public virtual List<FolderTree> CollectionOfFolderTreeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FolderTree by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTree">See more about the FolderTree model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTree.ModifiedById))]
		public virtual List<FolderTree> CollectionOfFolderTreeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FolderTreeFavorite by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTreeFavorite">See more about the FolderTreeFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTreeFavorite.CreatedById))]
		public virtual List<FolderTreeFavorite> CollectionOfFolderTreeFavoriteByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FolderTreeFavorite by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTreeFavorite">See more about the FolderTreeFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTreeFavorite.ModifiedById))]
		public virtual List<FolderTreeFavorite> CollectionOfFolderTreeFavoriteByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FolderTreeStaticFolderSchemas by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTreeStaticFolderSchemas">See more about the FolderTreeStaticFolderSchemas model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTreeStaticFolderSchemas.CreatedById))]
		public virtual List<FolderTreeStaticFolderSchemas> CollectionOfFolderTreeStaticFolderSchemasByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FolderTreeStaticFolderSchemas by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTreeStaticFolderSchemas">See more about the FolderTreeStaticFolderSchemas model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTreeStaticFolderSchemas.ModifiedById))]
		public virtual List<FolderTreeStaticFolderSchemas> CollectionOfFolderTreeStaticFolderSchemasByModifiedBy { get; set; }

		/// <summary>
		/// Collection of FolderType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderType">See more about the FolderType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderType.CreatedById))]
		public virtual List<FolderType> CollectionOfFolderTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of FolderType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderType">See more about the FolderType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderType.ModifiedById))]
		public virtual List<FolderType> CollectionOfFolderTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Gender by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Gender">See more about the Gender model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Gender.CreatedById))]
		public virtual List<Gender> CollectionOfGenderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Gender by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Gender">See more about the Gender model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Gender.ModifiedById))]
		public virtual List<Gender> CollectionOfGenderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebForm by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebForm">See more about the GeneratedWebForm model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebForm.CreatedById))]
		public virtual List<GeneratedWebForm> CollectionOfGeneratedWebFormByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebForm by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebForm">See more about the GeneratedWebForm model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebForm.ModifiedById))]
		public virtual List<GeneratedWebForm> CollectionOfGeneratedWebFormByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebForm by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebForm">See more about the GeneratedWebForm model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebForm.OwnerId))]
		public virtual List<GeneratedWebForm> CollectionOfGeneratedWebFormByOwner { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile">See more about the GeneratedWebFormFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile.CreatedById))]
		public virtual List<GeneratedWebFormFile> CollectionOfGeneratedWebFormFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile">See more about the GeneratedWebFormFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile.LockedById))]
		public virtual List<GeneratedWebFormFile> CollectionOfGeneratedWebFormFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile">See more about the GeneratedWebFormFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile.ModifiedById))]
		public virtual List<GeneratedWebFormFile> CollectionOfGeneratedWebFormFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFolder">See more about the GeneratedWebFormFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFolder.CreatedById))]
		public virtual List<GeneratedWebFormFolder> CollectionOfGeneratedWebFormFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFolder">See more about the GeneratedWebFormFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFolder.ModifiedById))]
		public virtual List<GeneratedWebFormFolder> CollectionOfGeneratedWebFormFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormInFolder">See more about the GeneratedWebFormInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormInFolder.CreatedById))]
		public virtual List<GeneratedWebFormInFolder> CollectionOfGeneratedWebFormInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormInFolder">See more about the GeneratedWebFormInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormInFolder.ModifiedById))]
		public virtual List<GeneratedWebFormInFolder> CollectionOfGeneratedWebFormInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormInTag">See more about the GeneratedWebFormInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormInTag.CreatedById))]
		public virtual List<GeneratedWebFormInTag> CollectionOfGeneratedWebFormInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormInTag">See more about the GeneratedWebFormInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormInTag.ModifiedById))]
		public virtual List<GeneratedWebFormInTag> CollectionOfGeneratedWebFormInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormTag">See more about the GeneratedWebFormTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormTag.CreatedById))]
		public virtual List<GeneratedWebFormTag> CollectionOfGeneratedWebFormTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormTag">See more about the GeneratedWebFormTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormTag.ModifiedById))]
		public virtual List<GeneratedWebFormTag> CollectionOfGeneratedWebFormTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GlobalDuplicateSearchState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GlobalDuplicateSearchState">See more about the GlobalDuplicateSearchState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GlobalDuplicateSearchState.CreatedById))]
		public virtual List<GlobalDuplicateSearchState> CollectionOfGlobalDuplicateSearchStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GlobalDuplicateSearchState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GlobalDuplicateSearchState">See more about the GlobalDuplicateSearchState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GlobalDuplicateSearchState.ModifiedById))]
		public virtual List<GlobalDuplicateSearchState> CollectionOfGlobalDuplicateSearchStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GlobalDuplicateSearchStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GlobalDuplicateSearchStatus">See more about the GlobalDuplicateSearchStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GlobalDuplicateSearchStatus.CreatedById))]
		public virtual List<GlobalDuplicateSearchStatus> CollectionOfGlobalDuplicateSearchStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GlobalDuplicateSearchStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GlobalDuplicateSearchStatus">See more about the GlobalDuplicateSearchStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GlobalDuplicateSearchStatus.ModifiedById))]
		public virtual List<GlobalDuplicateSearchStatus> CollectionOfGlobalDuplicateSearchStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of GroupByTypeDateTime by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GroupByTypeDateTime">See more about the GroupByTypeDateTime model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GroupByTypeDateTime.CreatedById))]
		public virtual List<GroupByTypeDateTime> CollectionOfGroupByTypeDateTimeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of GroupByTypeDateTime by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GroupByTypeDateTime">See more about the GroupByTypeDateTime model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GroupByTypeDateTime.ModifiedById))]
		public virtual List<GroupByTypeDateTime> CollectionOfGroupByTypeDateTimeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of HtmlEditorMacros by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.HtmlEditorMacros">See more about the HtmlEditorMacros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.HtmlEditorMacros.CreatedById))]
		public virtual List<HtmlEditorMacros> CollectionOfHtmlEditorMacrosByCreatedBy { get; set; }

		/// <summary>
		/// Collection of HtmlEditorMacros by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.HtmlEditorMacros">See more about the HtmlEditorMacros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.HtmlEditorMacros.ModifiedById))]
		public virtual List<HtmlEditorMacros> CollectionOfHtmlEditorMacrosByModifiedBy { get; set; }

		/// <summary>
		/// Collection of HTTPAuthType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.HTTPAuthType">See more about the HTTPAuthType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.HTTPAuthType.CreatedById))]
		public virtual List<HTTPAuthType> CollectionOfHTTPAuthTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of HTTPAuthType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.HTTPAuthType">See more about the HTTPAuthType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.HTTPAuthType.ModifiedById))]
		public virtual List<HTTPAuthType> CollectionOfHTTPAuthTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ImportSession by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ImportSession">See more about the ImportSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ImportSession.CreatedById))]
		public virtual List<ImportSession> CollectionOfImportSessionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ImportSession by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ImportSession">See more about the ImportSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ImportSession.ModifiedById))]
		public virtual List<ImportSession> CollectionOfImportSessionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ImportSessionChunk by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ImportSessionChunk">See more about the ImportSessionChunk model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ImportSessionChunk.CreatedById))]
		public virtual List<ImportSessionChunk> CollectionOfImportSessionChunkByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ImportSessionChunk by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ImportSessionChunk">See more about the ImportSessionChunk model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ImportSessionChunk.ModifiedById))]
		public virtual List<ImportSessionChunk> CollectionOfImportSessionChunkByModifiedBy { get; set; }

		/// <summary>
		/// Collection of InformationSource by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.InformationSource">See more about the InformationSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.InformationSource.CreatedById))]
		public virtual List<InformationSource> CollectionOfInformationSourceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of InformationSource by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.InformationSource">See more about the InformationSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.InformationSource.ModifiedById))]
		public virtual List<InformationSource> CollectionOfInformationSourceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationDirection by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationDirection">See more about the IntegrationDirection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationDirection.CreatedById))]
		public virtual List<IntegrationDirection> CollectionOfIntegrationDirectionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationDirection by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationDirection">See more about the IntegrationDirection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationDirection.ModifiedById))]
		public virtual List<IntegrationDirection> CollectionOfIntegrationDirectionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationLog">See more about the IntegrationLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationLog.CreatedById))]
		public virtual List<IntegrationLog> CollectionOfIntegrationLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationLog">See more about the IntegrationLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationLog.ModifiedById))]
		public virtual List<IntegrationLog> CollectionOfIntegrationLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationLogSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationLogSettings">See more about the IntegrationLogSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationLogSettings.CreatedById))]
		public virtual List<IntegrationLogSettings> CollectionOfIntegrationLogSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationLogSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationLogSettings">See more about the IntegrationLogSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationLogSettings.ModifiedById))]
		public virtual List<IntegrationLogSettings> CollectionOfIntegrationLogSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationOperation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationOperation">See more about the IntegrationOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationOperation.CreatedById))]
		public virtual List<IntegrationOperation> CollectionOfIntegrationOperationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationOperation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationOperation">See more about the IntegrationOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationOperation.ModifiedById))]
		public virtual List<IntegrationOperation> CollectionOfIntegrationOperationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationResult by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationResult">See more about the IntegrationResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationResult.CreatedById))]
		public virtual List<IntegrationResult> CollectionOfIntegrationResultByCreatedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationResult by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationResult">See more about the IntegrationResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationResult.ModifiedById))]
		public virtual List<IntegrationResult> CollectionOfIntegrationResultByModifiedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationSystem by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationSystem">See more about the IntegrationSystem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationSystem.CreatedById))]
		public virtual List<IntegrationSystem> CollectionOfIntegrationSystemByCreatedBy { get; set; }

		/// <summary>
		/// Collection of IntegrationSystem by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntegrationSystem">See more about the IntegrationSystem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntegrationSystem.ModifiedById))]
		public virtual List<IntegrationSystem> CollectionOfIntegrationSystemByModifiedBy { get; set; }

		/// <summary>
		/// Collection of IntroPageLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntroPageLookup">See more about the IntroPageLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntroPageLookup.CreatedById))]
		public virtual List<IntroPageLookup> CollectionOfIntroPageLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of IntroPageLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.IntroPageLookup">See more about the IntroPageLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.IntroPageLookup.ModifiedById))]
		public virtual List<IntroPageLookup> CollectionOfIntroPageLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Job by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Job">See more about the Job model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Job.CreatedById))]
		public virtual List<Job> CollectionOfJobByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Job by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Job">See more about the Job model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Job.ModifiedById))]
		public virtual List<Job> CollectionOfJobByModifiedBy { get; set; }

		/// <summary>
		/// Collection of JobChangeReason by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.JobChangeReason">See more about the JobChangeReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.JobChangeReason.CreatedById))]
		public virtual List<JobChangeReason> CollectionOfJobChangeReasonByCreatedBy { get; set; }

		/// <summary>
		/// Collection of JobChangeReason by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.JobChangeReason">See more about the JobChangeReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.JobChangeReason.ModifiedById))]
		public virtual List<JobChangeReason> CollectionOfJobChangeReasonByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBase by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBase">See more about the KnowledgeBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBase.CreatedById))]
		public virtual List<KnowledgeBase> CollectionOfKnowledgeBaseByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBase by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBase">See more about the KnowledgeBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBase.ModifiedById))]
		public virtual List<KnowledgeBase> CollectionOfKnowledgeBaseByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile">See more about the KnowledgeBaseFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile.CreatedById))]
		public virtual List<KnowledgeBaseFile> CollectionOfKnowledgeBaseFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile">See more about the KnowledgeBaseFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile.LockedById))]
		public virtual List<KnowledgeBaseFile> CollectionOfKnowledgeBaseFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile">See more about the KnowledgeBaseFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile.ModifiedById))]
		public virtual List<KnowledgeBaseFile> CollectionOfKnowledgeBaseFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFolder">See more about the KnowledgeBaseFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFolder.CreatedById))]
		public virtual List<KnowledgeBaseFolder> CollectionOfKnowledgeBaseFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFolder">See more about the KnowledgeBaseFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFolder.ModifiedById))]
		public virtual List<KnowledgeBaseFolder> CollectionOfKnowledgeBaseFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseInFolder">See more about the KnowledgeBaseInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseInFolder.CreatedById))]
		public virtual List<KnowledgeBaseInFolder> CollectionOfKnowledgeBaseInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseInFolder">See more about the KnowledgeBaseInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseInFolder.ModifiedById))]
		public virtual List<KnowledgeBaseInFolder> CollectionOfKnowledgeBaseInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseInTagV2 by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseInTagV2">See more about the KnowledgeBaseInTagV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseInTagV2.CreatedById))]
		public virtual List<KnowledgeBaseInTagV2> CollectionOfKnowledgeBaseInTagV2ByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseInTagV2 by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseInTagV2">See more about the KnowledgeBaseInTagV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseInTagV2.ModifiedById))]
		public virtual List<KnowledgeBaseInTagV2> CollectionOfKnowledgeBaseInTagV2ByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseTag">See more about the KnowledgeBaseTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseTag.CreatedById))]
		public virtual List<KnowledgeBaseTag> CollectionOfKnowledgeBaseTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseTag">See more about the KnowledgeBaseTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseTag.ModifiedById))]
		public virtual List<KnowledgeBaseTag> CollectionOfKnowledgeBaseTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseTagV2 by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseTagV2">See more about the KnowledgeBaseTagV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseTagV2.CreatedById))]
		public virtual List<KnowledgeBaseTagV2> CollectionOfKnowledgeBaseTagV2ByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseTagV2 by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseTagV2">See more about the KnowledgeBaseTagV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseTagV2.ModifiedById))]
		public virtual List<KnowledgeBaseTagV2> CollectionOfKnowledgeBaseTagV2ByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseType">See more about the KnowledgeBaseType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseType.CreatedById))]
		public virtual List<KnowledgeBaseType> CollectionOfKnowledgeBaseTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseType">See more about the KnowledgeBaseType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseType.ModifiedById))]
		public virtual List<KnowledgeBaseType> CollectionOfKnowledgeBaseTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwDeferredIndexationQueue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwDeferredIndexationQueue">See more about the KnwDeferredIndexationQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwDeferredIndexationQueue.CreatedById))]
		public virtual List<KnwDeferredIndexationQueue> CollectionOfKnwDeferredIndexationQueueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwDeferredIndexationQueue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwDeferredIndexationQueue">See more about the KnwDeferredIndexationQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwDeferredIndexationQueue.ModifiedById))]
		public virtual List<KnwDeferredIndexationQueue> CollectionOfKnwDeferredIndexationQueueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwIndexingSession by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwIndexingSession">See more about the KnwIndexingSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwIndexingSession.CreatedById))]
		public virtual List<KnwIndexingSession> CollectionOfKnwIndexingSessionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwIndexingSession by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwIndexingSession">See more about the KnwIndexingSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwIndexingSession.ModifiedById))]
		public virtual List<KnwIndexingSession> CollectionOfKnwIndexingSessionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwIndexingStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwIndexingStatus">See more about the KnwIndexingStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwIndexingStatus.CreatedById))]
		public virtual List<KnwIndexingStatus> CollectionOfKnwIndexingStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwIndexingStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwIndexingStatus">See more about the KnwIndexingStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwIndexingStatus.ModifiedById))]
		public virtual List<KnwIndexingStatus> CollectionOfKnwIndexingStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwProvider">See more about the KnwProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwProvider.CreatedById))]
		public virtual List<KnwProvider> CollectionOfKnwProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwProvider">See more about the KnwProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwProvider.ModifiedById))]
		public virtual List<KnwProvider> CollectionOfKnwProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwProviderConnection by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwProviderConnection">See more about the KnwProviderConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwProviderConnection.CreatedById))]
		public virtual List<KnwProviderConnection> CollectionOfKnwProviderConnectionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwProviderConnection by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwProviderConnection">See more about the KnwProviderConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwProviderConnection.ModifiedById))]
		public virtual List<KnwProviderConnection> CollectionOfKnwProviderConnectionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwSource by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSource">See more about the KnwSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSource.CreatedById))]
		public virtual List<KnwSource> CollectionOfKnwSourceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwSource by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSource">See more about the KnwSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSource.ModifiedById))]
		public virtual List<KnwSource> CollectionOfKnwSourceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwSourceFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceFile">See more about the KnwSourceFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceFile.CreatedById))]
		public virtual List<KnwSourceFile> CollectionOfKnwSourceFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwSourceFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceFile">See more about the KnwSourceFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceFile.LockedById))]
		public virtual List<KnwSourceFile> CollectionOfKnwSourceFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of KnwSourceFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceFile">See more about the KnwSourceFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceFile.ModifiedById))]
		public virtual List<KnwSourceFile> CollectionOfKnwSourceFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwSourceInSkill by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceInSkill">See more about the KnwSourceInSkill model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceInSkill.CreatedById))]
		public virtual List<KnwSourceInSkill> CollectionOfKnwSourceInSkillByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwSourceInSkill by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceInSkill">See more about the KnwSourceInSkill model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceInSkill.ModifiedById))]
		public virtual List<KnwSourceInSkill> CollectionOfKnwSourceInSkillByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwSourceStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceStatus">See more about the KnwSourceStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceStatus.CreatedById))]
		public virtual List<KnwSourceStatus> CollectionOfKnwSourceStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwSourceStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceStatus">See more about the KnwSourceStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceStatus.ModifiedById))]
		public virtual List<KnwSourceStatus> CollectionOfKnwSourceStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of KnwSrcEventsOutbox by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSrcEventsOutbox">See more about the KnwSrcEventsOutbox model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSrcEventsOutbox.CreatedById))]
		public virtual List<KnwSrcEventsOutbox> CollectionOfKnwSrcEventsOutboxByCreatedBy { get; set; }

		/// <summary>
		/// Collection of KnwSrcEventsOutbox by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSrcEventsOutbox">See more about the KnwSrcEventsOutbox model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSrcEventsOutbox.ModifiedById))]
		public virtual List<KnwSrcEventsOutbox> CollectionOfKnwSrcEventsOutboxByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LandingObjectDefaults by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LandingObjectDefaults">See more about the LandingObjectDefaults model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LandingObjectDefaults.CreatedById))]
		public virtual List<LandingObjectDefaults> CollectionOfLandingObjectDefaultsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LandingObjectDefaults by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LandingObjectDefaults">See more about the LandingObjectDefaults model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LandingObjectDefaults.ModifiedById))]
		public virtual List<LandingObjectDefaults> CollectionOfLandingObjectDefaultsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LandingType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LandingType">See more about the LandingType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LandingType.CreatedById))]
		public virtual List<LandingType> CollectionOfLandingTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LandingType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LandingType">See more about the LandingType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LandingType.ModifiedById))]
		public virtual List<LandingType> CollectionOfLandingTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LDAPAuthType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LDAPAuthType">See more about the LDAPAuthType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LDAPAuthType.CreatedById))]
		public virtual List<LDAPAuthType> CollectionOfLDAPAuthTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LDAPAuthType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LDAPAuthType">See more about the LDAPAuthType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LDAPAuthType.ModifiedById))]
		public virtual List<LDAPAuthType> CollectionOfLDAPAuthTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LDAPElement by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LDAPElement">See more about the LDAPElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LDAPElement.CreatedById))]
		public virtual List<LDAPElement> CollectionOfLDAPElementByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LDAPElement by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LDAPElement">See more about the LDAPElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LDAPElement.ModifiedById))]
		public virtual List<LDAPElement> CollectionOfLDAPElementByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LDAPUserInLDAPGroup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LDAPUserInLDAPGroup">See more about the LDAPUserInLDAPGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LDAPUserInLDAPGroup.CreatedById))]
		public virtual List<LDAPUserInLDAPGroup> CollectionOfLDAPUserInLDAPGroupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LDAPUserInLDAPGroup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LDAPUserInLDAPGroup">See more about the LDAPUserInLDAPGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LDAPUserInLDAPGroup.ModifiedById))]
		public virtual List<LDAPUserInLDAPGroup> CollectionOfLDAPUserInLDAPGroupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LendingState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LendingState">See more about the LendingState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LendingState.CreatedById))]
		public virtual List<LendingState> CollectionOfLendingStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LendingState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LendingState">See more about the LendingState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LendingState.ModifiedById))]
		public virtual List<LendingState> CollectionOfLendingStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Like by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Like">See more about the Like model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Like.ContactId))]
		public virtual List<Like> CollectionOfLikeByContact { get; set; }

		/// <summary>
		/// Collection of LinkContactToAccount by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LinkContactToAccount">See more about the LinkContactToAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LinkContactToAccount.CreatedById))]
		public virtual List<LinkContactToAccount> CollectionOfLinkContactToAccountByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LinkContactToAccount by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LinkContactToAccount">See more about the LinkContactToAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LinkContactToAccount.ModifiedById))]
		public virtual List<LinkContactToAccount> CollectionOfLinkContactToAccountByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LinkPreviewData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LinkPreviewData">See more about the LinkPreviewData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LinkPreviewData.CreatedById))]
		public virtual List<LinkPreviewData> CollectionOfLinkPreviewDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LinkPreviewData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LinkPreviewData">See more about the LinkPreviewData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LinkPreviewData.ModifiedById))]
		public virtual List<LinkPreviewData> CollectionOfLinkPreviewDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ListenerByNotifier by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ListenerByNotifier">See more about the ListenerByNotifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ListenerByNotifier.CreatedById))]
		public virtual List<ListenerByNotifier> CollectionOfListenerByNotifierByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ListenerByNotifier by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ListenerByNotifier">See more about the ListenerByNotifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ListenerByNotifier.ModifiedById))]
		public virtual List<ListenerByNotifier> CollectionOfListenerByNotifierByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LlmModel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LlmModel">See more about the LlmModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LlmModel.CreatedById))]
		public virtual List<LlmModel> CollectionOfLlmModelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LlmModel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LlmModel">See more about the LlmModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LlmModel.ModifiedById))]
		public virtual List<LlmModel> CollectionOfLlmModelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LlmModelCategory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LlmModelCategory">See more about the LlmModelCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LlmModelCategory.CreatedById))]
		public virtual List<LlmModelCategory> CollectionOfLlmModelCategoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LlmModelCategory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LlmModelCategory">See more about the LlmModelCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LlmModelCategory.ModifiedById))]
		public virtual List<LlmModelCategory> CollectionOfLlmModelCategoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LlmProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LlmProvider">See more about the LlmProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LlmProvider.CreatedById))]
		public virtual List<LlmProvider> CollectionOfLlmProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LlmProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LlmProvider">See more about the LlmProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LlmProvider.ModifiedById))]
		public virtual List<LlmProvider> CollectionOfLlmProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LocalizationChangeLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LocalizationChangeLog">See more about the LocalizationChangeLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LocalizationChangeLog.CreatedById))]
		public virtual List<LocalizationChangeLog> CollectionOfLocalizationChangeLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LocalizationChangeLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LocalizationChangeLog">See more about the LocalizationChangeLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LocalizationChangeLog.ModifiedById))]
		public virtual List<LocalizationChangeLog> CollectionOfLocalizationChangeLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LocationHistory by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LocationHistory">See more about the LocationHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LocationHistory.ContactId))]
		public virtual List<LocationHistory> CollectionOfLocationHistoryByContact { get; set; }

		/// <summary>
		/// Collection of LocationHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LocationHistory">See more about the LocationHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LocationHistory.CreatedById))]
		public virtual List<LocationHistory> CollectionOfLocationHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LocationHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LocationHistory">See more about the LocationHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LocationHistory.ModifiedById))]
		public virtual List<LocationHistory> CollectionOfLocationHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LoginPageCommunication by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LoginPageCommunication">See more about the LoginPageCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LoginPageCommunication.CreatedById))]
		public virtual List<LoginPageCommunication> CollectionOfLoginPageCommunicationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LoginPageCommunication by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LoginPageCommunication">See more about the LoginPageCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LoginPageCommunication.ModifiedById))]
		public virtual List<LoginPageCommunication> CollectionOfLoginPageCommunicationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LoginPageLink by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LoginPageLink">See more about the LoginPageLink model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LoginPageLink.CreatedById))]
		public virtual List<LoginPageLink> CollectionOfLoginPageLinkByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LoginPageLink by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LoginPageLink">See more about the LoginPageLink model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LoginPageLink.ModifiedById))]
		public virtual List<LoginPageLink> CollectionOfLoginPageLinkByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Lookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Lookup">See more about the Lookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Lookup.CreatedById))]
		public virtual List<Lookup> CollectionOfLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Lookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Lookup">See more about the Lookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Lookup.ModifiedById))]
		public virtual List<Lookup> CollectionOfLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LookupConflict by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupConflict">See more about the LookupConflict model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupConflict.CreatedById))]
		public virtual List<LookupConflict> CollectionOfLookupConflictByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LookupConflict by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupConflict">See more about the LookupConflict model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupConflict.ModifiedById))]
		public virtual List<LookupConflict> CollectionOfLookupConflictByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LookupFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupFolder">See more about the LookupFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupFolder.CreatedById))]
		public virtual List<LookupFolder> CollectionOfLookupFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LookupFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupFolder">See more about the LookupFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupFolder.ModifiedById))]
		public virtual List<LookupFolder> CollectionOfLookupFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LookupInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupInFolder">See more about the LookupInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupInFolder.CreatedById))]
		public virtual List<LookupInFolder> CollectionOfLookupInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LookupInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupInFolder">See more about the LookupInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupInFolder.ModifiedById))]
		public virtual List<LookupInFolder> CollectionOfLookupInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LookupInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupInTag">See more about the LookupInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupInTag.CreatedById))]
		public virtual List<LookupInTag> CollectionOfLookupInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LookupInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupInTag">See more about the LookupInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupInTag.ModifiedById))]
		public virtual List<LookupInTag> CollectionOfLookupInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of LookupTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupTag">See more about the LookupTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupTag.CreatedById))]
		public virtual List<LookupTag> CollectionOfLookupTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of LookupTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupTag">See more about the LookupTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupTag.ModifiedById))]
		public virtual List<LookupTag> CollectionOfLookupTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Macros by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Macros">See more about the Macros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Macros.CreatedById))]
		public virtual List<Macros> CollectionOfMacrosByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Macros by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Macros">See more about the Macros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Macros.ModifiedById))]
		public virtual List<Macros> CollectionOfMacrosByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailboxContactFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxContactFolder">See more about the MailboxContactFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxContactFolder.CreatedById))]
		public virtual List<MailboxContactFolder> CollectionOfMailboxContactFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailboxContactFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxContactFolder">See more about the MailboxContactFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxContactFolder.ModifiedById))]
		public virtual List<MailboxContactFolder> CollectionOfMailboxContactFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailboxFoldersCorrespondence by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxFoldersCorrespondence">See more about the MailboxFoldersCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxFoldersCorrespondence.CreatedById))]
		public virtual List<MailboxFoldersCorrespondence> CollectionOfMailboxFoldersCorrespondenceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailboxFoldersCorrespondence by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxFoldersCorrespondence">See more about the MailboxFoldersCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxFoldersCorrespondence.ModifiedById))]
		public virtual List<MailboxFoldersCorrespondence> CollectionOfMailboxFoldersCorrespondenceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailboxSettingsFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSettingsFile">See more about the MailboxSettingsFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSettingsFile.CreatedById))]
		public virtual List<MailboxSettingsFile> CollectionOfMailboxSettingsFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailboxSettingsFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSettingsFile">See more about the MailboxSettingsFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSettingsFile.LockedById))]
		public virtual List<MailboxSettingsFile> CollectionOfMailboxSettingsFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of MailboxSettingsFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSettingsFile">See more about the MailboxSettingsFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSettingsFile.ModifiedById))]
		public virtual List<MailboxSettingsFile> CollectionOfMailboxSettingsFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailboxSyncSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSyncSettings">See more about the MailboxSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSyncSettings.CreatedById))]
		public virtual List<MailboxSyncSettings> CollectionOfMailboxSyncSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailboxSyncSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSyncSettings">See more about the MailboxSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSyncSettings.ModifiedById))]
		public virtual List<MailboxSyncSettings> CollectionOfMailboxSyncSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailSecureOption by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailSecureOption">See more about the MailSecureOption model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailSecureOption.CreatedById))]
		public virtual List<MailSecureOption> CollectionOfMailSecureOptionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailSecureOption by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailSecureOption">See more about the MailSecureOption model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailSecureOption.ModifiedById))]
		public virtual List<MailSecureOption> CollectionOfMailSecureOptionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailServer by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServer">See more about the MailServer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServer.CreatedById))]
		public virtual List<MailServer> CollectionOfMailServerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailServer by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServer">See more about the MailServer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServer.ModifiedById))]
		public virtual List<MailServer> CollectionOfMailServerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailServerDomain by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServerDomain">See more about the MailServerDomain model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServerDomain.CreatedById))]
		public virtual List<MailServerDomain> CollectionOfMailServerDomainByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailServerDomain by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServerDomain">See more about the MailServerDomain model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServerDomain.ModifiedById))]
		public virtual List<MailServerDomain> CollectionOfMailServerDomainByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailServerType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServerType">See more about the MailServerType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServerType.CreatedById))]
		public virtual List<MailServerType> CollectionOfMailServerTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailServerType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServerType">See more about the MailServerType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServerType.ModifiedById))]
		public virtual List<MailServerType> CollectionOfMailServerTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MailSyncPeriod by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailSyncPeriod">See more about the MailSyncPeriod model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailSyncPeriod.CreatedById))]
		public virtual List<MailSyncPeriod> CollectionOfMailSyncPeriodByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MailSyncPeriod by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailSyncPeriod">See more about the MailSyncPeriod model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailSyncPeriod.ModifiedById))]
		public virtual List<MailSyncPeriod> CollectionOfMailSyncPeriodByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MainParam by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MainParam">See more about the MainParam model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MainParam.CreatedById))]
		public virtual List<MainParam> CollectionOfMainParamByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MainParam by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MainParam">See more about the MainParam model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MainParam.ModifiedById))]
		public virtual List<MainParam> CollectionOfMainParamByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MainParamLczOld by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MainParamLczOld">See more about the MainParamLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MainParamLczOld.CreatedById))]
		public virtual List<MainParamLczOld> CollectionOfMainParamLczOldByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MainParamLczOld by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MainParamLczOld">See more about the MainParamLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MainParamLczOld.ModifiedById))]
		public virtual List<MainParamLczOld> CollectionOfMainParamLczOldByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MaintenanceWindow by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MaintenanceWindow">See more about the MaintenanceWindow model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MaintenanceWindow.CreatedById))]
		public virtual List<MaintenanceWindow> CollectionOfMaintenanceWindowByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MaintenanceWindow by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MaintenanceWindow">See more about the MaintenanceWindow model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MaintenanceWindow.ModifiedById))]
		public virtual List<MaintenanceWindow> CollectionOfMaintenanceWindowByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MapService by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MapService">See more about the MapService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MapService.CreatedById))]
		public virtual List<MapService> CollectionOfMapServiceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MapService by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MapService">See more about the MapService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MapService.ModifiedById))]
		public virtual List<MapService> CollectionOfMapServiceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of McpServer by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpServer">See more about the McpServer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpServer.CreatedById))]
		public virtual List<McpServer> CollectionOfMcpServerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of McpServer by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpServer">See more about the McpServer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpServer.ModifiedById))]
		public virtual List<McpServer> CollectionOfMcpServerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of McpSourceCodeAction by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpSourceCodeAction">See more about the McpSourceCodeAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpSourceCodeAction.CreatedById))]
		public virtual List<McpSourceCodeAction> CollectionOfMcpSourceCodeActionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of McpSourceCodeAction by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpSourceCodeAction">See more about the McpSourceCodeAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpSourceCodeAction.ModifiedById))]
		public virtual List<McpSourceCodeAction> CollectionOfMcpSourceCodeActionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of McpTool by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpTool">See more about the McpTool model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpTool.CreatedById))]
		public virtual List<McpTool> CollectionOfMcpToolByCreatedBy { get; set; }

		/// <summary>
		/// Collection of McpTool by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpTool">See more about the McpTool model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpTool.ModifiedById))]
		public virtual List<McpTool> CollectionOfMcpToolByModifiedBy { get; set; }

		/// <summary>
		/// Collection of McpToolSourceType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpToolSourceType">See more about the McpToolSourceType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpToolSourceType.CreatedById))]
		public virtual List<McpToolSourceType> CollectionOfMcpToolSourceTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of McpToolSourceType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpToolSourceType">See more about the McpToolSourceType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpToolSourceType.ModifiedById))]
		public virtual List<McpToolSourceType> CollectionOfMcpToolSourceTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MeetingPlatform by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MeetingPlatform">See more about the MeetingPlatform model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MeetingPlatform.CreatedById))]
		public virtual List<MeetingPlatform> CollectionOfMeetingPlatformByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MeetingPlatform by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MeetingPlatform">See more about the MeetingPlatform model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MeetingPlatform.ModifiedById))]
		public virtual List<MeetingPlatform> CollectionOfMeetingPlatformByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MeetingServiceLink by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MeetingServiceLink">See more about the MeetingServiceLink model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MeetingServiceLink.CreatedById))]
		public virtual List<MeetingServiceLink> CollectionOfMeetingServiceLinkByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MeetingServiceLink by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MeetingServiceLink">See more about the MeetingServiceLink model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MeetingServiceLink.ModifiedById))]
		public virtual List<MeetingServiceLink> CollectionOfMeetingServiceLinkByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MeetingTranscript by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MeetingTranscript">See more about the MeetingTranscript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MeetingTranscript.CreatedById))]
		public virtual List<MeetingTranscript> CollectionOfMeetingTranscriptByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MeetingTranscript by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MeetingTranscript">See more about the MeetingTranscript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MeetingTranscript.ModifiedById))]
		public virtual List<MeetingTranscript> CollectionOfMeetingTranscriptByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MessageComposerChannel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageComposerChannel">See more about the MessageComposerChannel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageComposerChannel.CreatedById))]
		public virtual List<MessageComposerChannel> CollectionOfMessageComposerChannelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MessageComposerChannel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageComposerChannel">See more about the MessageComposerChannel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageComposerChannel.ModifiedById))]
		public virtual List<MessageComposerChannel> CollectionOfMessageComposerChannelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MessageListener by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageListener">See more about the MessageListener model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageListener.CreatedById))]
		public virtual List<MessageListener> CollectionOfMessageListenerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MessageListener by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageListener">See more about the MessageListener model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageListener.ModifiedById))]
		public virtual List<MessageListener> CollectionOfMessageListenerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MessageNotifier by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageNotifier">See more about the MessageNotifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageNotifier.CreatedById))]
		public virtual List<MessageNotifier> CollectionOfMessageNotifierByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MessageNotifier by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageNotifier">See more about the MessageNotifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageNotifier.ModifiedById))]
		public virtual List<MessageNotifier> CollectionOfMessageNotifierByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MessageNotifierBySection by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageNotifierBySection">See more about the MessageNotifierBySection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageNotifierBySection.CreatedById))]
		public virtual List<MessageNotifierBySection> CollectionOfMessageNotifierBySectionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MessageNotifierBySection by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageNotifierBySection">See more about the MessageNotifierBySection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageNotifierBySection.ModifiedById))]
		public virtual List<MessageNotifierBySection> CollectionOfMessageNotifierBySectionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MessagePublisher by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessagePublisher">See more about the MessagePublisher model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessagePublisher.CreatedById))]
		public virtual List<MessagePublisher> CollectionOfMessagePublisherByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MessagePublisher by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessagePublisher">See more about the MessagePublisher model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessagePublisher.ModifiedById))]
		public virtual List<MessagePublisher> CollectionOfMessagePublisherByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MessagePublisherBySection by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessagePublisherBySection">See more about the MessagePublisherBySection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessagePublisherBySection.CreatedById))]
		public virtual List<MessagePublisherBySection> CollectionOfMessagePublisherBySectionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MessagePublisherBySection by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessagePublisherBySection">See more about the MessagePublisherBySection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessagePublisherBySection.ModifiedById))]
		public virtual List<MessagePublisherBySection> CollectionOfMessagePublisherBySectionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MessageTemplateType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageTemplateType">See more about the MessageTemplateType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageTemplateType.CreatedById))]
		public virtual List<MessageTemplateType> CollectionOfMessageTemplateTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MessageTemplateType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageTemplateType">See more about the MessageTemplateType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageTemplateType.ModifiedById))]
		public virtual List<MessageTemplateType> CollectionOfMessageTemplateTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLClassificationResult by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLClassificationResult">See more about the MLClassificationResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLClassificationResult.CreatedById))]
		public virtual List<MLClassificationResult> CollectionOfMLClassificationResultByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLClassificationResult by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLClassificationResult">See more about the MLClassificationResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLClassificationResult.ModifiedById))]
		public virtual List<MLClassificationResult> CollectionOfMLClassificationResultByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLConfidentValueMethod by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLConfidentValueMethod">See more about the MLConfidentValueMethod model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLConfidentValueMethod.CreatedById))]
		public virtual List<MLConfidentValueMethod> CollectionOfMLConfidentValueMethodByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLConfidentValueMethod by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLConfidentValueMethod">See more about the MLConfidentValueMethod model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLConfidentValueMethod.ModifiedById))]
		public virtual List<MLConfidentValueMethod> CollectionOfMLConfidentValueMethodByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLError by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLError">See more about the MLError model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLError.CreatedById))]
		public virtual List<MLError> CollectionOfMLErrorByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLError by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLError">See more about the MLError model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLError.ModifiedById))]
		public virtual List<MLError> CollectionOfMLErrorByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModel">See more about the MLModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModel.CreatedById))]
		public virtual List<MLModel> CollectionOfMLModelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModel">See more about the MLModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModel.ModifiedById))]
		public virtual List<MLModel> CollectionOfMLModelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModelColumn by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelColumn">See more about the MLModelColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelColumn.CreatedById))]
		public virtual List<MLModelColumn> CollectionOfMLModelColumnByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModelColumn by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelColumn">See more about the MLModelColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelColumn.ModifiedById))]
		public virtual List<MLModelColumn> CollectionOfMLModelColumnByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModelColumnType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelColumnType">See more about the MLModelColumnType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelColumnType.CreatedById))]
		public virtual List<MLModelColumnType> CollectionOfMLModelColumnTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModelColumnType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelColumnType">See more about the MLModelColumnType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelColumnType.ModifiedById))]
		public virtual List<MLModelColumnType> CollectionOfMLModelColumnTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModelFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFile">See more about the MLModelFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFile.CreatedById))]
		public virtual List<MLModelFile> CollectionOfMLModelFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModelFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFile">See more about the MLModelFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFile.LockedById))]
		public virtual List<MLModelFile> CollectionOfMLModelFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of MLModelFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFile">See more about the MLModelFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFile.ModifiedById))]
		public virtual List<MLModelFile> CollectionOfMLModelFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModelFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFolder">See more about the MLModelFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFolder.CreatedById))]
		public virtual List<MLModelFolder> CollectionOfMLModelFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModelFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFolder">See more about the MLModelFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFolder.ModifiedById))]
		public virtual List<MLModelFolder> CollectionOfMLModelFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModelInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelInFolder">See more about the MLModelInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelInFolder.CreatedById))]
		public virtual List<MLModelInFolder> CollectionOfMLModelInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModelInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelInFolder">See more about the MLModelInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelInFolder.ModifiedById))]
		public virtual List<MLModelInFolder> CollectionOfMLModelInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModelInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelInTag">See more about the MLModelInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelInTag.CreatedById))]
		public virtual List<MLModelInTag> CollectionOfMLModelInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModelInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelInTag">See more about the MLModelInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelInTag.ModifiedById))]
		public virtual List<MLModelInTag> CollectionOfMLModelInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModelState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelState">See more about the MLModelState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelState.CreatedById))]
		public virtual List<MLModelState> CollectionOfMLModelStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModelState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelState">See more about the MLModelState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelState.ModifiedById))]
		public virtual List<MLModelState> CollectionOfMLModelStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLModelTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelTag">See more about the MLModelTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelTag.CreatedById))]
		public virtual List<MLModelTag> CollectionOfMLModelTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLModelTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelTag">See more about the MLModelTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelTag.ModifiedById))]
		public virtual List<MLModelTag> CollectionOfMLModelTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLPrediction by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLPrediction">See more about the MLPrediction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLPrediction.CreatedById))]
		public virtual List<MLPrediction> CollectionOfMLPredictionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLPrediction by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLPrediction">See more about the MLPrediction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLPrediction.ModifiedById))]
		public virtual List<MLPrediction> CollectionOfMLPredictionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLProblemType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLProblemType">See more about the MLProblemType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLProblemType.CreatedById))]
		public virtual List<MLProblemType> CollectionOfMLProblemTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLProblemType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLProblemType">See more about the MLProblemType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLProblemType.ModifiedById))]
		public virtual List<MLProblemType> CollectionOfMLProblemTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLTaskStartMethod by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLTaskStartMethod">See more about the MLTaskStartMethod model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLTaskStartMethod.CreatedById))]
		public virtual List<MLTaskStartMethod> CollectionOfMLTaskStartMethodByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLTaskStartMethod by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLTaskStartMethod">See more about the MLTaskStartMethod model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLTaskStartMethod.ModifiedById))]
		public virtual List<MLTaskStartMethod> CollectionOfMLTaskStartMethodByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MLTrainSession by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLTrainSession">See more about the MLTrainSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLTrainSession.CreatedById))]
		public virtual List<MLTrainSession> CollectionOfMLTrainSessionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MLTrainSession by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLTrainSession">See more about the MLTrainSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLTrainSession.ModifiedById))]
		public virtual List<MLTrainSession> CollectionOfMLTrainSessionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MobileApplicationMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileApplicationMode">See more about the MobileApplicationMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileApplicationMode.CreatedById))]
		public virtual List<MobileApplicationMode> CollectionOfMobileApplicationModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MobileApplicationMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileApplicationMode">See more about the MobileApplicationMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileApplicationMode.ModifiedById))]
		public virtual List<MobileApplicationMode> CollectionOfMobileApplicationModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MobileData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileData">See more about the MobileData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileData.CreatedById))]
		public virtual List<MobileData> CollectionOfMobileDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MobileData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileData">See more about the MobileData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileData.ModifiedById))]
		public virtual List<MobileData> CollectionOfMobileDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MobileHomePage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileHomePage">See more about the MobileHomePage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileHomePage.CreatedById))]
		public virtual List<MobileHomePage> CollectionOfMobileHomePageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MobileHomePage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileHomePage">See more about the MobileHomePage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileHomePage.ModifiedById))]
		public virtual List<MobileHomePage> CollectionOfMobileHomePageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MobileNotificationLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileNotificationLog">See more about the MobileNotificationLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileNotificationLog.CreatedById))]
		public virtual List<MobileNotificationLog> CollectionOfMobileNotificationLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MobileNotificationLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileNotificationLog">See more about the MobileNotificationLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileNotificationLog.ModifiedById))]
		public virtual List<MobileNotificationLog> CollectionOfMobileNotificationLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MobilePhoneBlockList by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobilePhoneBlockList">See more about the MobilePhoneBlockList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobilePhoneBlockList.CreatedById))]
		public virtual List<MobilePhoneBlockList> CollectionOfMobilePhoneBlockListByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MobilePhoneBlockList by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobilePhoneBlockList">See more about the MobilePhoneBlockList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobilePhoneBlockList.ModifiedById))]
		public virtual List<MobilePhoneBlockList> CollectionOfMobilePhoneBlockListByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MobileRulesMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileRulesMode">See more about the MobileRulesMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileRulesMode.CreatedById))]
		public virtual List<MobileRulesMode> CollectionOfMobileRulesModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MobileRulesMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MobileRulesMode">See more about the MobileRulesMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MobileRulesMode.ModifiedById))]
		public virtual List<MobileRulesMode> CollectionOfMobileRulesModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MockableServiceUrl by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MockableServiceUrl">See more about the MockableServiceUrl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MockableServiceUrl.CreatedById))]
		public virtual List<MockableServiceUrl> CollectionOfMockableServiceUrlByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MockableServiceUrl by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MockableServiceUrl">See more about the MockableServiceUrl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MockableServiceUrl.ModifiedById))]
		public virtual List<MockableServiceUrl> CollectionOfMockableServiceUrlByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Month by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Month">See more about the Month model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Month.CreatedById))]
		public virtual List<Month> CollectionOfMonthByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Month by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Month">See more about the Month model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Month.ModifiedById))]
		public virtual List<Month> CollectionOfMonthByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MultiDeleteDenyReason by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MultiDeleteDenyReason">See more about the MultiDeleteDenyReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MultiDeleteDenyReason.CreatedById))]
		public virtual List<MultiDeleteDenyReason> CollectionOfMultiDeleteDenyReasonByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MultiDeleteDenyReason by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MultiDeleteDenyReason">See more about the MultiDeleteDenyReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MultiDeleteDenyReason.ModifiedById))]
		public virtual List<MultiDeleteDenyReason> CollectionOfMultiDeleteDenyReasonByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MultiDeleteQueue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MultiDeleteQueue">See more about the MultiDeleteQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MultiDeleteQueue.CreatedById))]
		public virtual List<MultiDeleteQueue> CollectionOfMultiDeleteQueueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MultiDeleteQueue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MultiDeleteQueue">See more about the MultiDeleteQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MultiDeleteQueue.ModifiedById))]
		public virtual List<MultiDeleteQueue> CollectionOfMultiDeleteQueueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of MultiLookupImage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MultiLookupImage">See more about the MultiLookupImage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MultiLookupImage.CreatedById))]
		public virtual List<MultiLookupImage> CollectionOfMultiLookupImageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of MultiLookupImage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MultiLookupImage">See more about the MultiLookupImage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MultiLookupImage.ModifiedById))]
		public virtual List<MultiLookupImage> CollectionOfMultiLookupImageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of NextStep by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NextStep">See more about the NextStep model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NextStep.OwnerId))]
		public virtual List<NextStep> CollectionOfNextStepByOwner { get; set; }

		/// <summary>
		/// Collection of NextStepType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NextStepType">See more about the NextStepType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NextStepType.CreatedById))]
		public virtual List<NextStepType> CollectionOfNextStepTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of NextStepType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NextStepType">See more about the NextStepType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NextStepType.ModifiedById))]
		public virtual List<NextStepType> CollectionOfNextStepTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of NonActualReason by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NonActualReason">See more about the NonActualReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NonActualReason.CreatedById))]
		public virtual List<NonActualReason> CollectionOfNonActualReasonByCreatedBy { get; set; }

		/// <summary>
		/// Collection of NonActualReason by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NonActualReason">See more about the NonActualReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NonActualReason.ModifiedById))]
		public virtual List<NonActualReason> CollectionOfNonActualReasonByModifiedBy { get; set; }

		/// <summary>
		/// Collection of NotificationProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NotificationProvider">See more about the NotificationProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NotificationProvider.CreatedById))]
		public virtual List<NotificationProvider> CollectionOfNotificationProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of NotificationProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NotificationProvider">See more about the NotificationProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NotificationProvider.ModifiedById))]
		public virtual List<NotificationProvider> CollectionOfNotificationProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of NotificationsSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NotificationsSettings">See more about the NotificationsSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NotificationsSettings.CreatedById))]
		public virtual List<NotificationsSettings> CollectionOfNotificationsSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of NotificationsSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NotificationsSettings">See more about the NotificationsSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NotificationsSettings.ModifiedById))]
		public virtual List<NotificationsSettings> CollectionOfNotificationsSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of NotificationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NotificationType">See more about the NotificationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NotificationType.CreatedById))]
		public virtual List<NotificationType> CollectionOfNotificationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of NotificationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NotificationType">See more about the NotificationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NotificationType.ModifiedById))]
		public virtual List<NotificationType> CollectionOfNotificationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFile">See more about the OAuth20AppFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFile.CreatedById))]
		public virtual List<OAuth20AppFile> CollectionOfOAuth20AppFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFile">See more about the OAuth20AppFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFile.LockedById))]
		public virtual List<OAuth20AppFile> CollectionOfOAuth20AppFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFile">See more about the OAuth20AppFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFile.ModifiedById))]
		public virtual List<OAuth20AppFile> CollectionOfOAuth20AppFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFolder">See more about the OAuth20AppFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFolder.CreatedById))]
		public virtual List<OAuth20AppFolder> CollectionOfOAuth20AppFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFolder">See more about the OAuth20AppFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFolder.ModifiedById))]
		public virtual List<OAuth20AppFolder> CollectionOfOAuth20AppFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppInFolder">See more about the OAuth20AppInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppInFolder.CreatedById))]
		public virtual List<OAuth20AppInFolder> CollectionOfOAuth20AppInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppInFolder">See more about the OAuth20AppInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppInFolder.ModifiedById))]
		public virtual List<OAuth20AppInFolder> CollectionOfOAuth20AppInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppInTag">See more about the OAuth20AppInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppInTag.CreatedById))]
		public virtual List<OAuth20AppInTag> CollectionOfOAuth20AppInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppInTag">See more about the OAuth20AppInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppInTag.ModifiedById))]
		public virtual List<OAuth20AppInTag> CollectionOfOAuth20AppInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppTag">See more about the OAuth20AppTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppTag.CreatedById))]
		public virtual List<OAuth20AppTag> CollectionOfOAuth20AppTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuth20AppTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppTag">See more about the OAuth20AppTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppTag.ModifiedById))]
		public virtual List<OAuth20AppTag> CollectionOfOAuth20AppTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthAppAllowedUser by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppAllowedUser">See more about the OAuthAppAllowedUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppAllowedUser.CreatedById))]
		public virtual List<OAuthAppAllowedUser> CollectionOfOAuthAppAllowedUserByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthAppAllowedUser by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppAllowedUser">See more about the OAuthAppAllowedUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppAllowedUser.ModifiedById))]
		public virtual List<OAuthAppAllowedUser> CollectionOfOAuthAppAllowedUserByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthAppExtraParams by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppExtraParams">See more about the OAuthAppExtraParams model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppExtraParams.CreatedById))]
		public virtual List<OAuthAppExtraParams> CollectionOfOAuthAppExtraParamsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthAppExtraParams by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppExtraParams">See more about the OAuthAppExtraParams model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppExtraParams.ModifiedById))]
		public virtual List<OAuthAppExtraParams> CollectionOfOAuthAppExtraParamsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthApplications by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthApplications">See more about the OAuthApplications model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthApplications.CreatedById))]
		public virtual List<OAuthApplications> CollectionOfOAuthApplicationsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthApplications by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthApplications">See more about the OAuthApplications model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthApplications.ModifiedById))]
		public virtual List<OAuthApplications> CollectionOfOAuthApplicationsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthAppScope by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppScope">See more about the OAuthAppScope model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppScope.CreatedById))]
		public virtual List<OAuthAppScope> CollectionOfOAuthAppScopeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthAppScope by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppScope">See more about the OAuthAppScope model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppScope.ModifiedById))]
		public virtual List<OAuthAppScope> CollectionOfOAuthAppScopeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthClientApp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthClientApp">See more about the OAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthClientApp.CreatedById))]
		public virtual List<OAuthClientApp> CollectionOfOAuthClientAppByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthClientApp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthClientApp">See more about the OAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthClientApp.ModifiedById))]
		public virtual List<OAuthClientApp> CollectionOfOAuthClientAppByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthClientAppStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthClientAppStatus">See more about the OAuthClientAppStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthClientAppStatus.CreatedById))]
		public virtual List<OAuthClientAppStatus> CollectionOfOAuthClientAppStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthClientAppStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthClientAppStatus">See more about the OAuthClientAppStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthClientAppStatus.ModifiedById))]
		public virtual List<OAuthClientAppStatus> CollectionOfOAuthClientAppStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthConsentInfo by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthConsentInfo">See more about the OAuthConsentInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthConsentInfo.CreatedById))]
		public virtual List<OAuthConsentInfo> CollectionOfOAuthConsentInfoByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthConsentInfo by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthConsentInfo">See more about the OAuthConsentInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthConsentInfo.ModifiedById))]
		public virtual List<OAuthConsentInfo> CollectionOfOAuthConsentInfoByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthConsentMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthConsentMode">See more about the OAuthConsentMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthConsentMode.CreatedById))]
		public virtual List<OAuthConsentMode> CollectionOfOAuthConsentModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthConsentMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthConsentMode">See more about the OAuthConsentMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthConsentMode.ModifiedById))]
		public virtual List<OAuthConsentMode> CollectionOfOAuthConsentModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthDelegationGrant by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant">See more about the OAuthDelegationGrant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant.CreatedById))]
		public virtual List<OAuthDelegationGrant> CollectionOfOAuthDelegationGrantByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthDelegationGrant by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant">See more about the OAuthDelegationGrant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant.ModifiedById))]
		public virtual List<OAuthDelegationGrant> CollectionOfOAuthDelegationGrantByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthGrantType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthGrantType">See more about the OAuthGrantType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthGrantType.CreatedById))]
		public virtual List<OAuthGrantType> CollectionOfOAuthGrantTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthGrantType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthGrantType">See more about the OAuthGrantType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthGrantType.ModifiedById))]
		public virtual List<OAuthGrantType> CollectionOfOAuthGrantTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthGrantTypeInClient by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthGrantTypeInClient">See more about the OAuthGrantTypeInClient model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthGrantTypeInClient.CreatedById))]
		public virtual List<OAuthGrantTypeInClient> CollectionOfOAuthGrantTypeInClientByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthGrantTypeInClient by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthGrantTypeInClient">See more about the OAuthGrantTypeInClient model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthGrantTypeInClient.ModifiedById))]
		public virtual List<OAuthGrantTypeInClient> CollectionOfOAuthGrantTypeInClientByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthResource by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthResource">See more about the OAuthResource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthResource.CreatedById))]
		public virtual List<OAuthResource> CollectionOfOAuthResourceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthResource by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthResource">See more about the OAuthResource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthResource.ModifiedById))]
		public virtual List<OAuthResource> CollectionOfOAuthResourceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthResourceInClient by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthResourceInClient">See more about the OAuthResourceInClient model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthResourceInClient.CreatedById))]
		public virtual List<OAuthResourceInClient> CollectionOfOAuthResourceInClientByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthResourceInClient by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthResourceInClient">See more about the OAuthResourceInClient model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthResourceInClient.ModifiedById))]
		public virtual List<OAuthResourceInClient> CollectionOfOAuthResourceInClientByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthTokenExchangeTrustedClientApp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthTokenExchangeTrustedClientApp">See more about the OAuthTokenExchangeTrustedClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthTokenExchangeTrustedClientApp.CreatedById))]
		public virtual List<OAuthTokenExchangeTrustedClientApp> CollectionOfOAuthTokenExchangeTrustedClientAppByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthTokenExchangeTrustedClientApp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthTokenExchangeTrustedClientApp">See more about the OAuthTokenExchangeTrustedClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthTokenExchangeTrustedClientApp.ModifiedById))]
		public virtual List<OAuthTokenExchangeTrustedClientApp> CollectionOfOAuthTokenExchangeTrustedClientAppByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OAuthTokenStorage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthTokenStorage">See more about the OAuthTokenStorage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthTokenStorage.CreatedById))]
		public virtual List<OAuthTokenStorage> CollectionOfOAuthTokenStorageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OAuthTokenStorage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthTokenStorage">See more about the OAuthTokenStorage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthTokenStorage.ModifiedById))]
		public virtual List<OAuthTokenStorage> CollectionOfOAuthTokenStorageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OidcUserIdentity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OidcUserIdentity">See more about the OidcUserIdentity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OidcUserIdentity.CreatedById))]
		public virtual List<OidcUserIdentity> CollectionOfOidcUserIdentityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OidcUserIdentity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OidcUserIdentity">See more about the OidcUserIdentity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OidcUserIdentity.ModifiedById))]
		public virtual List<OidcUserIdentity> CollectionOfOidcUserIdentityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OidcUserMatchingRule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OidcUserMatchingRule">See more about the OidcUserMatchingRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OidcUserMatchingRule.CreatedById))]
		public virtual List<OidcUserMatchingRule> CollectionOfOidcUserMatchingRuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OidcUserMatchingRule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OidcUserMatchingRule">See more about the OidcUserMatchingRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OidcUserMatchingRule.ModifiedById))]
		public virtual List<OidcUserMatchingRule> CollectionOfOidcUserMatchingRuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmnichannelChatStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmnichannelChatStatus">See more about the OmnichannelChatStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmnichannelChatStatus.CreatedById))]
		public virtual List<OmnichannelChatStatus> CollectionOfOmnichannelChatStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmnichannelChatStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmnichannelChatStatus">See more about the OmnichannelChatStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmnichannelChatStatus.ModifiedById))]
		public virtual List<OmnichannelChatStatus> CollectionOfOmnichannelChatStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmnichannelMessageFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile">See more about the OmnichannelMessageFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile.CreatedById))]
		public virtual List<OmnichannelMessageFile> CollectionOfOmnichannelMessageFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmnichannelMessageFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile">See more about the OmnichannelMessageFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile.LockedById))]
		public virtual List<OmnichannelMessageFile> CollectionOfOmnichannelMessageFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of OmnichannelMessageFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile">See more about the OmnichannelMessageFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile.ModifiedById))]
		public virtual List<OmnichannelMessageFile> CollectionOfOmnichannelMessageFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatAction by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatAction">See more about the OmniChatAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatAction.CreatedById))]
		public virtual List<OmniChatAction> CollectionOfOmniChatActionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatAction by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatAction">See more about the OmniChatAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatAction.ModifiedById))]
		public virtual List<OmniChatAction> CollectionOfOmniChatActionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniChat by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.ContactId))]
		public virtual List<OmniChat> CollectionOfOmniChatByContact { get; set; }

		/// <summary>
		/// Collection of OmniChat by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.CreatedById))]
		public virtual List<OmniChat> CollectionOfOmniChatByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniChat by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.ModifiedById))]
		public virtual List<OmniChat> CollectionOfOmniChatByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFile">See more about the OmniChatFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFile.CreatedById))]
		public virtual List<OmniChatFile> CollectionOfOmniChatFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFile">See more about the OmniChatFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFile.LockedById))]
		public virtual List<OmniChatFile> CollectionOfOmniChatFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFile">See more about the OmniChatFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFile.ModifiedById))]
		public virtual List<OmniChatFile> CollectionOfOmniChatFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFolder">See more about the OmniChatFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFolder.CreatedById))]
		public virtual List<OmniChatFolder> CollectionOfOmniChatFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFolder">See more about the OmniChatFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFolder.ModifiedById))]
		public virtual List<OmniChatFolder> CollectionOfOmniChatFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatInFolder">See more about the OmniChatInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatInFolder.CreatedById))]
		public virtual List<OmniChatInFolder> CollectionOfOmniChatInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatInFolder">See more about the OmniChatInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatInFolder.ModifiedById))]
		public virtual List<OmniChatInFolder> CollectionOfOmniChatInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatInTag">See more about the OmniChatInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatInTag.CreatedById))]
		public virtual List<OmniChatInTag> CollectionOfOmniChatInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatInTag">See more about the OmniChatInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatInTag.ModifiedById))]
		public virtual List<OmniChatInTag> CollectionOfOmniChatInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatTag">See more about the OmniChatTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatTag.CreatedById))]
		public virtual List<OmniChatTag> CollectionOfOmniChatTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniChatTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatTag">See more about the OmniChatTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatTag.ModifiedById))]
		public virtual List<OmniChatTag> CollectionOfOmniChatTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniMesMacrosDetails by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniMesMacrosDetails">See more about the OmniMesMacrosDetails model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniMesMacrosDetails.CreatedById))]
		public virtual List<OmniMesMacrosDetails> CollectionOfOmniMesMacrosDetailsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniMesMacrosDetails by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniMesMacrosDetails">See more about the OmniMesMacrosDetails model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniMesMacrosDetails.ModifiedById))]
		public virtual List<OmniMesMacrosDetails> CollectionOfOmniMesMacrosDetailsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OmniMessageMacros by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniMessageMacros">See more about the OmniMessageMacros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniMessageMacros.CreatedById))]
		public virtual List<OmniMessageMacros> CollectionOfOmniMessageMacrosByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OmniMessageMacros by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniMessageMacros">See more about the OmniMessageMacros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniMessageMacros.ModifiedById))]
		public virtual List<OmniMessageMacros> CollectionOfOmniMessageMacrosByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OpenAIModel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OpenAIModel">See more about the OpenAIModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OpenAIModel.CreatedById))]
		public virtual List<OpenAIModel> CollectionOfOpenAIModelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OpenAIModel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OpenAIModel">See more about the OpenAIModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OpenAIModel.ModifiedById))]
		public virtual List<OpenAIModel> CollectionOfOpenAIModelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OpenIdFieldNameMap by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OpenIdFieldNameMap">See more about the OpenIdFieldNameMap model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OpenIdFieldNameMap.CreatedById))]
		public virtual List<OpenIdFieldNameMap> CollectionOfOpenIdFieldNameMapByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OpenIdFieldNameMap by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OpenIdFieldNameMap">See more about the OpenIdFieldNameMap model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OpenIdFieldNameMap.ModifiedById))]
		public virtual List<OpenIdFieldNameMap> CollectionOfOpenIdFieldNameMapByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OperatorRoutingRules by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorRoutingRules">See more about the OperatorRoutingRules model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorRoutingRules.CreatedById))]
		public virtual List<OperatorRoutingRules> CollectionOfOperatorRoutingRulesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OperatorRoutingRules by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorRoutingRules">See more about the OperatorRoutingRules model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorRoutingRules.ModifiedById))]
		public virtual List<OperatorRoutingRules> CollectionOfOperatorRoutingRulesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OperatorSession by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorSession">See more about the OperatorSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorSession.CreatedById))]
		public virtual List<OperatorSession> CollectionOfOperatorSessionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OperatorSession by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorSession">See more about the OperatorSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorSession.ModifiedById))]
		public virtual List<OperatorSession> CollectionOfOperatorSessionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OperatorState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorState">See more about the OperatorState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorState.CreatedById))]
		public virtual List<OperatorState> CollectionOfOperatorStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OperatorState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorState">See more about the OperatorState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorState.ModifiedById))]
		public virtual List<OperatorState> CollectionOfOperatorStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OperatorTemplateUsage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorTemplateUsage">See more about the OperatorTemplateUsage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorTemplateUsage.CreatedById))]
		public virtual List<OperatorTemplateUsage> CollectionOfOperatorTemplateUsageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OperatorTemplateUsage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorTemplateUsage">See more about the OperatorTemplateUsage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorTemplateUsage.ModifiedById))]
		public virtual List<OperatorTemplateUsage> CollectionOfOperatorTemplateUsageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OptionalFuncSspRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OptionalFuncSspRole">See more about the OptionalFuncSspRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OptionalFuncSspRole.CreatedById))]
		public virtual List<OptionalFuncSspRole> CollectionOfOptionalFuncSspRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OptionalFuncSspRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OptionalFuncSspRole">See more about the OptionalFuncSspRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OptionalFuncSspRole.ModifiedById))]
		public virtual List<OptionalFuncSspRole> CollectionOfOptionalFuncSspRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OrganizationProperty by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OrganizationProperty">See more about the OrganizationProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OrganizationProperty.CreatedById))]
		public virtual List<OrganizationProperty> CollectionOfOrganizationPropertyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OrganizationProperty by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OrganizationProperty">See more about the OrganizationProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OrganizationProperty.ModifiedById))]
		public virtual List<OrganizationProperty> CollectionOfOrganizationPropertyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of OrgStructureUnit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OrgStructureUnit">See more about the OrgStructureUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OrgStructureUnit.CreatedById))]
		public virtual List<OrgStructureUnit> CollectionOfOrgStructureUnitByCreatedBy { get; set; }

		/// <summary>
		/// Collection of OrgStructureUnit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OrgStructureUnit">See more about the OrgStructureUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OrgStructureUnit.ModifiedById))]
		public virtual List<OrgStructureUnit> CollectionOfOrgStructureUnitByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PackageCompilationState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PackageCompilationState">See more about the PackageCompilationState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PackageCompilationState.CreatedById))]
		public virtual List<PackageCompilationState> CollectionOfPackageCompilationStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PackageCompilationState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PackageCompilationState">See more about the PackageCompilationState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PackageCompilationState.ModifiedById))]
		public virtual List<PackageCompilationState> CollectionOfPackageCompilationStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PageTemplate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PageTemplate">See more about the PageTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PageTemplate.CreatedById))]
		public virtual List<PageTemplate> CollectionOfPageTemplateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PageTemplate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PageTemplate">See more about the PageTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PageTemplate.ModifiedById))]
		public virtual List<PageTemplate> CollectionOfPageTemplateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ParticipantResponse by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ParticipantResponse">See more about the ParticipantResponse model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ParticipantResponse.CreatedById))]
		public virtual List<ParticipantResponse> CollectionOfParticipantResponseByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ParticipantResponse by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ParticipantResponse">See more about the ParticipantResponse model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ParticipantResponse.ModifiedById))]
		public virtual List<ParticipantResponse> CollectionOfParticipantResponseByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Period by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Period">See more about the Period model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Period.CreatedById))]
		public virtual List<Period> CollectionOfPeriodByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Period by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Period">See more about the Period model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Period.ModifiedById))]
		public virtual List<Period> CollectionOfPeriodByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PeriodicitySettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PeriodicitySettings">See more about the PeriodicitySettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PeriodicitySettings.CreatedById))]
		public virtual List<PeriodicitySettings> CollectionOfPeriodicitySettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PeriodicitySettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PeriodicitySettings">See more about the PeriodicitySettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PeriodicitySettings.ModifiedById))]
		public virtual List<PeriodicitySettings> CollectionOfPeriodicitySettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PeriodType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PeriodType">See more about the PeriodType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PeriodType.CreatedById))]
		public virtual List<PeriodType> CollectionOfPeriodTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PeriodType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PeriodType">See more about the PeriodType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PeriodType.ModifiedById))]
		public virtual List<PeriodType> CollectionOfPeriodTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Playbook by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Playbook">See more about the Playbook model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Playbook.CreatedById))]
		public virtual List<Playbook> CollectionOfPlaybookByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Playbook by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Playbook">See more about the Playbook model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Playbook.ModifiedById))]
		public virtual List<Playbook> CollectionOfPlaybookByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Portal_SysModule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Portal_SysModule">See more about the Portal_SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Portal_SysModule.CreatedById))]
		public virtual List<Portal_SysModule> CollectionOfPortal_SysModuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Portal_SysModule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Portal_SysModule">See more about the Portal_SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Portal_SysModule.ModifiedById))]
		public virtual List<Portal_SysModule> CollectionOfPortal_SysModuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PortalColumnAccessList by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PortalColumnAccessList">See more about the PortalColumnAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PortalColumnAccessList.CreatedById))]
		public virtual List<PortalColumnAccessList> CollectionOfPortalColumnAccessListByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PortalColumnAccessList by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PortalColumnAccessList">See more about the PortalColumnAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PortalColumnAccessList.ModifiedById))]
		public virtual List<PortalColumnAccessList> CollectionOfPortalColumnAccessListByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PortalSchemaAccessList by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PortalSchemaAccessList">See more about the PortalSchemaAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PortalSchemaAccessList.CreatedById))]
		public virtual List<PortalSchemaAccessList> CollectionOfPortalSchemaAccessListByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PortalSchemaAccessList by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PortalSchemaAccessList">See more about the PortalSchemaAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PortalSchemaAccessList.ModifiedById))]
		public virtual List<PortalSchemaAccessList> CollectionOfPortalSchemaAccessListByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProcessInDetails by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessInDetails">See more about the ProcessInDetails model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessInDetails.CreatedById))]
		public virtual List<ProcessInDetails> CollectionOfProcessInDetailsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProcessInDetails by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessInDetails">See more about the ProcessInDetails model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessInDetails.ModifiedById))]
		public virtual List<ProcessInDetails> CollectionOfProcessInDetailsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProcessInModules by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessInModules">See more about the ProcessInModules model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessInModules.CreatedById))]
		public virtual List<ProcessInModules> CollectionOfProcessInModulesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProcessInModules by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessInModules">See more about the ProcessInModules model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessInModules.ModifiedById))]
		public virtual List<ProcessInModules> CollectionOfProcessInModulesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProcessSchemaType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessSchemaType">See more about the ProcessSchemaType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessSchemaType.CreatedById))]
		public virtual List<ProcessSchemaType> CollectionOfProcessSchemaTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProcessSchemaType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessSchemaType">See more about the ProcessSchemaType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessSchemaType.ModifiedById))]
		public virtual List<ProcessSchemaType> CollectionOfProcessSchemaTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProcessSequenceElement by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessSequenceElement">See more about the ProcessSequenceElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessSequenceElement.CreatedById))]
		public virtual List<ProcessSequenceElement> CollectionOfProcessSequenceElementByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProcessSequenceElement by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessSequenceElement">See more about the ProcessSequenceElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessSequenceElement.ModifiedById))]
		public virtual List<ProcessSequenceElement> CollectionOfProcessSequenceElementByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Product by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Product">See more about the Product model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Product.CreatedById))]
		public virtual List<Product> CollectionOfProductByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Product by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Product">See more about the Product model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Product.ModifiedById))]
		public virtual List<Product> CollectionOfProductByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Product by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Product">See more about the Product model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Product.OwnerId))]
		public virtual List<Product> CollectionOfProductByOwner { get; set; }

		/// <summary>
		/// Collection of ProductEntry by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductEntry">See more about the ProductEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductEntry.CreatedById))]
		public virtual List<ProductEntry> CollectionOfProductEntryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProductEntry by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductEntry">See more about the ProductEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductEntry.ModifiedById))]
		public virtual List<ProductEntry> CollectionOfProductEntryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProductFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFile">See more about the ProductFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFile.CreatedById))]
		public virtual List<ProductFile> CollectionOfProductFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProductFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFile">See more about the ProductFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFile.LockedById))]
		public virtual List<ProductFile> CollectionOfProductFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of ProductFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFile">See more about the ProductFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFile.ModifiedById))]
		public virtual List<ProductFile> CollectionOfProductFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProductFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFolder">See more about the ProductFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFolder.CreatedById))]
		public virtual List<ProductFolder> CollectionOfProductFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProductFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFolder">See more about the ProductFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFolder.ModifiedById))]
		public virtual List<ProductFolder> CollectionOfProductFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProductInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductInFolder">See more about the ProductInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductInFolder.CreatedById))]
		public virtual List<ProductInFolder> CollectionOfProductInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProductInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductInFolder">See more about the ProductInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductInFolder.ModifiedById))]
		public virtual List<ProductInFolder> CollectionOfProductInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProductInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductInTag">See more about the ProductInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductInTag.CreatedById))]
		public virtual List<ProductInTag> CollectionOfProductInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProductInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductInTag">See more about the ProductInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductInTag.ModifiedById))]
		public virtual List<ProductInTag> CollectionOfProductInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProductSource by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductSource">See more about the ProductSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductSource.CreatedById))]
		public virtual List<ProductSource> CollectionOfProductSourceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProductSource by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductSource">See more about the ProductSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductSource.ModifiedById))]
		public virtual List<ProductSource> CollectionOfProductSourceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProductTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductTag">See more about the ProductTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductTag.CreatedById))]
		public virtual List<ProductTag> CollectionOfProductTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProductTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductTag">See more about the ProductTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductTag.ModifiedById))]
		public virtual List<ProductTag> CollectionOfProductTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ProductType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductType">See more about the ProductType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductType.CreatedById))]
		public virtual List<ProductType> CollectionOfProductTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ProductType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductType">See more about the ProductType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductType.ModifiedById))]
		public virtual List<ProductType> CollectionOfProductTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PropositionResult by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PropositionResult">See more about the PropositionResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PropositionResult.CreatedById))]
		public virtual List<PropositionResult> CollectionOfPropositionResultByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PropositionResult by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PropositionResult">See more about the PropositionResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PropositionResult.ModifiedById))]
		public virtual List<PropositionResult> CollectionOfPropositionResultByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PushNotificationHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PushNotificationHistory">See more about the PushNotificationHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PushNotificationHistory.CreatedById))]
		public virtual List<PushNotificationHistory> CollectionOfPushNotificationHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PushNotificationHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PushNotificationHistory">See more about the PushNotificationHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PushNotificationHistory.ModifiedById))]
		public virtual List<PushNotificationHistory> CollectionOfPushNotificationHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PushNotificationService by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PushNotificationService">See more about the PushNotificationService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PushNotificationService.CreatedById))]
		public virtual List<PushNotificationService> CollectionOfPushNotificationServiceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PushNotificationService by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PushNotificationService">See more about the PushNotificationService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PushNotificationService.ModifiedById))]
		public virtual List<PushNotificationService> CollectionOfPushNotificationServiceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of PushNotificationToken by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PushNotificationToken">See more about the PushNotificationToken model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PushNotificationToken.CreatedById))]
		public virtual List<PushNotificationToken> CollectionOfPushNotificationTokenByCreatedBy { get; set; }

		/// <summary>
		/// Collection of PushNotificationToken by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PushNotificationToken">See more about the PushNotificationToken model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PushNotificationToken.ModifiedById))]
		public virtual List<PushNotificationToken> CollectionOfPushNotificationTokenByModifiedBy { get; set; }

		/// <summary>
		/// Collection of QuickAddItem by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddItem">See more about the QuickAddItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddItem.CreatedById))]
		public virtual List<QuickAddItem> CollectionOfQuickAddItemByCreatedBy { get; set; }

		/// <summary>
		/// Collection of QuickAddItem by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddItem">See more about the QuickAddItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddItem.ModifiedById))]
		public virtual List<QuickAddItem> CollectionOfQuickAddItemByModifiedBy { get; set; }

		/// <summary>
		/// Collection of QuickAddMenuItem by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddMenuItem">See more about the QuickAddMenuItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddMenuItem.CreatedById))]
		public virtual List<QuickAddMenuItem> CollectionOfQuickAddMenuItemByCreatedBy { get; set; }

		/// <summary>
		/// Collection of QuickAddMenuItem by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddMenuItem">See more about the QuickAddMenuItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddMenuItem.ModifiedById))]
		public virtual List<QuickAddMenuItem> CollectionOfQuickAddMenuItemByModifiedBy { get; set; }

		/// <summary>
		/// Collection of QuickAddMenuSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddMenuSettings">See more about the QuickAddMenuSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddMenuSettings.CreatedById))]
		public virtual List<QuickAddMenuSettings> CollectionOfQuickAddMenuSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of QuickAddMenuSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddMenuSettings">See more about the QuickAddMenuSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddMenuSettings.ModifiedById))]
		public virtual List<QuickAddMenuSettings> CollectionOfQuickAddMenuSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of QuickDialUserSettings by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickDialUserSettings">See more about the QuickDialUserSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickDialUserSettings.ContactId))]
		public virtual List<QuickDialUserSettings> CollectionOfQuickDialUserSettingsByContact { get; set; }

		/// <summary>
		/// Collection of QuickDialUserSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickDialUserSettings">See more about the QuickDialUserSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickDialUserSettings.CreatedById))]
		public virtual List<QuickDialUserSettings> CollectionOfQuickDialUserSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of QuickDialUserSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickDialUserSettings">See more about the QuickDialUserSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickDialUserSettings.ModifiedById))]
		public virtual List<QuickDialUserSettings> CollectionOfQuickDialUserSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ReasonForLeaving by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReasonForLeaving">See more about the ReasonForLeaving model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReasonForLeaving.CreatedById))]
		public virtual List<ReasonForLeaving> CollectionOfReasonForLeavingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ReasonForLeaving by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReasonForLeaving">See more about the ReasonForLeaving model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReasonForLeaving.ModifiedById))]
		public virtual List<ReasonForLeaving> CollectionOfReasonForLeavingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RedirectUrlInOAuthClientApp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RedirectUrlInOAuthClientApp">See more about the RedirectUrlInOAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RedirectUrlInOAuthClientApp.CreatedById))]
		public virtual List<RedirectUrlInOAuthClientApp> CollectionOfRedirectUrlInOAuthClientAppByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RedirectUrlInOAuthClientApp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RedirectUrlInOAuthClientApp">See more about the RedirectUrlInOAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RedirectUrlInOAuthClientApp.ModifiedById))]
		public virtual List<RedirectUrlInOAuthClientApp> CollectionOfRedirectUrlInOAuthClientAppByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ReferralChasingOptions by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReferralChasingOptions">See more about the ReferralChasingOptions model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReferralChasingOptions.CreatedById))]
		public virtual List<ReferralChasingOptions> CollectionOfReferralChasingOptionsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ReferralChasingOptions by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReferralChasingOptions">See more about the ReferralChasingOptions model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReferralChasingOptions.ModifiedById))]
		public virtual List<ReferralChasingOptions> CollectionOfReferralChasingOptionsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Region by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Region">See more about the Region model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Region.CreatedById))]
		public virtual List<Region> CollectionOfRegionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Region by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Region">See more about the Region model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Region.ModifiedById))]
		public virtual List<Region> CollectionOfRegionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationConnectionType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationConnectionType">See more about the RelationConnectionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationConnectionType.CreatedById))]
		public virtual List<RelationConnectionType> CollectionOfRelationConnectionTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationConnectionType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationConnectionType">See more about the RelationConnectionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationConnectionType.ModifiedById))]
		public virtual List<RelationConnectionType> CollectionOfRelationConnectionTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationEntInDiagram by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationEntInDiagram">See more about the RelationEntInDiagram model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationEntInDiagram.CreatedById))]
		public virtual List<RelationEntInDiagram> CollectionOfRelationEntInDiagramByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationEntInDiagram by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationEntInDiagram">See more about the RelationEntInDiagram model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationEntInDiagram.ModifiedById))]
		public virtual List<RelationEntInDiagram> CollectionOfRelationEntInDiagramByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationEntityInGroup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationEntityInGroup">See more about the RelationEntityInGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationEntityInGroup.CreatedById))]
		public virtual List<RelationEntityInGroup> CollectionOfRelationEntityInGroupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationEntityInGroup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationEntityInGroup">See more about the RelationEntityInGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationEntityInGroup.ModifiedById))]
		public virtual List<RelationEntityInGroup> CollectionOfRelationEntityInGroupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Relationship by column ContactAId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Relationship">See more about the Relationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Relationship.ContactAId))]
		public virtual List<Relationship> CollectionOfRelationshipByContactA { get; set; }

		/// <summary>
		/// Collection of Relationship by column ContactBId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Relationship">See more about the Relationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Relationship.ContactBId))]
		public virtual List<Relationship> CollectionOfRelationshipByContactB { get; set; }

		/// <summary>
		/// Collection of Relationship by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Relationship">See more about the Relationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Relationship.CreatedById))]
		public virtual List<Relationship> CollectionOfRelationshipByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Relationship by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Relationship">See more about the Relationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Relationship.ModifiedById))]
		public virtual List<Relationship> CollectionOfRelationshipByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationshipConnection by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipConnection">See more about the RelationshipConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipConnection.CreatedById))]
		public virtual List<RelationshipConnection> CollectionOfRelationshipConnectionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationshipConnection by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipConnection">See more about the RelationshipConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipConnection.ModifiedById))]
		public virtual List<RelationshipConnection> CollectionOfRelationshipConnectionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationshipDiagram by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipDiagram">See more about the RelationshipDiagram model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipDiagram.CreatedById))]
		public virtual List<RelationshipDiagram> CollectionOfRelationshipDiagramByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationshipDiagram by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipDiagram">See more about the RelationshipDiagram model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipDiagram.ModifiedById))]
		public virtual List<RelationshipDiagram> CollectionOfRelationshipDiagramByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationshipEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipEntity">See more about the RelationshipEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipEntity.CreatedById))]
		public virtual List<RelationshipEntity> CollectionOfRelationshipEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationshipEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipEntity">See more about the RelationshipEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipEntity.ModifiedById))]
		public virtual List<RelationshipEntity> CollectionOfRelationshipEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationshipGroup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipGroup">See more about the RelationshipGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipGroup.CreatedById))]
		public virtual List<RelationshipGroup> CollectionOfRelationshipGroupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationshipGroup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipGroup">See more about the RelationshipGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipGroup.ModifiedById))]
		public virtual List<RelationshipGroup> CollectionOfRelationshipGroupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationType">See more about the RelationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationType.CreatedById))]
		public virtual List<RelationType> CollectionOfRelationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationType">See more about the RelationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationType.ModifiedById))]
		public virtual List<RelationType> CollectionOfRelationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RelationTypePosition by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationTypePosition">See more about the RelationTypePosition model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationTypePosition.CreatedById))]
		public virtual List<RelationTypePosition> CollectionOfRelationTypePositionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RelationTypePosition by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationTypePosition">See more about the RelationTypePosition model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationTypePosition.ModifiedById))]
		public virtual List<RelationTypePosition> CollectionOfRelationTypePositionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Reminding by column AuthorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Reminding">See more about the Reminding model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Reminding.AuthorId))]
		public virtual List<Reminding> CollectionOfRemindingByAuthor { get; set; }

		/// <summary>
		/// Collection of Reminding by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Reminding">See more about the Reminding model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Reminding.ContactId))]
		public virtual List<Reminding> CollectionOfRemindingByContact { get; set; }

		/// <summary>
		/// Collection of Reminding by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Reminding">See more about the Reminding model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Reminding.CreatedById))]
		public virtual List<Reminding> CollectionOfRemindingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Reminding by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Reminding">See more about the Reminding model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Reminding.ModifiedById))]
		public virtual List<Reminding> CollectionOfRemindingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RemindingSource by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RemindingSource">See more about the RemindingSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RemindingSource.CreatedById))]
		public virtual List<RemindingSource> CollectionOfRemindingSourceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RemindingSource by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RemindingSource">See more about the RemindingSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RemindingSource.ModifiedById))]
		public virtual List<RemindingSource> CollectionOfRemindingSourceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RemindInterval by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RemindInterval">See more about the RemindInterval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RemindInterval.CreatedById))]
		public virtual List<RemindInterval> CollectionOfRemindIntervalByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RemindInterval by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RemindInterval">See more about the RemindInterval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RemindInterval.ModifiedById))]
		public virtual List<RemindInterval> CollectionOfRemindIntervalByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Report by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Report">See more about the Report model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Report.CreatedById))]
		public virtual List<Report> CollectionOfReportByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Report by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Report">See more about the Report model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Report.ModifiedById))]
		public virtual List<Report> CollectionOfReportByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ReportFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReportFolder">See more about the ReportFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReportFolder.CreatedById))]
		public virtual List<ReportFolder> CollectionOfReportFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ReportFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReportFolder">See more about the ReportFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReportFolder.ModifiedById))]
		public virtual List<ReportFolder> CollectionOfReportFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ReportInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReportInFolder">See more about the ReportInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReportInFolder.CreatedById))]
		public virtual List<ReportInFolder> CollectionOfReportInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ReportInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReportInFolder">See more about the ReportInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReportInFolder.ModifiedById))]
		public virtual List<ReportInFolder> CollectionOfReportInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ResolvedLookupConflict by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ResolvedLookupConflict">See more about the ResolvedLookupConflict model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ResolvedLookupConflict.CreatedById))]
		public virtual List<ResolvedLookupConflict> CollectionOfResolvedLookupConflictByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ResolvedLookupConflict by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ResolvedLookupConflict">See more about the ResolvedLookupConflict model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ResolvedLookupConflict.ModifiedById))]
		public virtual List<ResolvedLookupConflict> CollectionOfResolvedLookupConflictByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RuleRelation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RuleRelation">See more about the RuleRelation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RuleRelation.CreatedById))]
		public virtual List<RuleRelation> CollectionOfRuleRelationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RuleRelation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RuleRelation">See more about the RuleRelation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RuleRelation.ModifiedById))]
		public virtual List<RuleRelation> CollectionOfRuleRelationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RuleRelationSections by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RuleRelationSections">See more about the RuleRelationSections model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RuleRelationSections.CreatedById))]
		public virtual List<RuleRelationSections> CollectionOfRuleRelationSectionsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RuleRelationSections by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RuleRelationSections">See more about the RuleRelationSections model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RuleRelationSections.ModifiedById))]
		public virtual List<RuleRelationSections> CollectionOfRuleRelationSectionsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of RunButtonProcessList by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RunButtonProcessList">See more about the RunButtonProcessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RunButtonProcessList.CreatedById))]
		public virtual List<RunButtonProcessList> CollectionOfRunButtonProcessListByCreatedBy { get; set; }

		/// <summary>
		/// Collection of RunButtonProcessList by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RunButtonProcessList">See more about the RunButtonProcessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RunButtonProcessList.ModifiedById))]
		public virtual List<RunButtonProcessList> CollectionOfRunButtonProcessListByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Salary by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Salary">See more about the Salary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Salary.CreatedById))]
		public virtual List<Salary> CollectionOfSalaryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Salary by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Salary">See more about the Salary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Salary.ModifiedById))]
		public virtual List<Salary> CollectionOfSalaryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SAMLFieldNameConverter by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SAMLFieldNameConverter">See more about the SAMLFieldNameConverter model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SAMLFieldNameConverter.CreatedById))]
		public virtual List<SAMLFieldNameConverter> CollectionOfSAMLFieldNameConverterByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SAMLFieldNameConverter by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SAMLFieldNameConverter">See more about the SAMLFieldNameConverter model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SAMLFieldNameConverter.ModifiedById))]
		public virtual List<SAMLFieldNameConverter> CollectionOfSAMLFieldNameConverterByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SamlIdpCertificate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlIdpCertificate">See more about the SamlIdpCertificate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlIdpCertificate.CreatedById))]
		public virtual List<SamlIdpCertificate> CollectionOfSamlIdpCertificateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SamlIdpCertificate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlIdpCertificate">See more about the SamlIdpCertificate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlIdpCertificate.ModifiedById))]
		public virtual List<SamlIdpCertificate> CollectionOfSamlIdpCertificateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SamlIdpCertificateView by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlIdpCertificateView">See more about the SamlIdpCertificateView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlIdpCertificateView.CreatedById))]
		public virtual List<SamlIdpCertificateView> CollectionOfSamlIdpCertificateViewByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SamlIdpCertificateView by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlIdpCertificateView">See more about the SamlIdpCertificateView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlIdpCertificateView.ModifiedById))]
		public virtual List<SamlIdpCertificateView> CollectionOfSamlIdpCertificateViewByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SamlResponse by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlResponse">See more about the SamlResponse model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlResponse.ContactId))]
		public virtual List<SamlResponse> CollectionOfSamlResponseByContact { get; set; }

		/// <summary>
		/// Collection of SamlResponse by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlResponse">See more about the SamlResponse model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlResponse.CreatedById))]
		public virtual List<SamlResponse> CollectionOfSamlResponseByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SamlResponse by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlResponse">See more about the SamlResponse model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlResponse.ModifiedById))]
		public virtual List<SamlResponse> CollectionOfSamlResponseByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ScoringModel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ScoringModel">See more about the ScoringModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ScoringModel.CreatedById))]
		public virtual List<ScoringModel> CollectionOfScoringModelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ScoringModel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ScoringModel">See more about the ScoringModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ScoringModel.ModifiedById))]
		public virtual List<ScoringModel> CollectionOfScoringModelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ScoringRule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ScoringRule">See more about the ScoringRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ScoringRule.CreatedById))]
		public virtual List<ScoringRule> CollectionOfScoringRuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ScoringRule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ScoringRule">See more about the ScoringRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ScoringRule.ModifiedById))]
		public virtual List<ScoringRule> CollectionOfScoringRuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SearchSetting by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SearchSetting">See more about the SearchSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SearchSetting.CreatedById))]
		public virtual List<SearchSetting> CollectionOfSearchSettingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SearchSetting by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SearchSetting">See more about the SearchSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SearchSetting.ModifiedById))]
		public virtual List<SearchSetting> CollectionOfSearchSettingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SecFolderTreeFavorite by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SecFolderTreeFavorite">See more about the SecFolderTreeFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SecFolderTreeFavorite.CreatedById))]
		public virtual List<SecFolderTreeFavorite> CollectionOfSecFolderTreeFavoriteByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SecFolderTreeFavorite by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SecFolderTreeFavorite">See more about the SecFolderTreeFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SecFolderTreeFavorite.ModifiedById))]
		public virtual List<SecFolderTreeFavorite> CollectionOfSecFolderTreeFavoriteByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SectionUIType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SectionUIType">See more about the SectionUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SectionUIType.CreatedById))]
		public virtual List<SectionUIType> CollectionOfSectionUITypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SectionUIType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SectionUIType">See more about the SectionUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SectionUIType.ModifiedById))]
		public virtual List<SectionUIType> CollectionOfSectionUITypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SecuredFolderFavorite by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SecuredFolderFavorite">See more about the SecuredFolderFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SecuredFolderFavorite.CreatedById))]
		public virtual List<SecuredFolderFavorite> CollectionOfSecuredFolderFavoriteByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SecuredFolderFavorite by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SecuredFolderFavorite">See more about the SecuredFolderFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SecuredFolderFavorite.ModifiedById))]
		public virtual List<SecuredFolderFavorite> CollectionOfSecuredFolderFavoriteByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SegmentResumeMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SegmentResumeMode">See more about the SegmentResumeMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SegmentResumeMode.CreatedById))]
		public virtual List<SegmentResumeMode> CollectionOfSegmentResumeModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SegmentResumeMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SegmentResumeMode">See more about the SegmentResumeMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SegmentResumeMode.ModifiedById))]
		public virtual List<SegmentResumeMode> CollectionOfSegmentResumeModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SenderDomain by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SenderDomain">See more about the SenderDomain model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SenderDomain.CreatedById))]
		public virtual List<SenderDomain> CollectionOfSenderDomainByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SenderDomain by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SenderDomain">See more about the SenderDomain model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SenderDomain.ModifiedById))]
		public virtual List<SenderDomain> CollectionOfSenderDomainByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SenderDomainsInfo by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SenderDomainsInfo">See more about the SenderDomainsInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SenderDomainsInfo.CreatedById))]
		public virtual List<SenderDomainsInfo> CollectionOfSenderDomainsInfoByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SenderDomainsInfo by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SenderDomainsInfo">See more about the SenderDomainsInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SenderDomainsInfo.ModifiedById))]
		public virtual List<SenderDomainsInfo> CollectionOfSenderDomainsInfoByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SenderDomainStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SenderDomainStatus">See more about the SenderDomainStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SenderDomainStatus.CreatedById))]
		public virtual List<SenderDomainStatus> CollectionOfSenderDomainStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SenderDomainStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SenderDomainStatus">See more about the SenderDomainStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SenderDomainStatus.ModifiedById))]
		public virtual List<SenderDomainStatus> CollectionOfSenderDomainStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of ShowNamesBy by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ShowNamesBy">See more about the ShowNamesBy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ShowNamesBy.CreatedById))]
		public virtual List<ShowNamesBy> CollectionOfShowNamesByByCreatedBy { get; set; }

		/// <summary>
		/// Collection of ShowNamesBy by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ShowNamesBy">See more about the ShowNamesBy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ShowNamesBy.ModifiedById))]
		public virtual List<ShowNamesBy> CollectionOfShowNamesByByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialAccount by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialAccount">See more about the SocialAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialAccount.CreatedById))]
		public virtual List<SocialAccount> CollectionOfSocialAccountByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialAccount by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialAccount">See more about the SocialAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialAccount.ModifiedById))]
		public virtual List<SocialAccount> CollectionOfSocialAccountByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannel">See more about the SocialChannel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannel.CreatedById))]
		public virtual List<SocialChannel> CollectionOfSocialChannelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannel">See more about the SocialChannel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannel.ModifiedById))]
		public virtual List<SocialChannel> CollectionOfSocialChannelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelFolder">See more about the SocialChannelFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelFolder.CreatedById))]
		public virtual List<SocialChannelFolder> CollectionOfSocialChannelFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelFolder">See more about the SocialChannelFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelFolder.ModifiedById))]
		public virtual List<SocialChannelFolder> CollectionOfSocialChannelFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelInFolder">See more about the SocialChannelInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelInFolder.CreatedById))]
		public virtual List<SocialChannelInFolder> CollectionOfSocialChannelInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelInFolder">See more about the SocialChannelInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelInFolder.ModifiedById))]
		public virtual List<SocialChannelInFolder> CollectionOfSocialChannelInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelInTag">See more about the SocialChannelInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelInTag.CreatedById))]
		public virtual List<SocialChannelInTag> CollectionOfSocialChannelInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelInTag">See more about the SocialChannelInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelInTag.ModifiedById))]
		public virtual List<SocialChannelInTag> CollectionOfSocialChannelInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelPublisher by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelPublisher">See more about the SocialChannelPublisher model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelPublisher.CreatedById))]
		public virtual List<SocialChannelPublisher> CollectionOfSocialChannelPublisherByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelPublisher by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelPublisher">See more about the SocialChannelPublisher model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelPublisher.ModifiedById))]
		public virtual List<SocialChannelPublisher> CollectionOfSocialChannelPublisherByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelTag">See more about the SocialChannelTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelTag.CreatedById))]
		public virtual List<SocialChannelTag> CollectionOfSocialChannelTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialChannelTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelTag">See more about the SocialChannelTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelTag.ModifiedById))]
		public virtual List<SocialChannelTag> CollectionOfSocialChannelTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialFeedFavoriteTpl by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialFeedFavoriteTpl">See more about the SocialFeedFavoriteTpl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialFeedFavoriteTpl.CreatedById))]
		public virtual List<SocialFeedFavoriteTpl> CollectionOfSocialFeedFavoriteTplByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialFeedFavoriteTpl by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialFeedFavoriteTpl">See more about the SocialFeedFavoriteTpl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialFeedFavoriteTpl.ModifiedById))]
		public virtual List<SocialFeedFavoriteTpl> CollectionOfSocialFeedFavoriteTplByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialLike by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialLike">See more about the SocialLike model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialLike.CreatedById))]
		public virtual List<SocialLike> CollectionOfSocialLikeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialLike by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialLike">See more about the SocialLike model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialLike.ModifiedById))]
		public virtual List<SocialLike> CollectionOfSocialLikeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialMention by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMention">See more about the SocialMention model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMention.ContactId))]
		public virtual List<SocialMention> CollectionOfSocialMentionByContact { get; set; }

		/// <summary>
		/// Collection of SocialMention by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMention">See more about the SocialMention model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMention.CreatedById))]
		public virtual List<SocialMention> CollectionOfSocialMentionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialMention by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMention">See more about the SocialMention model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMention.ModifiedById))]
		public virtual List<SocialMention> CollectionOfSocialMentionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialMentionSearchRule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMentionSearchRule">See more about the SocialMentionSearchRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMentionSearchRule.CreatedById))]
		public virtual List<SocialMentionSearchRule> CollectionOfSocialMentionSearchRuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialMentionSearchRule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMentionSearchRule">See more about the SocialMentionSearchRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMentionSearchRule.ModifiedById))]
		public virtual List<SocialMentionSearchRule> CollectionOfSocialMentionSearchRuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialMessage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMessage">See more about the SocialMessage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMessage.CreatedById))]
		public virtual List<SocialMessage> CollectionOfSocialMessageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialMessage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMessage">See more about the SocialMessage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMessage.ModifiedById))]
		public virtual List<SocialMessage> CollectionOfSocialMessageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialMessageEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMessageEntity">See more about the SocialMessageEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMessageEntity.CreatedById))]
		public virtual List<SocialMessageEntity> CollectionOfSocialMessageEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialMessageEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMessageEntity">See more about the SocialMessageEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMessageEntity.ModifiedById))]
		public virtual List<SocialMessageEntity> CollectionOfSocialMessageEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialSubscription by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialSubscription">See more about the SocialSubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialSubscription.CreatedById))]
		public virtual List<SocialSubscription> CollectionOfSocialSubscriptionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialSubscription by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialSubscription">See more about the SocialSubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialSubscription.ModifiedById))]
		public virtual List<SocialSubscription> CollectionOfSocialSubscriptionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SocialUnsubscription by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialUnsubscription">See more about the SocialUnsubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialUnsubscription.CreatedById))]
		public virtual List<SocialUnsubscription> CollectionOfSocialUnsubscriptionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SocialUnsubscription by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialUnsubscription">See more about the SocialUnsubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialUnsubscription.ModifiedById))]
		public virtual List<SocialUnsubscription> CollectionOfSocialUnsubscriptionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoBaseSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoBaseSettings">See more about the SsoBaseSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoBaseSettings.CreatedById))]
		public virtual List<SsoBaseSettings> CollectionOfSsoBaseSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoBaseSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoBaseSettings">See more about the SsoBaseSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoBaseSettings.ModifiedById))]
		public virtual List<SsoBaseSettings> CollectionOfSsoBaseSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoIdentityProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoIdentityProvider">See more about the SsoIdentityProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoIdentityProvider.CreatedById))]
		public virtual List<SsoIdentityProvider> CollectionOfSsoIdentityProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoIdentityProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoIdentityProvider">See more about the SsoIdentityProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoIdentityProvider.ModifiedById))]
		public virtual List<SsoIdentityProvider> CollectionOfSsoIdentityProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoIdentityType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoIdentityType">See more about the SsoIdentityType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoIdentityType.CreatedById))]
		public virtual List<SsoIdentityType> CollectionOfSsoIdentityTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoIdentityType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoIdentityType">See more about the SsoIdentityType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoIdentityType.ModifiedById))]
		public virtual List<SsoIdentityType> CollectionOfSsoIdentityTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoOpenIdProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoOpenIdProvider">See more about the SsoOpenIdProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoOpenIdProvider.CreatedById))]
		public virtual List<SsoOpenIdProvider> CollectionOfSsoOpenIdProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoOpenIdProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoOpenIdProvider">See more about the SsoOpenIdProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoOpenIdProvider.ModifiedById))]
		public virtual List<SsoOpenIdProvider> CollectionOfSsoOpenIdProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoOpenIdSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoOpenIdSettings">See more about the SsoOpenIdSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoOpenIdSettings.CreatedById))]
		public virtual List<SsoOpenIdSettings> CollectionOfSsoOpenIdSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoOpenIdSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoOpenIdSettings">See more about the SsoOpenIdSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoOpenIdSettings.ModifiedById))]
		public virtual List<SsoOpenIdSettings> CollectionOfSsoOpenIdSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoProvider">See more about the SsoProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoProvider.CreatedById))]
		public virtual List<SsoProvider> CollectionOfSsoProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoProvider">See more about the SsoProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoProvider.ModifiedById))]
		public virtual List<SsoProvider> CollectionOfSsoProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoProviderType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoProviderType">See more about the SsoProviderType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoProviderType.CreatedById))]
		public virtual List<SsoProviderType> CollectionOfSsoProviderTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoProviderType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoProviderType">See more about the SsoProviderType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoProviderType.ModifiedById))]
		public virtual List<SsoProviderType> CollectionOfSsoProviderTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoSamlProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSamlProvider">See more about the SsoSamlProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSamlProvider.CreatedById))]
		public virtual List<SsoSamlProvider> CollectionOfSsoSamlProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoSamlProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSamlProvider">See more about the SsoSamlProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSamlProvider.ModifiedById))]
		public virtual List<SsoSamlProvider> CollectionOfSsoSamlProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoSamlSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSamlSettings">See more about the SsoSamlSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSamlSettings.CreatedById))]
		public virtual List<SsoSamlSettings> CollectionOfSsoSamlSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoSamlSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSamlSettings">See more about the SsoSamlSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSamlSettings.ModifiedById))]
		public virtual List<SsoSamlSettings> CollectionOfSsoSamlSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoServiceProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoServiceProvider">See more about the SsoServiceProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoServiceProvider.CreatedById))]
		public virtual List<SsoServiceProvider> CollectionOfSsoServiceProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoServiceProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoServiceProvider">See more about the SsoServiceProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoServiceProvider.ModifiedById))]
		public virtual List<SsoServiceProvider> CollectionOfSsoServiceProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoSettingsTemplate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSettingsTemplate">See more about the SsoSettingsTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSettingsTemplate.CreatedById))]
		public virtual List<SsoSettingsTemplate> CollectionOfSsoSettingsTemplateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoSettingsTemplate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSettingsTemplate">See more about the SsoSettingsTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSettingsTemplate.ModifiedById))]
		public virtual List<SsoSettingsTemplate> CollectionOfSsoSettingsTemplateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SsoUserType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoUserType">See more about the SsoUserType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoUserType.CreatedById))]
		public virtual List<SsoUserType> CollectionOfSsoUserTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SsoUserType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoUserType">See more about the SsoUserType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoUserType.ModifiedById))]
		public virtual List<SsoUserType> CollectionOfSsoUserTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SspPageDetail by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SspPageDetail">See more about the SspPageDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SspPageDetail.CreatedById))]
		public virtual List<SspPageDetail> CollectionOfSspPageDetailByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SspPageDetail by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SspPageDetail">See more about the SspPageDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SspPageDetail.ModifiedById))]
		public virtual List<SspPageDetail> CollectionOfSspPageDetailByModifiedBy { get; set; }

		/// <summary>
		/// Collection of StageBase by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StageBase">See more about the StageBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StageBase.CreatedById))]
		public virtual List<StageBase> CollectionOfStageBaseByCreatedBy { get; set; }

		/// <summary>
		/// Collection of StageBase by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StageBase">See more about the StageBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StageBase.ModifiedById))]
		public virtual List<StageBase> CollectionOfStageBaseByModifiedBy { get; set; }

		/// <summary>
		/// Collection of StageLogBase by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StageLogBase">See more about the StageLogBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StageLogBase.CreatedById))]
		public virtual List<StageLogBase> CollectionOfStageLogBaseByCreatedBy { get; set; }

		/// <summary>
		/// Collection of StageLogBase by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StageLogBase">See more about the StageLogBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StageLogBase.ModifiedById))]
		public virtual List<StageLogBase> CollectionOfStageLogBaseByModifiedBy { get; set; }

		/// <summary>
		/// Collection of StageLogBase by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StageLogBase">See more about the StageLogBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StageLogBase.OwnerId))]
		public virtual List<StageLogBase> CollectionOfStageLogBaseByOwner { get; set; }

		/// <summary>
		/// Collection of StoredReport by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StoredReport">See more about the StoredReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StoredReport.CreatedById))]
		public virtual List<StoredReport> CollectionOfStoredReportByCreatedBy { get; set; }

		/// <summary>
		/// Collection of StoredReport by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StoredReport">See more about the StoredReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StoredReport.ModifiedById))]
		public virtual List<StoredReport> CollectionOfStoredReportByModifiedBy { get; set; }

		/// <summary>
		/// Collection of StoredReportResources by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StoredReportResources">See more about the StoredReportResources model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StoredReportResources.CreatedById))]
		public virtual List<StoredReportResources> CollectionOfStoredReportResourcesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of StoredReportResources by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StoredReportResources">See more about the StoredReportResources model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StoredReportResources.ModifiedById))]
		public virtual List<StoredReportResources> CollectionOfStoredReportResourcesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SubjectResult by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SubjectResult">See more about the SubjectResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SubjectResult.CreatedById))]
		public virtual List<SubjectResult> CollectionOfSubjectResultByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SubjectResult by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SubjectResult">See more about the SubjectResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SubjectResult.ModifiedById))]
		public virtual List<SubjectResult> CollectionOfSubjectResultByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SyncErrorHandler by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SyncErrorHandler">See more about the SyncErrorHandler model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SyncErrorHandler.CreatedById))]
		public virtual List<SyncErrorHandler> CollectionOfSyncErrorHandlerByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SyncErrorHandler by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SyncErrorHandler">See more about the SyncErrorHandler model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SyncErrorHandler.ModifiedById))]
		public virtual List<SyncErrorHandler> CollectionOfSyncErrorHandlerByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SyncErrorMessage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SyncErrorMessage">See more about the SyncErrorMessage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SyncErrorMessage.CreatedById))]
		public virtual List<SyncErrorMessage> CollectionOfSyncErrorMessageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SyncErrorMessage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SyncErrorMessage">See more about the SyncErrorMessage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SyncErrorMessage.ModifiedById))]
		public virtual List<SyncErrorMessage> CollectionOfSyncErrorMessageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SynchronizationProcessState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SynchronizationProcessState">See more about the SynchronizationProcessState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SynchronizationProcessState.CreatedById))]
		public virtual List<SynchronizationProcessState> CollectionOfSynchronizationProcessStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SynchronizationProcessState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SynchronizationProcessState">See more about the SynchronizationProcessState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SynchronizationProcessState.ModifiedById))]
		public virtual List<SynchronizationProcessState> CollectionOfSynchronizationProcessStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysActiveCall by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysActiveCall">See more about the SysActiveCall model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysActiveCall.CreatedById))]
		public virtual List<SysActiveCall> CollectionOfSysActiveCallByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysActiveCall by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysActiveCall">See more about the SysActiveCall model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysActiveCall.ModifiedById))]
		public virtual List<SysActiveCall> CollectionOfSysActiveCallByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminOperation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperation">See more about the SysAdminOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperation.CreatedById))]
		public virtual List<SysAdminOperation> CollectionOfSysAdminOperationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminOperation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperation">See more about the SysAdminOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperation.ModifiedById))]
		public virtual List<SysAdminOperation> CollectionOfSysAdminOperationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationFolder">See more about the SysAdminOperationFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationFolder.CreatedById))]
		public virtual List<SysAdminOperationFolder> CollectionOfSysAdminOperationFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationFolder">See more about the SysAdminOperationFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationFolder.ModifiedById))]
		public virtual List<SysAdminOperationFolder> CollectionOfSysAdminOperationFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationGrantee by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationGrantee">See more about the SysAdminOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationGrantee.CreatedById))]
		public virtual List<SysAdminOperationGrantee> CollectionOfSysAdminOperationGranteeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationGrantee by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationGrantee">See more about the SysAdminOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationGrantee.ModifiedById))]
		public virtual List<SysAdminOperationGrantee> CollectionOfSysAdminOperationGranteeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationInFolder">See more about the SysAdminOperationInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationInFolder.CreatedById))]
		public virtual List<SysAdminOperationInFolder> CollectionOfSysAdminOperationInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationInFolder">See more about the SysAdminOperationInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationInFolder.ModifiedById))]
		public virtual List<SysAdminOperationInFolder> CollectionOfSysAdminOperationInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.ContactId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByContact { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.CreatedById))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.ModifiedById))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitFolder">See more about the SysAdminUnitFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitFolder.CreatedById))]
		public virtual List<SysAdminUnitFolder> CollectionOfSysAdminUnitFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitFolder">See more about the SysAdminUnitFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitFolder.ModifiedById))]
		public virtual List<SysAdminUnitFolder> CollectionOfSysAdminUnitFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitGrantedRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitGrantedRight">See more about the SysAdminUnitGrantedRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitGrantedRight.CreatedById))]
		public virtual List<SysAdminUnitGrantedRight> CollectionOfSysAdminUnitGrantedRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitGrantedRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitGrantedRight">See more about the SysAdminUnitGrantedRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitGrantedRight.ModifiedById))]
		public virtual List<SysAdminUnitGrantedRight> CollectionOfSysAdminUnitGrantedRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInFolder">See more about the SysAdminUnitInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInFolder.CreatedById))]
		public virtual List<SysAdminUnitInFolder> CollectionOfSysAdminUnitInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInFolder">See more about the SysAdminUnitInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInFolder.ModifiedById))]
		public virtual List<SysAdminUnitInFolder> CollectionOfSysAdminUnitInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInRole">See more about the SysAdminUnitInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInRole.CreatedById))]
		public virtual List<SysAdminUnitInRole> CollectionOfSysAdminUnitInRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInRole">See more about the SysAdminUnitInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInRole.ModifiedById))]
		public virtual List<SysAdminUnitInRole> CollectionOfSysAdminUnitInRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInWorkplace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInWorkplace">See more about the SysAdminUnitInWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInWorkplace.CreatedById))]
		public virtual List<SysAdminUnitInWorkplace> CollectionOfSysAdminUnitInWorkplaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInWorkplace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInWorkplace">See more about the SysAdminUnitInWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInWorkplace.ModifiedById))]
		public virtual List<SysAdminUnitInWorkplace> CollectionOfSysAdminUnitInWorkplaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitIPRange by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitIPRange">See more about the SysAdminUnitIPRange model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitIPRange.CreatedById))]
		public virtual List<SysAdminUnitIPRange> CollectionOfSysAdminUnitIPRangeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitIPRange by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitIPRange">See more about the SysAdminUnitIPRange model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitIPRange.ModifiedById))]
		public virtual List<SysAdminUnitIPRange> CollectionOfSysAdminUnitIPRangeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitType">See more about the SysAdminUnitType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitType.CreatedById))]
		public virtual List<SysAdminUnitType> CollectionOfSysAdminUnitTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitType">See more about the SysAdminUnitType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitType.ModifiedById))]
		public virtual List<SysAdminUnitType> CollectionOfSysAdminUnitTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAggregationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAggregationType">See more about the SysAggregationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAggregationType.CreatedById))]
		public virtual List<SysAggregationType> CollectionOfSysAggregationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAggregationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAggregationType">See more about the SysAggregationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAggregationType.ModifiedById))]
		public virtual List<SysAggregationType> CollectionOfSysAggregationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAlmRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAlmRole">See more about the SysAlmRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAlmRole.CreatedById))]
		public virtual List<SysAlmRole> CollectionOfSysAlmRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAlmRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAlmRole">See more about the SysAlmRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAlmRole.ModifiedById))]
		public virtual List<SysAlmRole> CollectionOfSysAlmRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAppDependency by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppDependency">See more about the SysAppDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppDependency.CreatedById))]
		public virtual List<SysAppDependency> CollectionOfSysAppDependencyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAppDependency by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppDependency">See more about the SysAppDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppDependency.ModifiedById))]
		public virtual List<SysAppDependency> CollectionOfSysAppDependencyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAppIcons by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppIcons">See more about the SysAppIcons model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppIcons.CreatedById))]
		public virtual List<SysAppIcons> CollectionOfSysAppIconsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAppIcons by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppIcons">See more about the SysAppIcons model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppIcons.ModifiedById))]
		public virtual List<SysAppIcons> CollectionOfSysAppIconsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysApplicationClientType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysApplicationClientType">See more about the SysApplicationClientType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysApplicationClientType.CreatedById))]
		public virtual List<SysApplicationClientType> CollectionOfSysApplicationClientTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysApplicationClientType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysApplicationClientType">See more about the SysApplicationClientType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysApplicationClientType.ModifiedById))]
		public virtual List<SysApplicationClientType> CollectionOfSysApplicationClientTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysApproval by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysApproval">See more about the SysApproval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysApproval.CreatedById))]
		public virtual List<SysApproval> CollectionOfSysApprovalByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysApproval by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysApproval">See more about the SysApproval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysApproval.ModifiedById))]
		public virtual List<SysApproval> CollectionOfSysApprovalByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysApproval by column SetById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysApproval">See more about the SysApproval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysApproval.SetById))]
		public virtual List<SysApproval> CollectionOfSysApprovalBySetBy { get; set; }

		/// <summary>
		/// Collection of SysAppTemplate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppTemplate">See more about the SysAppTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppTemplate.CreatedById))]
		public virtual List<SysAppTemplate> CollectionOfSysAppTemplateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAppTemplate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppTemplate">See more about the SysAppTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppTemplate.ModifiedById))]
		public virtual List<SysAppTemplate> CollectionOfSysAppTemplateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysAppTemplateInfoItem by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppTemplateInfoItem">See more about the SysAppTemplateInfoItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppTemplateInfoItem.CreatedById))]
		public virtual List<SysAppTemplateInfoItem> CollectionOfSysAppTemplateInfoItemByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysAppTemplateInfoItem by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppTemplateInfoItem">See more about the SysAppTemplateInfoItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppTemplateInfoItem.ModifiedById))]
		public virtual List<SysAppTemplateInfoItem> CollectionOfSysAppTemplateInfoItemByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysBasePrcElLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBasePrcElLog">See more about the SysBasePrcElLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBasePrcElLog.CreatedById))]
		public virtual List<SysBasePrcElLog> CollectionOfSysBasePrcElLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysBasePrcElLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBasePrcElLog">See more about the SysBasePrcElLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBasePrcElLog.ModifiedById))]
		public virtual List<SysBasePrcElLog> CollectionOfSysBasePrcElLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysBasePrcElLog by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBasePrcElLog">See more about the SysBasePrcElLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBasePrcElLog.OwnerId))]
		public virtual List<SysBasePrcElLog> CollectionOfSysBasePrcElLogByOwner { get; set; }

		/// <summary>
		/// Collection of SysBaseProcessEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBaseProcessEntity">See more about the SysBaseProcessEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBaseProcessEntity.CreatedById))]
		public virtual List<SysBaseProcessEntity> CollectionOfSysBaseProcessEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysBaseProcessEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBaseProcessEntity">See more about the SysBaseProcessEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBaseProcessEntity.ModifiedById))]
		public virtual List<SysBaseProcessEntity> CollectionOfSysBaseProcessEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysBaseSchemaOperationRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBaseSchemaOperationRight">See more about the SysBaseSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBaseSchemaOperationRight.CreatedById))]
		public virtual List<SysBaseSchemaOperationRight> CollectionOfSysBaseSchemaOperationRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysBaseSchemaOperationRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBaseSchemaOperationRight">See more about the SysBaseSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBaseSchemaOperationRight.ModifiedById))]
		public virtual List<SysBaseSchemaOperationRight> CollectionOfSysBaseSchemaOperationRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysChartSeriesKind by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysChartSeriesKind">See more about the SysChartSeriesKind model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysChartSeriesKind.CreatedById))]
		public virtual List<SysChartSeriesKind> CollectionOfSysChartSeriesKindByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysChartSeriesKind by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysChartSeriesKind">See more about the SysChartSeriesKind model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysChartSeriesKind.ModifiedById))]
		public virtual List<SysChartSeriesKind> CollectionOfSysChartSeriesKindByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysClientUnitSchemaDependency by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaDependency">See more about the SysClientUnitSchemaDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaDependency.CreatedById))]
		public virtual List<SysClientUnitSchemaDependency> CollectionOfSysClientUnitSchemaDependencyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysClientUnitSchemaDependency by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaDependency">See more about the SysClientUnitSchemaDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaDependency.ModifiedById))]
		public virtual List<SysClientUnitSchemaDependency> CollectionOfSysClientUnitSchemaDependencyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysClientUnitSchemaSource by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaSource">See more about the SysClientUnitSchemaSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaSource.CreatedById))]
		public virtual List<SysClientUnitSchemaSource> CollectionOfSysClientUnitSchemaSourceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysClientUnitSchemaSource by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaSource">See more about the SysClientUnitSchemaSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaSource.ModifiedById))]
		public virtual List<SysClientUnitSchemaSource> CollectionOfSysClientUnitSchemaSourceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCodeLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCodeLookup">See more about the SysCodeLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCodeLookup.CreatedById))]
		public virtual List<SysCodeLookup> CollectionOfSysCodeLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCodeLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCodeLookup">See more about the SysCodeLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCodeLookup.ModifiedById))]
		public virtual List<SysCodeLookup> CollectionOfSysCodeLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCronTriggerState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCronTriggerState">See more about the SysCronTriggerState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCronTriggerState.CreatedById))]
		public virtual List<SysCronTriggerState> CollectionOfSysCronTriggerStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCronTriggerState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCronTriggerState">See more about the SysCronTriggerState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCronTriggerState.ModifiedById))]
		public virtual List<SysCronTriggerState> CollectionOfSysCronTriggerStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCspDefaultSrc by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspDefaultSrc">See more about the SysCspDefaultSrc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspDefaultSrc.CreatedById))]
		public virtual List<SysCspDefaultSrc> CollectionOfSysCspDefaultSrcByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCspDefaultSrc by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspDefaultSrc">See more about the SysCspDefaultSrc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspDefaultSrc.ModifiedById))]
		public virtual List<SysCspDefaultSrc> CollectionOfSysCspDefaultSrcByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCspDefSrcInDirectv by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspDefSrcInDirectv">See more about the SysCspDefSrcInDirectv model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspDefSrcInDirectv.CreatedById))]
		public virtual List<SysCspDefSrcInDirectv> CollectionOfSysCspDefSrcInDirectvByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCspDefSrcInDirectv by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspDefSrcInDirectv">See more about the SysCspDefSrcInDirectv model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspDefSrcInDirectv.ModifiedById))]
		public virtual List<SysCspDefSrcInDirectv> CollectionOfSysCspDefSrcInDirectvByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCspDirectiveName by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspDirectiveName">See more about the SysCspDirectiveName model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspDirectiveName.CreatedById))]
		public virtual List<SysCspDirectiveName> CollectionOfSysCspDirectiveNameByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCspDirectiveName by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspDirectiveName">See more about the SysCspDirectiveName model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspDirectiveName.ModifiedById))]
		public virtual List<SysCspDirectiveName> CollectionOfSysCspDirectiveNameByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCspUserTrustedSrc by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspUserTrustedSrc">See more about the SysCspUserTrustedSrc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspUserTrustedSrc.CreatedById))]
		public virtual List<SysCspUserTrustedSrc> CollectionOfSysCspUserTrustedSrcByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCspUserTrustedSrc by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspUserTrustedSrc">See more about the SysCspUserTrustedSrc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspUserTrustedSrc.ModifiedById))]
		public virtual List<SysCspUserTrustedSrc> CollectionOfSysCspUserTrustedSrcByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCspUsrSrcInDirectv by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspUsrSrcInDirectv">See more about the SysCspUsrSrcInDirectv model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspUsrSrcInDirectv.CreatedById))]
		public virtual List<SysCspUsrSrcInDirectv> CollectionOfSysCspUsrSrcInDirectvByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCspUsrSrcInDirectv by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspUsrSrcInDirectv">See more about the SysCspUsrSrcInDirectv model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspUsrSrcInDirectv.ModifiedById))]
		public virtual List<SysCspUsrSrcInDirectv> CollectionOfSysCspUsrSrcInDirectvByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCspViolation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspViolation">See more about the SysCspViolation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspViolation.CreatedById))]
		public virtual List<SysCspViolation> CollectionOfSysCspViolationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCspViolation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspViolation">See more about the SysCspViolation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspViolation.ModifiedById))]
		public virtual List<SysCspViolation> CollectionOfSysCspViolationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysCulture by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCulture">See more about the SysCulture model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCulture.CreatedById))]
		public virtual List<SysCulture> CollectionOfSysCultureByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysCulture by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCulture">See more about the SysCulture model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCulture.ModifiedById))]
		public virtual List<SysCulture> CollectionOfSysCultureByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDashboard by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDashboard">See more about the SysDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDashboard.CreatedById))]
		public virtual List<SysDashboard> CollectionOfSysDashboardByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDashboard by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDashboard">See more about the SysDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDashboard.ModifiedById))]
		public virtual List<SysDashboard> CollectionOfSysDashboardByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDataLocalizableValue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataLocalizableValue">See more about the SysDataLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataLocalizableValue.CreatedById))]
		public virtual List<SysDataLocalizableValue> CollectionOfSysDataLocalizableValueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDataLocalizableValue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataLocalizableValue">See more about the SysDataLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataLocalizableValue.ModifiedById))]
		public virtual List<SysDataLocalizableValue> CollectionOfSysDataLocalizableValueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDataLocalizableValueChecksum by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataLocalizableValueChecksum">See more about the SysDataLocalizableValueChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataLocalizableValueChecksum.CreatedById))]
		public virtual List<SysDataLocalizableValueChecksum> CollectionOfSysDataLocalizableValueChecksumByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDataLocalizableValueChecksum by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataLocalizableValueChecksum">See more about the SysDataLocalizableValueChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataLocalizableValueChecksum.ModifiedById))]
		public virtual List<SysDataLocalizableValueChecksum> CollectionOfSysDataLocalizableValueChecksumByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDataSegment by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataSegment">See more about the SysDataSegment model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataSegment.CreatedById))]
		public virtual List<SysDataSegment> CollectionOfSysDataSegmentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDataSegment by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataSegment">See more about the SysDataSegment model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataSegment.ModifiedById))]
		public virtual List<SysDataSegment> CollectionOfSysDataSegmentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDateTimeFormat by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDateTimeFormat">See more about the SysDateTimeFormat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDateTimeFormat.CreatedById))]
		public virtual List<SysDateTimeFormat> CollectionOfSysDateTimeFormatByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDateTimeFormat by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDateTimeFormat">See more about the SysDateTimeFormat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDateTimeFormat.ModifiedById))]
		public virtual List<SysDateTimeFormat> CollectionOfSysDateTimeFormatByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDcmSchemaInSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDcmSchemaInSettings">See more about the SysDcmSchemaInSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDcmSchemaInSettings.CreatedById))]
		public virtual List<SysDcmSchemaInSettings> CollectionOfSysDcmSchemaInSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDcmSchemaInSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDcmSchemaInSettings">See more about the SysDcmSchemaInSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDcmSchemaInSettings.ModifiedById))]
		public virtual List<SysDcmSchemaInSettings> CollectionOfSysDcmSchemaInSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDcmSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDcmSettings">See more about the SysDcmSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDcmSettings.CreatedById))]
		public virtual List<SysDcmSettings> CollectionOfSysDcmSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDcmSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDcmSettings">See more about the SysDcmSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDcmSettings.ModifiedById))]
		public virtual List<SysDcmSettings> CollectionOfSysDcmSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDcmUserTask by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDcmUserTask">See more about the SysDcmUserTask model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDcmUserTask.CreatedById))]
		public virtual List<SysDcmUserTask> CollectionOfSysDcmUserTaskByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDcmUserTask by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDcmUserTask">See more about the SysDcmUserTask model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDcmUserTask.ModifiedById))]
		public virtual List<SysDcmUserTask> CollectionOfSysDcmUserTaskByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysDetail by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDetail">See more about the SysDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDetail.CreatedById))]
		public virtual List<SysDetail> CollectionOfSysDetailByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysDetail by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDetail">See more about the SysDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDetail.ModifiedById))]
		public virtual List<SysDetail> CollectionOfSysDetailByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEditPage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEditPage">See more about the SysEditPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEditPage.CreatedById))]
		public virtual List<SysEditPage> CollectionOfSysEditPageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEditPage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEditPage">See more about the SysEditPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEditPage.ModifiedById))]
		public virtual List<SysEditPage> CollectionOfSysEditPageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityChangeType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityChangeType">See more about the SysEntityChangeType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityChangeType.CreatedById))]
		public virtual List<SysEntityChangeType> CollectionOfSysEntityChangeTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityChangeType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityChangeType">See more about the SysEntityChangeType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityChangeType.ModifiedById))]
		public virtual List<SysEntityChangeType> CollectionOfSysEntityChangeTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityCommonPrcEl by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityCommonPrcEl">See more about the SysEntityCommonPrcEl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityCommonPrcEl.CreatedById))]
		public virtual List<SysEntityCommonPrcEl> CollectionOfSysEntityCommonPrcElByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityCommonPrcEl by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityCommonPrcEl">See more about the SysEntityCommonPrcEl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityCommonPrcEl.ModifiedById))]
		public virtual List<SysEntityCommonPrcEl> CollectionOfSysEntityCommonPrcElByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityDeleteEventLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLog">See more about the SysEntityDeleteEventLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLog.CreatedById))]
		public virtual List<SysEntityDeleteEventLog> CollectionOfSysEntityDeleteEventLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityDeleteEventLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLog">See more about the SysEntityDeleteEventLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLog.ModifiedById))]
		public virtual List<SysEntityDeleteEventLog> CollectionOfSysEntityDeleteEventLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityDeleteEventLogConfig by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLogConfig">See more about the SysEntityDeleteEventLogConfig model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLogConfig.CreatedById))]
		public virtual List<SysEntityDeleteEventLogConfig> CollectionOfSysEntityDeleteEventLogConfigByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityDeleteEventLogConfig by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLogConfig">See more about the SysEntityDeleteEventLogConfig model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLogConfig.ModifiedById))]
		public virtual List<SysEntityDeleteEventLogConfig> CollectionOfSysEntityDeleteEventLogConfigByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityOperation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityOperation">See more about the SysEntityOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityOperation.CreatedById))]
		public virtual List<SysEntityOperation> CollectionOfSysEntityOperationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityOperation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityOperation">See more about the SysEntityOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityOperation.ModifiedById))]
		public virtual List<SysEntityOperation> CollectionOfSysEntityOperationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityOperationGrantee by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityOperationGrantee">See more about the SysEntityOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityOperationGrantee.CreatedById))]
		public virtual List<SysEntityOperationGrantee> CollectionOfSysEntityOperationGranteeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityOperationGrantee by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityOperationGrantee">See more about the SysEntityOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityOperationGrantee.ModifiedById))]
		public virtual List<SysEntityOperationGrantee> CollectionOfSysEntityOperationGranteeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityPrcStartEvent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityPrcStartEvent">See more about the SysEntityPrcStartEvent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityPrcStartEvent.CreatedById))]
		public virtual List<SysEntityPrcStartEvent> CollectionOfSysEntityPrcStartEventByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityPrcStartEvent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityPrcStartEvent">See more about the SysEntityPrcStartEvent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityPrcStartEvent.ModifiedById))]
		public virtual List<SysEntityPrcStartEvent> CollectionOfSysEntityPrcStartEventByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityRightByAdminOperation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityRightByAdminOperation">See more about the SysEntityRightByAdminOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityRightByAdminOperation.CreatedById))]
		public virtual List<SysEntityRightByAdminOperation> CollectionOfSysEntityRightByAdminOperationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntityRightByAdminOperation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityRightByAdminOperation">See more about the SysEntityRightByAdminOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityRightByAdminOperation.ModifiedById))]
		public virtual List<SysEntityRightByAdminOperation> CollectionOfSysEntityRightByAdminOperationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaColRightLevel by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaColRightLevel">See more about the SysEntitySchemaColRightLevel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaColRightLevel.CreatedById))]
		public virtual List<SysEntitySchemaColRightLevel> CollectionOfSysEntitySchemaColRightLevelByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaColRightLevel by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaColRightLevel">See more about the SysEntitySchemaColRightLevel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaColRightLevel.ModifiedById))]
		public virtual List<SysEntitySchemaColRightLevel> CollectionOfSysEntitySchemaColRightLevelByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaDbInfo by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaDbInfo">See more about the SysEntitySchemaDbInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaDbInfo.CreatedById))]
		public virtual List<SysEntitySchemaDbInfo> CollectionOfSysEntitySchemaDbInfoByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaDbInfo by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaDbInfo">See more about the SysEntitySchemaDbInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaDbInfo.ModifiedById))]
		public virtual List<SysEntitySchemaDbInfo> CollectionOfSysEntitySchemaDbInfoByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaOperationRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaOperationRight">See more about the SysEntitySchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaOperationRight.CreatedById))]
		public virtual List<SysEntitySchemaOperationRight> CollectionOfSysEntitySchemaOperationRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaOperationRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaOperationRight">See more about the SysEntitySchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaOperationRight.ModifiedById))]
		public virtual List<SysEntitySchemaOperationRight> CollectionOfSysEntitySchemaOperationRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaParentAsscType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaParentAsscType">See more about the SysEntitySchemaParentAsscType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaParentAsscType.CreatedById))]
		public virtual List<SysEntitySchemaParentAsscType> CollectionOfSysEntitySchemaParentAsscTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaParentAsscType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaParentAsscType">See more about the SysEntitySchemaParentAsscType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaParentAsscType.ModifiedById))]
		public virtual List<SysEntitySchemaParentAsscType> CollectionOfSysEntitySchemaParentAsscTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecOprRightLvl by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecOprRightLvl">See more about the SysEntitySchemaRecOprRightLvl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecOprRightLvl.CreatedById))]
		public virtual List<SysEntitySchemaRecOprRightLvl> CollectionOfSysEntitySchemaRecOprRightLvlByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecOprRightLvl by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecOprRightLvl">See more about the SysEntitySchemaRecOprRightLvl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecOprRightLvl.ModifiedById))]
		public virtual List<SysEntitySchemaRecOprRightLvl> CollectionOfSysEntitySchemaRecOprRightLvlByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecordDefRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight">See more about the SysEntitySchemaRecordDefRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight.CreatedById))]
		public virtual List<SysEntitySchemaRecordDefRight> CollectionOfSysEntitySchemaRecordDefRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecordDefRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight">See more about the SysEntitySchemaRecordDefRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight.ModifiedById))]
		public virtual List<SysEntitySchemaRecordDefRight> CollectionOfSysEntitySchemaRecordDefRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecordRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordRight">See more about the SysEntitySchemaRecordRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordRight.CreatedById))]
		public virtual List<SysEntitySchemaRecordRight> CollectionOfSysEntitySchemaRecordRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecordRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordRight">See more about the SysEntitySchemaRecordRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordRight.ModifiedById))]
		public virtual List<SysEntitySchemaRecordRight> CollectionOfSysEntitySchemaRecordRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecRightSource by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecRightSource">See more about the SysEntitySchemaRecRightSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecRightSource.CreatedById))]
		public virtual List<SysEntitySchemaRecRightSource> CollectionOfSysEntitySchemaRecRightSourceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecRightSource by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecRightSource">See more about the SysEntitySchemaRecRightSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecRightSource.ModifiedById))]
		public virtual List<SysEntitySchemaRecRightSource> CollectionOfSysEntitySchemaRecRightSourceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaReference by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaReference">See more about the SysEntitySchemaReference model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaReference.CreatedById))]
		public virtual List<SysEntitySchemaReference> CollectionOfSysEntitySchemaReferenceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaReference by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaReference">See more about the SysEntitySchemaReference model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaReference.ModifiedById))]
		public virtual List<SysEntitySchemaReference> CollectionOfSysEntitySchemaReferenceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysEventStoreKeys by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEventStoreKeys">See more about the SysEventStoreKeys model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEventStoreKeys.CreatedById))]
		public virtual List<SysEventStoreKeys> CollectionOfSysEventStoreKeysByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysEventStoreKeys by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEventStoreKeys">See more about the SysEventStoreKeys model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEventStoreKeys.ModifiedById))]
		public virtual List<SysEventStoreKeys> CollectionOfSysEventStoreKeysByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysExtensionCombinationMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysExtensionCombinationMode">See more about the SysExtensionCombinationMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysExtensionCombinationMode.CreatedById))]
		public virtual List<SysExtensionCombinationMode> CollectionOfSysExtensionCombinationModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysExtensionCombinationMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysExtensionCombinationMode">See more about the SysExtensionCombinationMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysExtensionCombinationMode.ModifiedById))]
		public virtual List<SysExtensionCombinationMode> CollectionOfSysExtensionCombinationModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysExternalService by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysExternalService">See more about the SysExternalService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysExternalService.CreatedById))]
		public virtual List<SysExternalService> CollectionOfSysExternalServiceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysExternalService by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysExternalService">See more about the SysExternalService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysExternalService.ModifiedById))]
		public virtual List<SysExternalService> CollectionOfSysExternalServiceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysExtServiceOperationRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysExtServiceOperationRight">See more about the SysExtServiceOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysExtServiceOperationRight.CreatedById))]
		public virtual List<SysExtServiceOperationRight> CollectionOfSysExtServiceOperationRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysExtServiceOperationRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysExtServiceOperationRight">See more about the SysExtServiceOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysExtServiceOperationRight.ModifiedById))]
		public virtual List<SysExtServiceOperationRight> CollectionOfSysExtServiceOperationRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFile">See more about the SysFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFile.CreatedById))]
		public virtual List<SysFile> CollectionOfSysFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFile">See more about the SysFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFile.LockedById))]
		public virtual List<SysFile> CollectionOfSysFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of SysFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFile">See more about the SysFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFile.ModifiedById))]
		public virtual List<SysFile> CollectionOfSysFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysFileContentStorage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFileContentStorage">See more about the SysFileContentStorage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFileContentStorage.CreatedById))]
		public virtual List<SysFileContentStorage> CollectionOfSysFileContentStorageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysFileContentStorage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFileContentStorage">See more about the SysFileContentStorage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFileContentStorage.ModifiedById))]
		public virtual List<SysFileContentStorage> CollectionOfSysFileContentStorageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysFileMetadataStorage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFileMetadataStorage">See more about the SysFileMetadataStorage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFileMetadataStorage.CreatedById))]
		public virtual List<SysFileMetadataStorage> CollectionOfSysFileMetadataStorageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysFileMetadataStorage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFileMetadataStorage">See more about the SysFileMetadataStorage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFileMetadataStorage.ModifiedById))]
		public virtual List<SysFileMetadataStorage> CollectionOfSysFileMetadataStorageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysFreedomDashboard by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFreedomDashboard">See more about the SysFreedomDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFreedomDashboard.CreatedById))]
		public virtual List<SysFreedomDashboard> CollectionOfSysFreedomDashboardByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysFreedomDashboard by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFreedomDashboard">See more about the SysFreedomDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFreedomDashboard.ModifiedById))]
		public virtual List<SysFreedomDashboard> CollectionOfSysFreedomDashboardByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysFuncRoleInOrgRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFuncRoleInOrgRole">See more about the SysFuncRoleInOrgRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFuncRoleInOrgRole.CreatedById))]
		public virtual List<SysFuncRoleInOrgRole> CollectionOfSysFuncRoleInOrgRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysFuncRoleInOrgRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFuncRoleInOrgRole">See more about the SysFuncRoleInOrgRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFuncRoleInOrgRole.ModifiedById))]
		public virtual List<SysFuncRoleInOrgRole> CollectionOfSysFuncRoleInOrgRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysGridPage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysGridPage">See more about the SysGridPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysGridPage.CreatedById))]
		public virtual List<SysGridPage> CollectionOfSysGridPageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysGridPage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysGridPage">See more about the SysGridPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysGridPage.ModifiedById))]
		public virtual List<SysGridPage> CollectionOfSysGridPageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysGridPageView by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysGridPageView">See more about the SysGridPageView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysGridPageView.CreatedById))]
		public virtual List<SysGridPageView> CollectionOfSysGridPageViewByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysGridPageView by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysGridPageView">See more about the SysGridPageView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysGridPageView.ModifiedById))]
		public virtual List<SysGridPageView> CollectionOfSysGridPageViewByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysGridPageView by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysGridPageView">See more about the SysGridPageView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysGridPageView.OwnerId))]
		public virtual List<SysGridPageView> CollectionOfSysGridPageViewByOwner { get; set; }

		/// <summary>
		/// Collection of SysHttpHeader by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysHttpHeader">See more about the SysHttpHeader model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysHttpHeader.CreatedById))]
		public virtual List<SysHttpHeader> CollectionOfSysHttpHeaderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysHttpHeader by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysHttpHeader">See more about the SysHttpHeader model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysHttpHeader.ModifiedById))]
		public virtual List<SysHttpHeader> CollectionOfSysHttpHeaderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysIdentityProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysIdentityProvider">See more about the SysIdentityProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysIdentityProvider.CreatedById))]
		public virtual List<SysIdentityProvider> CollectionOfSysIdentityProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysIdentityProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysIdentityProvider">See more about the SysIdentityProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysIdentityProvider.ModifiedById))]
		public virtual List<SysIdentityProvider> CollectionOfSysIdentityProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysIdPToExtSvcMapping by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysIdPToExtSvcMapping">See more about the SysIdPToExtSvcMapping model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysIdPToExtSvcMapping.CreatedById))]
		public virtual List<SysIdPToExtSvcMapping> CollectionOfSysIdPToExtSvcMappingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysIdPToExtSvcMapping by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysIdPToExtSvcMapping">See more about the SysIdPToExtSvcMapping model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysIdPToExtSvcMapping.ModifiedById))]
		public virtual List<SysIdPToExtSvcMapping> CollectionOfSysIdPToExtSvcMappingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysImage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysImage">See more about the SysImage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysImage.CreatedById))]
		public virtual List<SysImage> CollectionOfSysImageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysImage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysImage">See more about the SysImage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysImage.ModifiedById))]
		public virtual List<SysImage> CollectionOfSysImageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysImageInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysImageInTag">See more about the SysImageInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysImageInTag.CreatedById))]
		public virtual List<SysImageInTag> CollectionOfSysImageInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysImageInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysImageInTag">See more about the SysImageInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysImageInTag.ModifiedById))]
		public virtual List<SysImageInTag> CollectionOfSysImageInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysImageTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysImageTag">See more about the SysImageTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysImageTag.CreatedById))]
		public virtual List<SysImageTag> CollectionOfSysImageTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysImageTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysImageTag">See more about the SysImageTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysImageTag.ModifiedById))]
		public virtual List<SysImageTag> CollectionOfSysImageTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysInactivePackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInactivePackage">See more about the SysInactivePackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInactivePackage.CreatedById))]
		public virtual List<SysInactivePackage> CollectionOfSysInactivePackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysInactivePackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInactivePackage">See more about the SysInactivePackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInactivePackage.ModifiedById))]
		public virtual List<SysInactivePackage> CollectionOfSysInactivePackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysInactivePackageInApp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInactivePackageInApp">See more about the SysInactivePackageInApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInactivePackageInApp.CreatedById))]
		public virtual List<SysInactivePackageInApp> CollectionOfSysInactivePackageInAppByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysInactivePackageInApp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInactivePackageInApp">See more about the SysInactivePackageInApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInactivePackageInApp.ModifiedById))]
		public virtual List<SysInactivePackageInApp> CollectionOfSysInactivePackageInAppByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysInstalledApp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledApp">See more about the SysInstalledApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledApp.CreatedById))]
		public virtual List<SysInstalledApp> CollectionOfSysInstalledAppByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysInstalledApp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledApp">See more about the SysInstalledApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledApp.ModifiedById))]
		public virtual List<SysInstalledApp> CollectionOfSysInstalledAppByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysInstalledAppRunType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledAppRunType">See more about the SysInstalledAppRunType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledAppRunType.CreatedById))]
		public virtual List<SysInstalledAppRunType> CollectionOfSysInstalledAppRunTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysInstalledAppRunType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledAppRunType">See more about the SysInstalledAppRunType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledAppRunType.ModifiedById))]
		public virtual List<SysInstalledAppRunType> CollectionOfSysInstalledAppRunTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysInstalledAppStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledAppStatus">See more about the SysInstalledAppStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledAppStatus.CreatedById))]
		public virtual List<SysInstalledAppStatus> CollectionOfSysInstalledAppStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysInstalledAppStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledAppStatus">See more about the SysInstalledAppStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledAppStatus.ModifiedById))]
		public virtual List<SysInstalledAppStatus> CollectionOfSysInstalledAppStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysInstalledPackageData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledPackageData">See more about the SysInstalledPackageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledPackageData.CreatedById))]
		public virtual List<SysInstalledPackageData> CollectionOfSysInstalledPackageDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysInstalledPackageData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledPackageData">See more about the SysInstalledPackageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledPackageData.ModifiedById))]
		public virtual List<SysInstalledPackageData> CollectionOfSysInstalledPackageDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysIsolatedRecord by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysIsolatedRecord">See more about the SysIsolatedRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysIsolatedRecord.CreatedById))]
		public virtual List<SysIsolatedRecord> CollectionOfSysIsolatedRecordByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysIsolatedRecord by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysIsolatedRecord">See more about the SysIsolatedRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysIsolatedRecord.ModifiedById))]
		public virtual List<SysIsolatedRecord> CollectionOfSysIsolatedRecordByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLanguage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLanguage">See more about the SysLanguage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLanguage.CreatedById))]
		public virtual List<SysLanguage> CollectionOfSysLanguageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLanguage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLanguage">See more about the SysLanguage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLanguage.ModifiedById))]
		public virtual List<SysLanguage> CollectionOfSysLanguageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLastUserPassword by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLastUserPassword">See more about the SysLastUserPassword model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLastUserPassword.CreatedById))]
		public virtual List<SysLastUserPassword> CollectionOfSysLastUserPasswordByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLastUserPassword by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLastUserPassword">See more about the SysLastUserPassword model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLastUserPassword.ModifiedById))]
		public virtual List<SysLastUserPassword> CollectionOfSysLastUserPasswordByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLic by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLic">See more about the SysLic model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLic.CreatedById))]
		public virtual List<SysLic> CollectionOfSysLicByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLic by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLic">See more about the SysLic model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLic.ModifiedById))]
		public virtual List<SysLic> CollectionOfSysLicByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLicPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicPackage">See more about the SysLicPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicPackage.CreatedById))]
		public virtual List<SysLicPackage> CollectionOfSysLicPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLicPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicPackage">See more about the SysLicPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicPackage.ModifiedById))]
		public virtual List<SysLicPackage> CollectionOfSysLicPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLicPackageInRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicPackageInRole">See more about the SysLicPackageInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicPackageInRole.CreatedById))]
		public virtual List<SysLicPackageInRole> CollectionOfSysLicPackageInRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLicPackageInRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicPackageInRole">See more about the SysLicPackageInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicPackageInRole.ModifiedById))]
		public virtual List<SysLicPackageInRole> CollectionOfSysLicPackageInRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLicPackageNames by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicPackageNames">See more about the SysLicPackageNames model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicPackageNames.CreatedById))]
		public virtual List<SysLicPackageNames> CollectionOfSysLicPackageNamesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLicPackageNames by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicPackageNames">See more about the SysLicPackageNames model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicPackageNames.ModifiedById))]
		public virtual List<SysLicPackageNames> CollectionOfSysLicPackageNamesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLicUser by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicUser">See more about the SysLicUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicUser.CreatedById))]
		public virtual List<SysLicUser> CollectionOfSysLicUserByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLicUser by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicUser">See more about the SysLicUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicUser.ModifiedById))]
		public virtual List<SysLicUser> CollectionOfSysLicUserByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLocalizableValue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLocalizableValue">See more about the SysLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLocalizableValue.CreatedById))]
		public virtual List<SysLocalizableValue> CollectionOfSysLocalizableValueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLocalizableValue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLocalizableValue">See more about the SysLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLocalizableValue.ModifiedById))]
		public virtual List<SysLocalizableValue> CollectionOfSysLocalizableValueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookup">See more about the SysLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookup.CreatedById))]
		public virtual List<SysLookup> CollectionOfSysLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookup">See more about the SysLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookup.ModifiedById))]
		public virtual List<SysLookup> CollectionOfSysLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLookupColumn by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupColumn">See more about the SysLookupColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupColumn.CreatedById))]
		public virtual List<SysLookupColumn> CollectionOfSysLookupColumnByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLookupColumn by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupColumn">See more about the SysLookupColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupColumn.ModifiedById))]
		public virtual List<SysLookupColumn> CollectionOfSysLookupColumnByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLookupFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupFolder">See more about the SysLookupFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupFolder.CreatedById))]
		public virtual List<SysLookupFolder> CollectionOfSysLookupFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLookupFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupFolder">See more about the SysLookupFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupFolder.ModifiedById))]
		public virtual List<SysLookupFolder> CollectionOfSysLookupFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysLookupSearchColumn by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupSearchColumn">See more about the SysLookupSearchColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupSearchColumn.CreatedById))]
		public virtual List<SysLookupSearchColumn> CollectionOfSysLookupSearchColumnByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysLookupSearchColumn by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupSearchColumn">See more about the SysLookupSearchColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupSearchColumn.ModifiedById))]
		public virtual List<SysLookupSearchColumn> CollectionOfSysLookupSearchColumnByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysMobileWorkplace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMobileWorkplace">See more about the SysMobileWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMobileWorkplace.CreatedById))]
		public virtual List<SysMobileWorkplace> CollectionOfSysMobileWorkplaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysMobileWorkplace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMobileWorkplace">See more about the SysMobileWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMobileWorkplace.ModifiedById))]
		public virtual List<SysMobileWorkplace> CollectionOfSysMobileWorkplaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleAction by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAction">See more about the SysModuleAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAction.CreatedById))]
		public virtual List<SysModuleAction> CollectionOfSysModuleActionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleAction by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAction">See more about the SysModuleAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAction.ModifiedById))]
		public virtual List<SysModuleAction> CollectionOfSysModuleActionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleActionLczOld by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleActionLczOld">See more about the SysModuleActionLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleActionLczOld.CreatedById))]
		public virtual List<SysModuleActionLczOld> CollectionOfSysModuleActionLczOldByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleActionLczOld by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleActionLczOld">See more about the SysModuleActionLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleActionLczOld.ModifiedById))]
		public virtual List<SysModuleActionLczOld> CollectionOfSysModuleActionLczOldByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleActionType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleActionType">See more about the SysModuleActionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleActionType.CreatedById))]
		public virtual List<SysModuleActionType> CollectionOfSysModuleActionTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleActionType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleActionType">See more about the SysModuleActionType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleActionType.ModifiedById))]
		public virtual List<SysModuleActionType> CollectionOfSysModuleActionTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleAnalyticsReport by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReport">See more about the SysModuleAnalyticsReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReport.CreatedById))]
		public virtual List<SysModuleAnalyticsReport> CollectionOfSysModuleAnalyticsReportByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleAnalyticsReport by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReport">See more about the SysModuleAnalyticsReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReport.ModifiedById))]
		public virtual List<SysModuleAnalyticsReport> CollectionOfSysModuleAnalyticsReportByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleAnalyticsReportLczOld by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReportLczOld">See more about the SysModuleAnalyticsReportLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReportLczOld.CreatedById))]
		public virtual List<SysModuleAnalyticsReportLczOld> CollectionOfSysModuleAnalyticsReportLczOldByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleAnalyticsReportLczOld by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReportLczOld">See more about the SysModuleAnalyticsReportLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReportLczOld.ModifiedById))]
		public virtual List<SysModuleAnalyticsReportLczOld> CollectionOfSysModuleAnalyticsReportLczOldByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModule">See more about the SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModule.CreatedById))]
		public virtual List<SysModule> CollectionOfSysModuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModule">See more about the SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModule.ModifiedById))]
		public virtual List<SysModule> CollectionOfSysModuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleByUIType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleByUIType">See more about the SysModuleByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleByUIType.CreatedById))]
		public virtual List<SysModuleByUIType> CollectionOfSysModuleByUITypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleByUIType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleByUIType">See more about the SysModuleByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleByUIType.ModifiedById))]
		public virtual List<SysModuleByUIType> CollectionOfSysModuleByUITypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleDcmSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDcmSettings">See more about the SysModuleDcmSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDcmSettings.CreatedById))]
		public virtual List<SysModuleDcmSettings> CollectionOfSysModuleDcmSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleDcmSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDcmSettings">See more about the SysModuleDcmSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDcmSettings.ModifiedById))]
		public virtual List<SysModuleDcmSettings> CollectionOfSysModuleDcmSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleDetail by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetail">See more about the SysModuleDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetail.CreatedById))]
		public virtual List<SysModuleDetail> CollectionOfSysModuleDetailByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleDetail by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetail">See more about the SysModuleDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetail.ModifiedById))]
		public virtual List<SysModuleDetail> CollectionOfSysModuleDetailByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleDetailLczOld by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetailLczOld">See more about the SysModuleDetailLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetailLczOld.CreatedById))]
		public virtual List<SysModuleDetailLczOld> CollectionOfSysModuleDetailLczOldByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleDetailLczOld by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetailLczOld">See more about the SysModuleDetailLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetailLczOld.ModifiedById))]
		public virtual List<SysModuleDetailLczOld> CollectionOfSysModuleDetailLczOldByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleDetailParentAssc by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetailParentAssc">See more about the SysModuleDetailParentAssc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetailParentAssc.CreatedById))]
		public virtual List<SysModuleDetailParentAssc> CollectionOfSysModuleDetailParentAsscByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleDetailParentAssc by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetailParentAssc">See more about the SysModuleDetailParentAssc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetailParentAssc.ModifiedById))]
		public virtual List<SysModuleDetailParentAssc> CollectionOfSysModuleDetailParentAsscByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEdit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEdit">See more about the SysModuleEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEdit.CreatedById))]
		public virtual List<SysModuleEdit> CollectionOfSysModuleEditByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEdit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEdit">See more about the SysModuleEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEdit.ModifiedById))]
		public virtual List<SysModuleEdit> CollectionOfSysModuleEditByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEditDetail by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditDetail">See more about the SysModuleEditDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditDetail.CreatedById))]
		public virtual List<SysModuleEditDetail> CollectionOfSysModuleEditDetailByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEditDetail by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditDetail">See more about the SysModuleEditDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditDetail.ModifiedById))]
		public virtual List<SysModuleEditDetail> CollectionOfSysModuleEditDetailByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEditDetailParentAssc by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditDetailParentAssc">See more about the SysModuleEditDetailParentAssc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditDetailParentAssc.CreatedById))]
		public virtual List<SysModuleEditDetailParentAssc> CollectionOfSysModuleEditDetailParentAsscByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEditDetailParentAssc by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditDetailParentAssc">See more about the SysModuleEditDetailParentAssc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditDetailParentAssc.ModifiedById))]
		public virtual List<SysModuleEditDetailParentAssc> CollectionOfSysModuleEditDetailParentAsscByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEditLczOld by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditLczOld">See more about the SysModuleEditLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditLczOld.CreatedById))]
		public virtual List<SysModuleEditLczOld> CollectionOfSysModuleEditLczOldByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEditLczOld by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditLczOld">See more about the SysModuleEditLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditLczOld.ModifiedById))]
		public virtual List<SysModuleEditLczOld> CollectionOfSysModuleEditLczOldByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEntity">See more about the SysModuleEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEntity.CreatedById))]
		public virtual List<SysModuleEntity> CollectionOfSysModuleEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEntity">See more about the SysModuleEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEntity.ModifiedById))]
		public virtual List<SysModuleEntity> CollectionOfSysModuleEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEntityInPortal by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEntityInPortal">See more about the SysModuleEntityInPortal model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEntityInPortal.CreatedById))]
		public virtual List<SysModuleEntityInPortal> CollectionOfSysModuleEntityInPortalByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleEntityInPortal by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEntityInPortal">See more about the SysModuleEntityInPortal model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEntityInPortal.ModifiedById))]
		public virtual List<SysModuleEntityInPortal> CollectionOfSysModuleEntityInPortalByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleFolder">See more about the SysModuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleFolder.CreatedById))]
		public virtual List<SysModuleFolder> CollectionOfSysModuleFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleFolder">See more about the SysModuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleFolder.ModifiedById))]
		public virtual List<SysModuleFolder> CollectionOfSysModuleFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleFolderLczOld by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleFolderLczOld">See more about the SysModuleFolderLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleFolderLczOld.CreatedById))]
		public virtual List<SysModuleFolderLczOld> CollectionOfSysModuleFolderLczOldByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleFolderLczOld by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleFolderLczOld">See more about the SysModuleFolderLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleFolderLczOld.ModifiedById))]
		public virtual List<SysModuleFolderLczOld> CollectionOfSysModuleFolderLczOldByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleFolderMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleFolderMode">See more about the SysModuleFolderMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleFolderMode.CreatedById))]
		public virtual List<SysModuleFolderMode> CollectionOfSysModuleFolderModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleFolderMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleFolderMode">See more about the SysModuleFolderMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleFolderMode.ModifiedById))]
		public virtual List<SysModuleFolderMode> CollectionOfSysModuleFolderModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleGrid by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGrid">See more about the SysModuleGrid model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGrid.CreatedById))]
		public virtual List<SysModuleGrid> CollectionOfSysModuleGridByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleGrid by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGrid">See more about the SysModuleGrid model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGrid.ModifiedById))]
		public virtual List<SysModuleGrid> CollectionOfSysModuleGridByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleGridEditPage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGridEditPage">See more about the SysModuleGridEditPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGridEditPage.CreatedById))]
		public virtual List<SysModuleGridEditPage> CollectionOfSysModuleGridEditPageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleGridEditPage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGridEditPage">See more about the SysModuleGridEditPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGridEditPage.ModifiedById))]
		public virtual List<SysModuleGridEditPage> CollectionOfSysModuleGridEditPageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleGridView by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGridView">See more about the SysModuleGridView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGridView.CreatedById))]
		public virtual List<SysModuleGridView> CollectionOfSysModuleGridViewByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleGridView by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGridView">See more about the SysModuleGridView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGridView.ModifiedById))]
		public virtual List<SysModuleGridView> CollectionOfSysModuleGridViewByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleInSysModuleFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder">See more about the SysModuleInSysModuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder.CreatedById))]
		public virtual List<SysModuleInSysModuleFolder> CollectionOfSysModuleInSysModuleFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleInSysModuleFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder">See more about the SysModuleInSysModuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder.ModifiedById))]
		public virtual List<SysModuleInSysModuleFolder> CollectionOfSysModuleInSysModuleFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplace">See more about the SysModuleInWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplace.CreatedById))]
		public virtual List<SysModuleInWorkplace> CollectionOfSysModuleInWorkplaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplace">See more about the SysModuleInWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplace.ModifiedById))]
		public virtual List<SysModuleInWorkplace> CollectionOfSysModuleInWorkplaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplaceByUIType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType">See more about the SysModuleInWorkplaceByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType.CreatedById))]
		public virtual List<SysModuleInWorkplaceByUIType> CollectionOfSysModuleInWorkplaceByUITypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplaceByUIType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType">See more about the SysModuleInWorkplaceByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType.ModifiedById))]
		public virtual List<SysModuleInWorkplaceByUIType> CollectionOfSysModuleInWorkplaceByUITypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleLczOld by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleLczOld">See more about the SysModuleLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleLczOld.CreatedById))]
		public virtual List<SysModuleLczOld> CollectionOfSysModuleLczOldByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleLczOld by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleLczOld">See more about the SysModuleLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleLczOld.ModifiedById))]
		public virtual List<SysModuleLczOld> CollectionOfSysModuleLczOldByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModulePrimaryGrid by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModulePrimaryGrid">See more about the SysModulePrimaryGrid model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModulePrimaryGrid.CreatedById))]
		public virtual List<SysModulePrimaryGrid> CollectionOfSysModulePrimaryGridByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModulePrimaryGrid by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModulePrimaryGrid">See more about the SysModulePrimaryGrid model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModulePrimaryGrid.ModifiedById))]
		public virtual List<SysModulePrimaryGrid> CollectionOfSysModulePrimaryGridByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReport by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReport">See more about the SysModuleReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReport.CreatedById))]
		public virtual List<SysModuleReport> CollectionOfSysModuleReportByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReport by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReport">See more about the SysModuleReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReport.ModifiedById))]
		public virtual List<SysModuleReport> CollectionOfSysModuleReportByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportInPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportInPackage">See more about the SysModuleReportInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportInPackage.CreatedById))]
		public virtual List<SysModuleReportInPackage> CollectionOfSysModuleReportInPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportInPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportInPackage">See more about the SysModuleReportInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportInPackage.ModifiedById))]
		public virtual List<SysModuleReportInPackage> CollectionOfSysModuleReportInPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportLczOld by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportLczOld">See more about the SysModuleReportLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportLczOld.CreatedById))]
		public virtual List<SysModuleReportLczOld> CollectionOfSysModuleReportLczOldByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportLczOld by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportLczOld">See more about the SysModuleReportLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportLczOld.ModifiedById))]
		public virtual List<SysModuleReportLczOld> CollectionOfSysModuleReportLczOldByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportPackage">See more about the SysModuleReportPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportPackage.CreatedById))]
		public virtual List<SysModuleReportPackage> CollectionOfSysModuleReportPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportPackage">See more about the SysModuleReportPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportPackage.ModifiedById))]
		public virtual List<SysModuleReportPackage> CollectionOfSysModuleReportPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportTable by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportTable">See more about the SysModuleReportTable model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportTable.CreatedById))]
		public virtual List<SysModuleReportTable> CollectionOfSysModuleReportTableByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportTable by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportTable">See more about the SysModuleReportTable model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportTable.ModifiedById))]
		public virtual List<SysModuleReportTable> CollectionOfSysModuleReportTableByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportType">See more about the SysModuleReportType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportType.CreatedById))]
		public virtual List<SysModuleReportType> CollectionOfSysModuleReportTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleReportType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportType">See more about the SysModuleReportType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportType.ModifiedById))]
		public virtual List<SysModuleReportType> CollectionOfSysModuleReportTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleStageHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleStageHistory">See more about the SysModuleStageHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleStageHistory.CreatedById))]
		public virtual List<SysModuleStageHistory> CollectionOfSysModuleStageHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleStageHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleStageHistory">See more about the SysModuleStageHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleStageHistory.ModifiedById))]
		public virtual List<SysModuleStageHistory> CollectionOfSysModuleStageHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleVisa by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleVisa">See more about the SysModuleVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleVisa.CreatedById))]
		public virtual List<SysModuleVisa> CollectionOfSysModuleVisaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysModuleVisa by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleVisa">See more about the SysModuleVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleVisa.ModifiedById))]
		public virtual List<SysModuleVisa> CollectionOfSysModuleVisaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgLib by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgLib">See more about the SysMsgLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgLib.CreatedById))]
		public virtual List<SysMsgLib> CollectionOfSysMsgLibByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgLib by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgLib">See more about the SysMsgLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgLib.ModifiedById))]
		public virtual List<SysMsgLib> CollectionOfSysMsgLibByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserSettings">See more about the SysMsgUserSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserSettings.CreatedById))]
		public virtual List<SysMsgUserSettings> CollectionOfSysMsgUserSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserSettings">See more about the SysMsgUserSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserSettings.ModifiedById))]
		public virtual List<SysMsgUserSettings> CollectionOfSysMsgUserSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserState">See more about the SysMsgUserState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserState.CreatedById))]
		public virtual List<SysMsgUserState> CollectionOfSysMsgUserStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserState">See more about the SysMsgUserState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserState.ModifiedById))]
		public virtual List<SysMsgUserState> CollectionOfSysMsgUserStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserStateIcon by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserStateIcon">See more about the SysMsgUserStateIcon model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserStateIcon.CreatedById))]
		public virtual List<SysMsgUserStateIcon> CollectionOfSysMsgUserStateIconByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserStateIcon by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserStateIcon">See more about the SysMsgUserStateIcon model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserStateIcon.ModifiedById))]
		public virtual List<SysMsgUserStateIcon> CollectionOfSysMsgUserStateIconByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserStateInLib by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserStateInLib">See more about the SysMsgUserStateInLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserStateInLib.CreatedById))]
		public virtual List<SysMsgUserStateInLib> CollectionOfSysMsgUserStateInLibByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserStateInLib by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserStateInLib">See more about the SysMsgUserStateInLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserStateInLib.ModifiedById))]
		public virtual List<SysMsgUserStateInLib> CollectionOfSysMsgUserStateInLibByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserStateReason by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserStateReason">See more about the SysMsgUserStateReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserStateReason.CreatedById))]
		public virtual List<SysMsgUserStateReason> CollectionOfSysMsgUserStateReasonByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysMsgUserStateReason by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserStateReason">See more about the SysMsgUserStateReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserStateReason.ModifiedById))]
		public virtual List<SysMsgUserStateReason> CollectionOfSysMsgUserStateReasonByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysNumberFormat by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysNumberFormat">See more about the SysNumberFormat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysNumberFormat.CreatedById))]
		public virtual List<SysNumberFormat> CollectionOfSysNumberFormatByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysNumberFormat by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysNumberFormat">See more about the SysNumberFormat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysNumberFormat.ModifiedById))]
		public virtual List<SysNumberFormat> CollectionOfSysNumberFormatByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysOperationAuditArch by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationAuditArch">See more about the SysOperationAuditArch model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationAuditArch.CreatedById))]
		public virtual List<SysOperationAuditArch> CollectionOfSysOperationAuditArchByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysOperationAuditArch by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationAuditArch">See more about the SysOperationAuditArch model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationAuditArch.ModifiedById))]
		public virtual List<SysOperationAuditArch> CollectionOfSysOperationAuditArchByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysOperationAuditArch by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationAuditArch">See more about the SysOperationAuditArch model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationAuditArch.OwnerId))]
		public virtual List<SysOperationAuditArch> CollectionOfSysOperationAuditArchByOwner { get; set; }

		/// <summary>
		/// Collection of SysOperationAudit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationAudit">See more about the SysOperationAudit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationAudit.CreatedById))]
		public virtual List<SysOperationAudit> CollectionOfSysOperationAuditByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysOperationAudit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationAudit">See more about the SysOperationAudit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationAudit.ModifiedById))]
		public virtual List<SysOperationAudit> CollectionOfSysOperationAuditByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysOperationAudit by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationAudit">See more about the SysOperationAudit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationAudit.OwnerId))]
		public virtual List<SysOperationAudit> CollectionOfSysOperationAuditByOwner { get; set; }

		/// <summary>
		/// Collection of SysOperationResult by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationResult">See more about the SysOperationResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationResult.CreatedById))]
		public virtual List<SysOperationResult> CollectionOfSysOperationResultByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysOperationResult by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationResult">See more about the SysOperationResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationResult.ModifiedById))]
		public virtual List<SysOperationResult> CollectionOfSysOperationResultByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysOperationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationType">See more about the SysOperationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationType.CreatedById))]
		public virtual List<SysOperationType> CollectionOfSysOperationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysOperationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationType">See more about the SysOperationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationType.ModifiedById))]
		public virtual List<SysOperationType> CollectionOfSysOperationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysOrderDirection by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOrderDirection">See more about the SysOrderDirection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOrderDirection.CreatedById))]
		public virtual List<SysOrderDirection> CollectionOfSysOrderDirectionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysOrderDirection by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOrderDirection">See more about the SysOrderDirection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOrderDirection.ModifiedById))]
		public virtual List<SysOrderDirection> CollectionOfSysOrderDirectionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackage">See more about the SysPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackage.CreatedById))]
		public virtual List<SysPackage> CollectionOfSysPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackage">See more about the SysPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackage.ModifiedById))]
		public virtual List<SysPackage> CollectionOfSysPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageDataLcz by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageDataLcz">See more about the SysPackageDataLcz model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageDataLcz.CreatedById))]
		public virtual List<SysPackageDataLcz> CollectionOfSysPackageDataLczByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageDataLcz by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageDataLcz">See more about the SysPackageDataLcz model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageDataLcz.ModifiedById))]
		public virtual List<SysPackageDataLcz> CollectionOfSysPackageDataLczByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageDependency by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageDependency">See more about the SysPackageDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageDependency.CreatedById))]
		public virtual List<SysPackageDependency> CollectionOfSysPackageDependencyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageDependency by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageDependency">See more about the SysPackageDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageDependency.ModifiedById))]
		public virtual List<SysPackageDependency> CollectionOfSysPackageDependencyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageHierarchy by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHierarchy">See more about the SysPackageHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHierarchy.CreatedById))]
		public virtual List<SysPackageHierarchy> CollectionOfSysPackageHierarchyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageHierarchy by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHierarchy">See more about the SysPackageHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHierarchy.ModifiedById))]
		public virtual List<SysPackageHierarchy> CollectionOfSysPackageHierarchyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageHotfixInfo by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHotfixInfo">See more about the SysPackageHotfixInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHotfixInfo.CreatedById))]
		public virtual List<SysPackageHotfixInfo> CollectionOfSysPackageHotfixInfoByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageHotfixInfo by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHotfixInfo">See more about the SysPackageHotfixInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHotfixInfo.ModifiedById))]
		public virtual List<SysPackageHotfixInfo> CollectionOfSysPackageHotfixInfoByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageInInstalledApp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageInInstalledApp">See more about the SysPackageInInstalledApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageInInstalledApp.CreatedById))]
		public virtual List<SysPackageInInstalledApp> CollectionOfSysPackageInInstalledAppByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageInInstalledApp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageInInstalledApp">See more about the SysPackageInInstalledApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageInInstalledApp.ModifiedById))]
		public virtual List<SysPackageInInstalledApp> CollectionOfSysPackageInInstalledAppByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageReferenceAssembly by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageReferenceAssembly">See more about the SysPackageReferenceAssembly model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageReferenceAssembly.CreatedById))]
		public virtual List<SysPackageReferenceAssembly> CollectionOfSysPackageReferenceAssemblyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageReferenceAssembly by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageReferenceAssembly">See more about the SysPackageReferenceAssembly model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageReferenceAssembly.ModifiedById))]
		public virtual List<SysPackageReferenceAssembly> CollectionOfSysPackageReferenceAssemblyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageResourceChecksum by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum">See more about the SysPackageResourceChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum.CreatedById))]
		public virtual List<SysPackageResourceChecksum> CollectionOfSysPackageResourceChecksumByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageResourceChecksum by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum">See more about the SysPackageResourceChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum.ModifiedById))]
		public virtual List<SysPackageResourceChecksum> CollectionOfSysPackageResourceChecksumByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageSchemaData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSchemaData">See more about the SysPackageSchemaData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSchemaData.CreatedById))]
		public virtual List<SysPackageSchemaData> CollectionOfSysPackageSchemaDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageSchemaData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSchemaData">See more about the SysPackageSchemaData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSchemaData.ModifiedById))]
		public virtual List<SysPackageSchemaData> CollectionOfSysPackageSchemaDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageSchemaDataColumn by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSchemaDataColumn">See more about the SysPackageSchemaDataColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSchemaDataColumn.CreatedById))]
		public virtual List<SysPackageSchemaDataColumn> CollectionOfSysPackageSchemaDataColumnByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageSchemaDataColumn by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSchemaDataColumn">See more about the SysPackageSchemaDataColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSchemaDataColumn.ModifiedById))]
		public virtual List<SysPackageSchemaDataColumn> CollectionOfSysPackageSchemaDataColumnByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageSqlScript by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSqlScript">See more about the SysPackageSqlScript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSqlScript.CreatedById))]
		public virtual List<SysPackageSqlScript> CollectionOfSysPackageSqlScriptByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPackageSqlScript by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSqlScript">See more about the SysPackageSqlScript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSqlScript.ModifiedById))]
		public virtual List<SysPackageSqlScript> CollectionOfSysPackageSqlScriptByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysParentAssociationType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysParentAssociationType">See more about the SysParentAssociationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysParentAssociationType.CreatedById))]
		public virtual List<SysParentAssociationType> CollectionOfSysParentAssociationTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysParentAssociationType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysParentAssociationType">See more about the SysParentAssociationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysParentAssociationType.ModifiedById))]
		public virtual List<SysParentAssociationType> CollectionOfSysParentAssociationTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPersistentStore by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPersistentStore">See more about the SysPersistentStore model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPersistentStore.CreatedById))]
		public virtual List<SysPersistentStore> CollectionOfSysPersistentStoreByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPersistentStore by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPersistentStore">See more about the SysPersistentStore model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPersistentStore.ModifiedById))]
		public virtual List<SysPersistentStore> CollectionOfSysPersistentStoreByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPkgInstallScript by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPkgInstallScript">See more about the SysPkgInstallScript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPkgInstallScript.CreatedById))]
		public virtual List<SysPkgInstallScript> CollectionOfSysPkgInstallScriptByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPkgInstallScript by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPkgInstallScript">See more about the SysPkgInstallScript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPkgInstallScript.ModifiedById))]
		public virtual List<SysPkgInstallScript> CollectionOfSysPkgInstallScriptByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPluginPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackage">See more about the SysPluginPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackage.CreatedById))]
		public virtual List<SysPluginPackage> CollectionOfSysPluginPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPluginPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackage">See more about the SysPluginPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackage.ModifiedById))]
		public virtual List<SysPluginPackage> CollectionOfSysPluginPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPluginPackageDeps by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageDeps">See more about the SysPluginPackageDeps model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageDeps.CreatedById))]
		public virtual List<SysPluginPackageDeps> CollectionOfSysPluginPackageDepsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPluginPackageDeps by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageDeps">See more about the SysPluginPackageDeps model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageDeps.ModifiedById))]
		public virtual List<SysPluginPackageDeps> CollectionOfSysPluginPackageDepsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPluginPackageInApp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageInApp">See more about the SysPluginPackageInApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageInApp.CreatedById))]
		public virtual List<SysPluginPackageInApp> CollectionOfSysPluginPackageInAppByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPluginPackageInApp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageInApp">See more about the SysPluginPackageInApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageInApp.ModifiedById))]
		public virtual List<SysPluginPackageInApp> CollectionOfSysPluginPackageInAppByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPluginPackageStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageStatus">See more about the SysPluginPackageStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageStatus.CreatedById))]
		public virtual List<SysPluginPackageStatus> CollectionOfSysPluginPackageStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPluginPackageStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageStatus">See more about the SysPluginPackageStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageStatus.ModifiedById))]
		public virtual List<SysPluginPackageStatus> CollectionOfSysPluginPackageStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPortal by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPortal">See more about the SysPortal model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPortal.CreatedById))]
		public virtual List<SysPortal> CollectionOfSysPortalByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPortal by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPortal">See more about the SysPortal model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPortal.ModifiedById))]
		public virtual List<SysPortal> CollectionOfSysPortalByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcActivityLinks by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcActivityLinks">See more about the SysPrcActivityLinks model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcActivityLinks.CreatedById))]
		public virtual List<SysPrcActivityLinks> CollectionOfSysPrcActivityLinksByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcActivityLinks by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcActivityLinks">See more about the SysPrcActivityLinks model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcActivityLinks.ModifiedById))]
		public virtual List<SysPrcActivityLinks> CollectionOfSysPrcActivityLinksByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcElementTraceLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElementTraceLog">See more about the SysPrcElementTraceLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElementTraceLog.CreatedById))]
		public virtual List<SysPrcElementTraceLog> CollectionOfSysPrcElementTraceLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcElementTraceLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElementTraceLog">See more about the SysPrcElementTraceLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElementTraceLog.ModifiedById))]
		public virtual List<SysPrcElementTraceLog> CollectionOfSysPrcElementTraceLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcElHistoryLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElHistoryLog">See more about the SysPrcElHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElHistoryLog.CreatedById))]
		public virtual List<SysPrcElHistoryLog> CollectionOfSysPrcElHistoryLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcElHistoryLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElHistoryLog">See more about the SysPrcElHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElHistoryLog.ModifiedById))]
		public virtual List<SysPrcElHistoryLog> CollectionOfSysPrcElHistoryLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcElHistoryLog by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElHistoryLog">See more about the SysPrcElHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElHistoryLog.OwnerId))]
		public virtual List<SysPrcElHistoryLog> CollectionOfSysPrcElHistoryLogByOwner { get; set; }

		/// <summary>
		/// Collection of SysPrcElMIHistoryLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElMIHistoryLog">See more about the SysPrcElMIHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElMIHistoryLog.CreatedById))]
		public virtual List<SysPrcElMIHistoryLog> CollectionOfSysPrcElMIHistoryLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcElMIHistoryLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElMIHistoryLog">See more about the SysPrcElMIHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElMIHistoryLog.ModifiedById))]
		public virtual List<SysPrcElMIHistoryLog> CollectionOfSysPrcElMIHistoryLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcElMILog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElMILog">See more about the SysPrcElMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElMILog.CreatedById))]
		public virtual List<SysPrcElMILog> CollectionOfSysPrcElMILogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcElMILog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElMILog">See more about the SysPrcElMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElMILog.ModifiedById))]
		public virtual List<SysPrcElMILog> CollectionOfSysPrcElMILogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcEntityHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcEntityHistory">See more about the SysPrcEntityHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcEntityHistory.CreatedById))]
		public virtual List<SysPrcEntityHistory> CollectionOfSysPrcEntityHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcEntityHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcEntityHistory">See more about the SysPrcEntityHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcEntityHistory.ModifiedById))]
		public virtual List<SysPrcEntityHistory> CollectionOfSysPrcEntityHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcHistoryLogBuffer by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcHistoryLogBuffer">See more about the SysPrcHistoryLogBuffer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcHistoryLogBuffer.CreatedById))]
		public virtual List<SysPrcHistoryLogBuffer> CollectionOfSysPrcHistoryLogBufferByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcHistoryLogBuffer by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcHistoryLogBuffer">See more about the SysPrcHistoryLogBuffer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcHistoryLogBuffer.ModifiedById))]
		public virtual List<SysPrcHistoryLogBuffer> CollectionOfSysPrcHistoryLogBufferByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcHistoryLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog">See more about the SysPrcHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog.CreatedById))]
		public virtual List<SysPrcHistoryLog> CollectionOfSysPrcHistoryLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcHistoryLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog">See more about the SysPrcHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog.ModifiedById))]
		public virtual List<SysPrcHistoryLog> CollectionOfSysPrcHistoryLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcHistoryLog by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog">See more about the SysPrcHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog.OwnerId))]
		public virtual List<SysPrcHistoryLog> CollectionOfSysPrcHistoryLogByOwner { get; set; }

		/// <summary>
		/// Collection of SysPrcPersistentStore by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcPersistentStore">See more about the SysPrcPersistentStore model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcPersistentStore.CreatedById))]
		public virtual List<SysPrcPersistentStore> CollectionOfSysPrcPersistentStoreByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcPersistentStore by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcPersistentStore">See more about the SysPrcPersistentStore model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcPersistentStore.ModifiedById))]
		public virtual List<SysPrcPersistentStore> CollectionOfSysPrcPersistentStoreByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcSchemaElement by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcSchemaElement">See more about the SysPrcSchemaElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcSchemaElement.CreatedById))]
		public virtual List<SysPrcSchemaElement> CollectionOfSysPrcSchemaElementByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysPrcSchemaElement by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcSchemaElement">See more about the SysPrcSchemaElement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcSchemaElement.ModifiedById))]
		public virtual List<SysPrcSchemaElement> CollectionOfSysPrcSchemaElementByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessData">See more about the SysProcessData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessData.CreatedById))]
		public virtual List<SysProcessData> CollectionOfSysProcessDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessData">See more about the SysProcessData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessData.ModifiedById))]
		public virtual List<SysProcessData> CollectionOfSysProcessDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessData by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessData">See more about the SysProcessData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessData.OwnerId))]
		public virtual List<SysProcessData> CollectionOfSysProcessDataByOwner { get; set; }

		/// <summary>
		/// Collection of SysProcessDisabled by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessDisabled">See more about the SysProcessDisabled model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessDisabled.CreatedById))]
		public virtual List<SysProcessDisabled> CollectionOfSysProcessDisabledByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessDisabled by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessDisabled">See more about the SysProcessDisabled model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessDisabled.ModifiedById))]
		public virtual List<SysProcessDisabled> CollectionOfSysProcessDisabledByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessElementData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementData">See more about the SysProcessElementData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementData.CreatedById))]
		public virtual List<SysProcessElementData> CollectionOfSysProcessElementDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessElementData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementData">See more about the SysProcessElementData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementData.ModifiedById))]
		public virtual List<SysProcessElementData> CollectionOfSysProcessElementDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessElementData by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementData">See more about the SysProcessElementData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementData.OwnerId))]
		public virtual List<SysProcessElementData> CollectionOfSysProcessElementDataByOwner { get; set; }

		/// <summary>
		/// Collection of SysProcessElementLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementLog">See more about the SysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementLog.CreatedById))]
		public virtual List<SysProcessElementLog> CollectionOfSysProcessElementLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessElementLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementLog">See more about the SysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementLog.ModifiedById))]
		public virtual List<SysProcessElementLog> CollectionOfSysProcessElementLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessElementLog by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementLog">See more about the SysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementLog.OwnerId))]
		public virtual List<SysProcessElementLog> CollectionOfSysProcessElementLogByOwner { get; set; }

		/// <summary>
		/// Collection of SysProcessElementToDo by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementToDo">See more about the SysProcessElementToDo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementToDo.CreatedById))]
		public virtual List<SysProcessElementToDo> CollectionOfSysProcessElementToDoByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessElementToDo by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementToDo">See more about the SysProcessElementToDo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementToDo.ModifiedById))]
		public virtual List<SysProcessElementToDo> CollectionOfSysProcessElementToDoByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessEntity">See more about the SysProcessEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessEntity.CreatedById))]
		public virtual List<SysProcessEntity> CollectionOfSysProcessEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessEntity">See more about the SysProcessEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessEntity.ModifiedById))]
		public virtual List<SysProcessEntity> CollectionOfSysProcessEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessFile">See more about the SysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessFile.CreatedById))]
		public virtual List<SysProcessFile> CollectionOfSysProcessFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessFile">See more about the SysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessFile.LockedById))]
		public virtual List<SysProcessFile> CollectionOfSysProcessFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessFile">See more about the SysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessFile.ModifiedById))]
		public virtual List<SysProcessFile> CollectionOfSysProcessFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessIntermediateEvent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessIntermediateEvent">See more about the SysProcessIntermediateEvent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessIntermediateEvent.CreatedById))]
		public virtual List<SysProcessIntermediateEvent> CollectionOfSysProcessIntermediateEventByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessIntermediateEvent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessIntermediateEvent">See more about the SysProcessIntermediateEvent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessIntermediateEvent.ModifiedById))]
		public virtual List<SysProcessIntermediateEvent> CollectionOfSysProcessIntermediateEventByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLog">See more about the SysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLog.CreatedById))]
		public virtual List<SysProcessLog> CollectionOfSysProcessLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLog">See more about the SysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLog.ModifiedById))]
		public virtual List<SysProcessLog> CollectionOfSysProcessLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessLog by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLog">See more about the SysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLog.OwnerId))]
		public virtual List<SysProcessLog> CollectionOfSysProcessLogByOwner { get; set; }

		/// <summary>
		/// Collection of SysProcessLogFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLogFolder">See more about the SysProcessLogFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLogFolder.CreatedById))]
		public virtual List<SysProcessLogFolder> CollectionOfSysProcessLogFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessLogFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLogFolder">See more about the SysProcessLogFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLogFolder.ModifiedById))]
		public virtual List<SysProcessLogFolder> CollectionOfSysProcessLogFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessLogInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLogInFolder">See more about the SysProcessLogInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLogInFolder.CreatedById))]
		public virtual List<SysProcessLogInFolder> CollectionOfSysProcessLogInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessLogInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLogInFolder">See more about the SysProcessLogInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLogInFolder.ModifiedById))]
		public virtual List<SysProcessLogInFolder> CollectionOfSysProcessLogInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessSchemaOperationRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessSchemaOperationRight">See more about the SysProcessSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessSchemaOperationRight.CreatedById))]
		public virtual List<SysProcessSchemaOperationRight> CollectionOfSysProcessSchemaOperationRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessSchemaOperationRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessSchemaOperationRight">See more about the SysProcessSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessSchemaOperationRight.ModifiedById))]
		public virtual List<SysProcessSchemaOperationRight> CollectionOfSysProcessSchemaOperationRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessStatus">See more about the SysProcessStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessStatus.CreatedById))]
		public virtual List<SysProcessStatus> CollectionOfSysProcessStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessStatus">See more about the SysProcessStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessStatus.ModifiedById))]
		public virtual List<SysProcessStatus> CollectionOfSysProcessStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessUserTask by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessUserTask">See more about the SysProcessUserTask model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessUserTask.CreatedById))]
		public virtual List<SysProcessUserTask> CollectionOfSysProcessUserTaskByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessUserTask by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessUserTask">See more about the SysProcessUserTask model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessUserTask.ModifiedById))]
		public virtual List<SysProcessUserTask> CollectionOfSysProcessUserTaskByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessUserTaskFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessUserTaskFolder">See more about the SysProcessUserTaskFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessUserTaskFolder.CreatedById))]
		public virtual List<SysProcessUserTaskFolder> CollectionOfSysProcessUserTaskFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessUserTaskFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessUserTaskFolder">See more about the SysProcessUserTaskFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessUserTaskFolder.ModifiedById))]
		public virtual List<SysProcessUserTaskFolder> CollectionOfSysProcessUserTaskFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessUserTaskInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessUserTaskInFolder">See more about the SysProcessUserTaskInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessUserTaskInFolder.CreatedById))]
		public virtual List<SysProcessUserTaskInFolder> CollectionOfSysProcessUserTaskInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProcessUserTaskInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessUserTaskInFolder">See more about the SysProcessUserTaskInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessUserTaskInFolder.ModifiedById))]
		public virtual List<SysProcessUserTaskInFolder> CollectionOfSysProcessUserTaskInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysProfileData by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProfileData">See more about the SysProfileData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProfileData.ContactId))]
		public virtual List<SysProfileData> CollectionOfSysProfileDataByContact { get; set; }

		/// <summary>
		/// Collection of SysProfileData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProfileData">See more about the SysProfileData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProfileData.CreatedById))]
		public virtual List<SysProfileData> CollectionOfSysProfileDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysProfileData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProfileData">See more about the SysProfileData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProfileData.ModifiedById))]
		public virtual List<SysProfileData> CollectionOfSysProfileDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryAction by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryAction">See more about the SysQueryAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryAction.CreatedById))]
		public virtual List<SysQueryAction> CollectionOfSysQueryActionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryAction by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryAction">See more about the SysQueryAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryAction.ModifiedById))]
		public virtual List<SysQueryAction> CollectionOfSysQueryActionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryDetector by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryDetector">See more about the SysQueryDetector model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryDetector.CreatedById))]
		public virtual List<SysQueryDetector> CollectionOfSysQueryDetectorByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryDetector by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryDetector">See more about the SysQueryDetector model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryDetector.ModifiedById))]
		public virtual List<SysQueryDetector> CollectionOfSysQueryDetectorByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryHandleRule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryHandleRule">See more about the SysQueryHandleRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryHandleRule.CreatedById))]
		public virtual List<SysQueryHandleRule> CollectionOfSysQueryHandleRuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryHandleRule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryHandleRule">See more about the SysQueryHandleRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryHandleRule.ModifiedById))]
		public virtual List<SysQueryHandleRule> CollectionOfSysQueryHandleRuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryRuleApplyLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryRuleApplyLog">See more about the SysQueryRuleApplyLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryRuleApplyLog.CreatedById))]
		public virtual List<SysQueryRuleApplyLog> CollectionOfSysQueryRuleApplyLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryRuleApplyLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryRuleApplyLog">See more about the SysQueryRuleApplyLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryRuleApplyLog.ModifiedById))]
		public virtual List<SysQueryRuleApplyLog> CollectionOfSysQueryRuleApplyLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysQuerySqlText by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQuerySqlText">See more about the SysQuerySqlText model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQuerySqlText.CreatedById))]
		public virtual List<SysQuerySqlText> CollectionOfSysQuerySqlTextByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysQuerySqlText by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQuerySqlText">See more about the SysQuerySqlText model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQuerySqlText.ModifiedById))]
		public virtual List<SysQuerySqlText> CollectionOfSysQuerySqlTextByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryStackTrace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryStackTrace">See more about the SysQueryStackTrace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryStackTrace.CreatedById))]
		public virtual List<SysQueryStackTrace> CollectionOfSysQueryStackTraceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysQueryStackTrace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryStackTrace">See more about the SysQueryStackTrace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryStackTrace.ModifiedById))]
		public virtual List<SysQueryStackTrace> CollectionOfSysQueryStackTraceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysRecentEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRecentEntity">See more about the SysRecentEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRecentEntity.CreatedById))]
		public virtual List<SysRecentEntity> CollectionOfSysRecentEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysRecentEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRecentEntity">See more about the SysRecentEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRecentEntity.ModifiedById))]
		public virtual List<SysRecentEntity> CollectionOfSysRecentEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysRecordPermissionExtension by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRecordPermissionExtension">See more about the SysRecordPermissionExtension model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRecordPermissionExtension.CreatedById))]
		public virtual List<SysRecordPermissionExtension> CollectionOfSysRecordPermissionExtensionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysRecordPermissionExtension by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRecordPermissionExtension">See more about the SysRecordPermissionExtension model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRecordPermissionExtension.ModifiedById))]
		public virtual List<SysRecordPermissionExtension> CollectionOfSysRecordPermissionExtensionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysRecoveryHashCode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRecoveryHashCode">See more about the SysRecoveryHashCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRecoveryHashCode.CreatedById))]
		public virtual List<SysRecoveryHashCode> CollectionOfSysRecoveryHashCodeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysRecoveryHashCode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRecoveryHashCode">See more about the SysRecoveryHashCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRecoveryHashCode.ModifiedById))]
		public virtual List<SysRecoveryHashCode> CollectionOfSysRecoveryHashCodeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysRegistrationData by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRegistrationData">See more about the SysRegistrationData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRegistrationData.ContactId))]
		public virtual List<SysRegistrationData> CollectionOfSysRegistrationDataByContact { get; set; }

		/// <summary>
		/// Collection of SysRegistrationData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRegistrationData">See more about the SysRegistrationData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRegistrationData.CreatedById))]
		public virtual List<SysRegistrationData> CollectionOfSysRegistrationDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysRegistrationData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRegistrationData">See more about the SysRegistrationData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRegistrationData.ModifiedById))]
		public virtual List<SysRegistrationData> CollectionOfSysRegistrationDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysReportTemplate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysReportTemplate">See more about the SysReportTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysReportTemplate.CreatedById))]
		public virtual List<SysReportTemplate> CollectionOfSysReportTemplateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysReportTemplate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysReportTemplate">See more about the SysReportTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysReportTemplate.ModifiedById))]
		public virtual List<SysReportTemplate> CollectionOfSysReportTemplateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysRepository by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRepository">See more about the SysRepository model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRepository.CreatedById))]
		public virtual List<SysRepository> CollectionOfSysRepositoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysRepository by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRepository">See more about the SysRepository model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRepository.ModifiedById))]
		public virtual List<SysRepository> CollectionOfSysRepositoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysRepositoryUser by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRepositoryUser">See more about the SysRepositoryUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRepositoryUser.CreatedById))]
		public virtual List<SysRepositoryUser> CollectionOfSysRepositoryUserByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysRepositoryUser by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRepositoryUser">See more about the SysRepositoryUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRepositoryUser.ModifiedById))]
		public virtual List<SysRepositoryUser> CollectionOfSysRepositoryUserByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysRoleInMobWorkplace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRoleInMobWorkplace">See more about the SysRoleInMobWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRoleInMobWorkplace.CreatedById))]
		public virtual List<SysRoleInMobWorkplace> CollectionOfSysRoleInMobWorkplaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysRoleInMobWorkplace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRoleInMobWorkplace">See more about the SysRoleInMobWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRoleInMobWorkplace.ModifiedById))]
		public virtual List<SysRoleInMobWorkplace> CollectionOfSysRoleInMobWorkplaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaAdminUnit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnit">See more about the SysSchemaAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnit.CreatedById))]
		public virtual List<SysSchemaAdminUnit> CollectionOfSysSchemaAdminUnitByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaAdminUnit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnit">See more about the SysSchemaAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnit.ModifiedById))]
		public virtual List<SysSchemaAdminUnit> CollectionOfSysSchemaAdminUnitByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaAdminUnitRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnitRight">See more about the SysSchemaAdminUnitRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnitRight.CreatedById))]
		public virtual List<SysSchemaAdminUnitRight> CollectionOfSysSchemaAdminUnitRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaAdminUnitRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnitRight">See more about the SysSchemaAdminUnitRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnitRight.ModifiedById))]
		public virtual List<SysSchemaAdminUnitRight> CollectionOfSysSchemaAdminUnitRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSchema by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchema">See more about the SysSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchema.CreatedById))]
		public virtual List<SysSchema> CollectionOfSysSchemaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSchema by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchema">See more about the SysSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchema.ModifiedById))]
		public virtual List<SysSchema> CollectionOfSysSchemaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaContent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaContent">See more about the SysSchemaContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaContent.CreatedById))]
		public virtual List<SysSchemaContent> CollectionOfSysSchemaContentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaContent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaContent">See more about the SysSchemaContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaContent.ModifiedById))]
		public virtual List<SysSchemaContent> CollectionOfSysSchemaContentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaDefOperationRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaDefOperationRight">See more about the SysSchemaDefOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaDefOperationRight.CreatedById))]
		public virtual List<SysSchemaDefOperationRight> CollectionOfSysSchemaDefOperationRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaDefOperationRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaDefOperationRight">See more about the SysSchemaDefOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaDefOperationRight.ModifiedById))]
		public virtual List<SysSchemaDefOperationRight> CollectionOfSysSchemaDefOperationRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaOperationRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaOperationRight">See more about the SysSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaOperationRight.CreatedById))]
		public virtual List<SysSchemaOperationRight> CollectionOfSysSchemaOperationRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaOperationRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaOperationRight">See more about the SysSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaOperationRight.ModifiedById))]
		public virtual List<SysSchemaOperationRight> CollectionOfSysSchemaOperationRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaProperty by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaProperty">See more about the SysSchemaProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaProperty.CreatedById))]
		public virtual List<SysSchemaProperty> CollectionOfSysSchemaPropertyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaProperty by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaProperty">See more about the SysSchemaProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaProperty.ModifiedById))]
		public virtual List<SysSchemaProperty> CollectionOfSysSchemaPropertyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSegmentExitMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSegmentExitMode">See more about the SysSegmentExitMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSegmentExitMode.CreatedById))]
		public virtual List<SysSegmentExitMode> CollectionOfSysSegmentExitModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSegmentExitMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSegmentExitMode">See more about the SysSegmentExitMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSegmentExitMode.ModifiedById))]
		public virtual List<SysSegmentExitMode> CollectionOfSysSegmentExitModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSegmentRefreshMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSegmentRefreshMode">See more about the SysSegmentRefreshMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSegmentRefreshMode.CreatedById))]
		public virtual List<SysSegmentRefreshMode> CollectionOfSysSegmentRefreshModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSegmentRefreshMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSegmentRefreshMode">See more about the SysSegmentRefreshMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSegmentRefreshMode.ModifiedById))]
		public virtual List<SysSegmentRefreshMode> CollectionOfSysSegmentRefreshModeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSegmentSystemStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSegmentSystemStatus">See more about the SysSegmentSystemStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSegmentSystemStatus.CreatedById))]
		public virtual List<SysSegmentSystemStatus> CollectionOfSysSegmentSystemStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSegmentSystemStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSegmentSystemStatus">See more about the SysSegmentSystemStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSegmentSystemStatus.ModifiedById))]
		public virtual List<SysSegmentSystemStatus> CollectionOfSysSegmentSystemStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSegmentUserStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSegmentUserStatus">See more about the SysSegmentUserStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSegmentUserStatus.CreatedById))]
		public virtual List<SysSegmentUserStatus> CollectionOfSysSegmentUserStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSegmentUserStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSegmentUserStatus">See more about the SysSegmentUserStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSegmentUserStatus.ModifiedById))]
		public virtual List<SysSegmentUserStatus> CollectionOfSysSegmentUserStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettings">See more about the SysSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettings.CreatedById))]
		public virtual List<SysSettings> CollectionOfSysSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettings">See more about the SysSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettings.ModifiedById))]
		public virtual List<SysSettings> CollectionOfSysSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsFolder">See more about the SysSettingsFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsFolder.CreatedById))]
		public virtual List<SysSettingsFolder> CollectionOfSysSettingsFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsFolder">See more about the SysSettingsFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsFolder.ModifiedById))]
		public virtual List<SysSettingsFolder> CollectionOfSysSettingsFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsInFolder">See more about the SysSettingsInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsInFolder.CreatedById))]
		public virtual List<SysSettingsInFolder> CollectionOfSysSettingsInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsInFolder">See more about the SysSettingsInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsInFolder.ModifiedById))]
		public virtual List<SysSettingsInFolder> CollectionOfSysSettingsInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsReferenceSchema by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsReferenceSchema">See more about the SysSettingsReferenceSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsReferenceSchema.CreatedById))]
		public virtual List<SysSettingsReferenceSchema> CollectionOfSysSettingsReferenceSchemaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsReferenceSchema by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsReferenceSchema">See more about the SysSettingsReferenceSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsReferenceSchema.ModifiedById))]
		public virtual List<SysSettingsReferenceSchema> CollectionOfSysSettingsReferenceSchemaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsRights by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsRights">See more about the SysSettingsRights model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsRights.CreatedById))]
		public virtual List<SysSettingsRights> CollectionOfSysSettingsRightsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsRights by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsRights">See more about the SysSettingsRights model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsRights.ModifiedById))]
		public virtual List<SysSettingsRights> CollectionOfSysSettingsRightsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsValue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsValue">See more about the SysSettingsValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsValue.CreatedById))]
		public virtual List<SysSettingsValue> CollectionOfSysSettingsValueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSettingsValue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsValue">See more about the SysSettingsValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsValue.ModifiedById))]
		public virtual List<SysSettingsValue> CollectionOfSysSettingsValueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSmsProvider by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSmsProvider">See more about the SysSmsProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSmsProvider.CreatedById))]
		public virtual List<SysSmsProvider> CollectionOfSysSmsProviderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSmsProvider by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSmsProvider">See more about the SysSmsProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSmsProvider.ModifiedById))]
		public virtual List<SysSmsProvider> CollectionOfSysSmsProviderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSolution by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSolution">See more about the SysSolution model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSolution.CreatedById))]
		public virtual List<SysSolution> CollectionOfSysSolutionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSolution by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSolution">See more about the SysSolution model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSolution.ModifiedById))]
		public virtual List<SysSolution> CollectionOfSysSolutionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSqlScriptDependency by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSqlScriptDependency">See more about the SysSqlScriptDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSqlScriptDependency.CreatedById))]
		public virtual List<SysSqlScriptDependency> CollectionOfSysSqlScriptDependencyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSqlScriptDependency by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSqlScriptDependency">See more about the SysSqlScriptDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSqlScriptDependency.ModifiedById))]
		public virtual List<SysSqlScriptDependency> CollectionOfSysSqlScriptDependencyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSSPCustomerSchema by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSSPCustomerSchema">See more about the SysSSPCustomerSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSSPCustomerSchema.CreatedById))]
		public virtual List<SysSSPCustomerSchema> CollectionOfSysSSPCustomerSchemaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSSPCustomerSchema by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSSPCustomerSchema">See more about the SysSSPCustomerSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSSPCustomerSchema.ModifiedById))]
		public virtual List<SysSSPCustomerSchema> CollectionOfSysSSPCustomerSchemaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSSPEntitySchemaAccessList by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSSPEntitySchemaAccessList">See more about the SysSSPEntitySchemaAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSSPEntitySchemaAccessList.CreatedById))]
		public virtual List<SysSSPEntitySchemaAccessList> CollectionOfSysSSPEntitySchemaAccessListByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSSPEntitySchemaAccessList by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSSPEntitySchemaAccessList">See more about the SysSSPEntitySchemaAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSSPEntitySchemaAccessList.ModifiedById))]
		public virtual List<SysSSPEntitySchemaAccessList> CollectionOfSysSSPEntitySchemaAccessListByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysStartTimerInProcess by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysStartTimerInProcess">See more about the SysStartTimerInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysStartTimerInProcess.CreatedById))]
		public virtual List<SysStartTimerInProcess> CollectionOfSysStartTimerInProcessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysStartTimerInProcess by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysStartTimerInProcess">See more about the SysStartTimerInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysStartTimerInProcess.ModifiedById))]
		public virtual List<SysStartTimerInProcess> CollectionOfSysStartTimerInProcessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysStartTimerType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysStartTimerType">See more about the SysStartTimerType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysStartTimerType.CreatedById))]
		public virtual List<SysStartTimerType> CollectionOfSysStartTimerTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysStartTimerType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysStartTimerType">See more about the SysStartTimerType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysStartTimerType.ModifiedById))]
		public virtual List<SysStartTimerType> CollectionOfSysStartTimerTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysStoringObjectState by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysStoringObjectState">See more about the SysStoringObjectState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysStoringObjectState.CreatedById))]
		public virtual List<SysStoringObjectState> CollectionOfSysStoringObjectStateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysStoringObjectState by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysStoringObjectState">See more about the SysStoringObjectState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysStoringObjectState.ModifiedById))]
		public virtual List<SysStoringObjectState> CollectionOfSysStoringObjectStateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSubProcessInProcess by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSubProcessInProcess">See more about the SysSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSubProcessInProcess.CreatedById))]
		public virtual List<SysSubProcessInProcess> CollectionOfSysSubProcessInProcessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSubProcessInProcess by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSubProcessInProcess">See more about the SysSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSubProcessInProcess.ModifiedById))]
		public virtual List<SysSubProcessInProcess> CollectionOfSysSubProcessInProcessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysSyncMetaData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSyncMetaData">See more about the SysSyncMetaData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSyncMetaData.CreatedById))]
		public virtual List<SysSyncMetaData> CollectionOfSysSyncMetaDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysSyncMetaData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSyncMetaData">See more about the SysSyncMetaData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSyncMetaData.ModifiedById))]
		public virtual List<SysSyncMetaData> CollectionOfSysSyncMetaDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslation">See more about the SysTranslation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslation.CreatedById))]
		public virtual List<SysTranslation> CollectionOfSysTranslationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslation">See more about the SysTranslation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslation.ModifiedById))]
		public virtual List<SysTranslation> CollectionOfSysTranslationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationFolder">See more about the SysTranslationFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationFolder.CreatedById))]
		public virtual List<SysTranslationFolder> CollectionOfSysTranslationFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationFolder">See more about the SysTranslationFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationFolder.ModifiedById))]
		public virtual List<SysTranslationFolder> CollectionOfSysTranslationFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationInFolder">See more about the SysTranslationInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationInFolder.CreatedById))]
		public virtual List<SysTranslationInFolder> CollectionOfSysTranslationInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationInFolder">See more about the SysTranslationInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationInFolder.ModifiedById))]
		public virtual List<SysTranslationInFolder> CollectionOfSysTranslationInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationInTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationInTag">See more about the SysTranslationInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationInTag.CreatedById))]
		public virtual List<SysTranslationInTag> CollectionOfSysTranslationInTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationInTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationInTag">See more about the SysTranslationInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationInTag.ModifiedById))]
		public virtual List<SysTranslationInTag> CollectionOfSysTranslationInTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationRepository by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationRepository">See more about the SysTranslationRepository model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationRepository.CreatedById))]
		public virtual List<SysTranslationRepository> CollectionOfSysTranslationRepositoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationRepository by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationRepository">See more about the SysTranslationRepository model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationRepository.ModifiedById))]
		public virtual List<SysTranslationRepository> CollectionOfSysTranslationRepositoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationTag">See more about the SysTranslationTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationTag.CreatedById))]
		public virtual List<SysTranslationTag> CollectionOfSysTranslationTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysTranslationTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationTag">See more about the SysTranslationTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationTag.ModifiedById))]
		public virtual List<SysTranslationTag> CollectionOfSysTranslationTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysTwoFactorAuthFlow by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTwoFactorAuthFlow">See more about the SysTwoFactorAuthFlow model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTwoFactorAuthFlow.CreatedById))]
		public virtual List<SysTwoFactorAuthFlow> CollectionOfSysTwoFactorAuthFlowByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysTwoFactorAuthFlow by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTwoFactorAuthFlow">See more about the SysTwoFactorAuthFlow model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTwoFactorAuthFlow.ModifiedById))]
		public virtual List<SysTwoFactorAuthFlow> CollectionOfSysTwoFactorAuthFlowByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysTwoFactorCode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTwoFactorCode">See more about the SysTwoFactorCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTwoFactorCode.CreatedById))]
		public virtual List<SysTwoFactorCode> CollectionOfSysTwoFactorCodeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysTwoFactorCode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTwoFactorCode">See more about the SysTwoFactorCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTwoFactorCode.ModifiedById))]
		public virtual List<SysTwoFactorCode> CollectionOfSysTwoFactorCodeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUIElementVisibility by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUIElementVisibility">See more about the SysUIElementVisibility model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUIElementVisibility.CreatedById))]
		public virtual List<SysUIElementVisibility> CollectionOfSysUIElementVisibilityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUIElementVisibility by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUIElementVisibility">See more about the SysUIElementVisibility model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUIElementVisibility.ModifiedById))]
		public virtual List<SysUIElementVisibility> CollectionOfSysUIElementVisibilityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserInRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserInRole">See more about the SysUserInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserInRole.CreatedById))]
		public virtual List<SysUserInRole> CollectionOfSysUserInRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserInRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserInRole">See more about the SysUserInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserInRole.ModifiedById))]
		public virtual List<SysUserInRole> CollectionOfSysUserInRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelLocalizableValue by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelLocalizableValue">See more about the SysUserLevelLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelLocalizableValue.CreatedById))]
		public virtual List<SysUserLevelLocalizableValue> CollectionOfSysUserLevelLocalizableValueByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelLocalizableValue by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelLocalizableValue">See more about the SysUserLevelLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelLocalizableValue.ModifiedById))]
		public virtual List<SysUserLevelLocalizableValue> CollectionOfSysUserLevelLocalizableValueByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchema by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchema">See more about the SysUserLevelSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchema.CreatedById))]
		public virtual List<SysUserLevelSchema> CollectionOfSysUserLevelSchemaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchema by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchema">See more about the SysUserLevelSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchema.ModifiedById))]
		public virtual List<SysUserLevelSchema> CollectionOfSysUserLevelSchemaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaClientSource by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaClientSource">See more about the SysUserLevelSchemaClientSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaClientSource.CreatedById))]
		public virtual List<SysUserLevelSchemaClientSource> CollectionOfSysUserLevelSchemaClientSourceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaClientSource by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaClientSource">See more about the SysUserLevelSchemaClientSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaClientSource.ModifiedById))]
		public virtual List<SysUserLevelSchemaClientSource> CollectionOfSysUserLevelSchemaClientSourceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaContent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaContent">See more about the SysUserLevelSchemaContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaContent.CreatedById))]
		public virtual List<SysUserLevelSchemaContent> CollectionOfSysUserLevelSchemaContentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaContent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaContent">See more about the SysUserLevelSchemaContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaContent.ModifiedById))]
		public virtual List<SysUserLevelSchemaContent> CollectionOfSysUserLevelSchemaContentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaProperty by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaProperty">See more about the SysUserLevelSchemaProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaProperty.CreatedById))]
		public virtual List<SysUserLevelSchemaProperty> CollectionOfSysUserLevelSchemaPropertyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaProperty by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaProperty">See more about the SysUserLevelSchemaProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaProperty.ModifiedById))]
		public virtual List<SysUserLevelSchemaProperty> CollectionOfSysUserLevelSchemaPropertyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserProfile by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserProfile">See more about the SysUserProfile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserProfile.ContactId))]
		public virtual List<SysUserProfile> CollectionOfSysUserProfileByContact { get; set; }

		/// <summary>
		/// Collection of SysUserProfile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserProfile">See more about the SysUserProfile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserProfile.CreatedById))]
		public virtual List<SysUserProfile> CollectionOfSysUserProfileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserProfile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserProfile">See more about the SysUserProfile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserProfile.ModifiedById))]
		public virtual List<SysUserProfile> CollectionOfSysUserProfileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserRoleNotInhByMng by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserRoleNotInhByMng">See more about the SysUserRoleNotInhByMng model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserRoleNotInhByMng.CreatedById))]
		public virtual List<SysUserRoleNotInhByMng> CollectionOfSysUserRoleNotInhByMngByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserRoleNotInhByMng by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserRoleNotInhByMng">See more about the SysUserRoleNotInhByMng model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserRoleNotInhByMng.ModifiedById))]
		public virtual List<SysUserRoleNotInhByMng> CollectionOfSysUserRoleNotInhByMngByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysUserSession by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserSession">See more about the SysUserSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserSession.CreatedById))]
		public virtual List<SysUserSession> CollectionOfSysUserSessionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysUserSession by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserSession">See more about the SysUserSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserSession.ModifiedById))]
		public virtual List<SysUserSession> CollectionOfSysUserSessionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysWebFarmSettings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWebFarmSettings">See more about the SysWebFarmSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWebFarmSettings.CreatedById))]
		public virtual List<SysWebFarmSettings> CollectionOfSysWebFarmSettingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysWebFarmSettings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWebFarmSettings">See more about the SysWebFarmSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWebFarmSettings.ModifiedById))]
		public virtual List<SysWebFarmSettings> CollectionOfSysWebFarmSettingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysWidgetDashboard by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWidgetDashboard">See more about the SysWidgetDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWidgetDashboard.CreatedById))]
		public virtual List<SysWidgetDashboard> CollectionOfSysWidgetDashboardByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysWidgetDashboard by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWidgetDashboard">See more about the SysWidgetDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWidgetDashboard.ModifiedById))]
		public virtual List<SysWidgetDashboard> CollectionOfSysWidgetDashboardByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysWorkplace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWorkplace">See more about the SysWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWorkplace.CreatedById))]
		public virtual List<SysWorkplace> CollectionOfSysWorkplaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysWorkplace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWorkplace">See more about the SysWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWorkplace.ModifiedById))]
		public virtual List<SysWorkplace> CollectionOfSysWorkplaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysWorkplaceType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWorkplaceType">See more about the SysWorkplaceType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWorkplaceType.CreatedById))]
		public virtual List<SysWorkplaceType> CollectionOfSysWorkplaceTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysWorkplaceType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWorkplaceType">See more about the SysWorkplaceType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWorkplaceType.ModifiedById))]
		public virtual List<SysWorkplaceType> CollectionOfSysWorkplaceTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysWorkspace by column BuildODataStartedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWorkspace">See more about the SysWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWorkspace.BuildODataStartedById))]
		public virtual List<SysWorkspace> CollectionOfSysWorkspaceByBuildODataStartedBy { get; set; }

		/// <summary>
		/// Collection of SysWorkspace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWorkspace">See more about the SysWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWorkspace.CreatedById))]
		public virtual List<SysWorkspace> CollectionOfSysWorkspaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysWorkspace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWorkspace">See more about the SysWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWorkspace.ModifiedById))]
		public virtual List<SysWorkspace> CollectionOfSysWorkspaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectionRule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectionRule">See more about the SysXssProtectionRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectionRule.CreatedById))]
		public virtual List<SysXssProtectionRule> CollectionOfSysXssProtectionRuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectionRule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectionRule">See more about the SysXssProtectionRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectionRule.ModifiedById))]
		public virtual List<SysXssProtectionRule> CollectionOfSysXssProtectionRuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectionRuleExclusion by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectionRuleExclusion">See more about the SysXssProtectionRuleExclusion model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectionRuleExclusion.CreatedById))]
		public virtual List<SysXssProtectionRuleExclusion> CollectionOfSysXssProtectionRuleExclusionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectionRuleExclusion by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectionRuleExclusion">See more about the SysXssProtectionRuleExclusion model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectionRuleExclusion.ModifiedById))]
		public virtual List<SysXssProtectionRuleExclusion> CollectionOfSysXssProtectionRuleExclusionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectRuleExclType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectRuleExclType">See more about the SysXssProtectRuleExclType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectRuleExclType.CreatedById))]
		public virtual List<SysXssProtectRuleExclType> CollectionOfSysXssProtectRuleExclTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectRuleExclType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectRuleExclType">See more about the SysXssProtectRuleExclType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectRuleExclType.ModifiedById))]
		public virtual List<SysXssProtectRuleExclType> CollectionOfSysXssProtectRuleExclTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectRuleType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectRuleType">See more about the SysXssProtectRuleType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectRuleType.CreatedById))]
		public virtual List<SysXssProtectRuleType> CollectionOfSysXssProtectRuleTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectRuleType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectRuleType">See more about the SysXssProtectRuleType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectRuleType.ModifiedById))]
		public virtual List<SysXssProtectRuleType> CollectionOfSysXssProtectRuleTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectRuleViolation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectRuleViolation">See more about the SysXssProtectRuleViolation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectRuleViolation.CreatedById))]
		public virtual List<SysXssProtectRuleViolation> CollectionOfSysXssProtectRuleViolationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of SysXssProtectRuleViolation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectRuleViolation">See more about the SysXssProtectRuleViolation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectRuleViolation.ModifiedById))]
		public virtual List<SysXssProtectRuleViolation> CollectionOfSysXssProtectRuleViolationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TagAccess by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagAccess">See more about the TagAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagAccess.CreatedById))]
		public virtual List<TagAccess> CollectionOfTagAccessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TagAccess by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagAccess">See more about the TagAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagAccess.ModifiedById))]
		public virtual List<TagAccess> CollectionOfTagAccessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TagAccessGrantee by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagAccessGrantee">See more about the TagAccessGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagAccessGrantee.CreatedById))]
		public virtual List<TagAccessGrantee> CollectionOfTagAccessGranteeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TagAccessGrantee by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagAccessGrantee">See more about the TagAccessGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagAccessGrantee.ModifiedById))]
		public virtual List<TagAccessGrantee> CollectionOfTagAccessGranteeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Tag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Tag">See more about the Tag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Tag.CreatedById))]
		public virtual List<Tag> CollectionOfTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Tag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Tag">See more about the Tag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Tag.ModifiedById))]
		public virtual List<Tag> CollectionOfTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TagInRecord by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagInRecord">See more about the TagInRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagInRecord.CreatedById))]
		public virtual List<TagInRecord> CollectionOfTagInRecordByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TagInRecord by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagInRecord">See more about the TagInRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagInRecord.ModifiedById))]
		public virtual List<TagInRecord> CollectionOfTagInRecordByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TagInSchema by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagInSchema">See more about the TagInSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagInSchema.CreatedById))]
		public virtual List<TagInSchema> CollectionOfTagInSchemaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TagInSchema by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagInSchema">See more about the TagInSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagInSchema.ModifiedById))]
		public virtual List<TagInSchema> CollectionOfTagInSchemaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TagType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagType">See more about the TagType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagType.CreatedById))]
		public virtual List<TagType> CollectionOfTagTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TagType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagType">See more about the TagType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagType.ModifiedById))]
		public virtual List<TagType> CollectionOfTagTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Tax by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Tax">See more about the Tax model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Tax.CreatedById))]
		public virtual List<Tax> CollectionOfTaxByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Tax by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Tax">See more about the Tax model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Tax.ModifiedById))]
		public virtual List<Tax> CollectionOfTaxByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TechnicalUsersObjectPermissions by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TechnicalUsersObjectPermissions">See more about the TechnicalUsersObjectPermissions model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TechnicalUsersObjectPermissions.CreatedById))]
		public virtual List<TechnicalUsersObjectPermissions> CollectionOfTechnicalUsersObjectPermissionsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TechnicalUsersObjectPermissions by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TechnicalUsersObjectPermissions">See more about the TechnicalUsersObjectPermissions model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TechnicalUsersObjectPermissions.ModifiedById))]
		public virtual List<TechnicalUsersObjectPermissions> CollectionOfTechnicalUsersObjectPermissionsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Territory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Territory">See more about the Territory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Territory.CreatedById))]
		public virtual List<Territory> CollectionOfTerritoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Territory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Territory">See more about the Territory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Territory.ModifiedById))]
		public virtual List<Territory> CollectionOfTerritoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TimelinePageSetting by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TimelinePageSetting">See more about the TimelinePageSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TimelinePageSetting.CreatedById))]
		public virtual List<TimelinePageSetting> CollectionOfTimelinePageSettingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TimelinePageSetting by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TimelinePageSetting">See more about the TimelinePageSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TimelinePageSetting.ModifiedById))]
		public virtual List<TimelinePageSetting> CollectionOfTimelinePageSettingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TimelineTileSetting by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TimelineTileSetting">See more about the TimelineTileSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TimelineTileSetting.CreatedById))]
		public virtual List<TimelineTileSetting> CollectionOfTimelineTileSettingByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TimelineTileSetting by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TimelineTileSetting">See more about the TimelineTileSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TimelineTileSetting.ModifiedById))]
		public virtual List<TimelineTileSetting> CollectionOfTimelineTileSettingByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TimeUnit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TimeUnit">See more about the TimeUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TimeUnit.CreatedById))]
		public virtual List<TimeUnit> CollectionOfTimeUnitByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TimeUnit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TimeUnit">See more about the TimeUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TimeUnit.ModifiedById))]
		public virtual List<TimeUnit> CollectionOfTimeUnitByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TimeZone by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TimeZone">See more about the TimeZone model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TimeZone.CreatedById))]
		public virtual List<TimeZone> CollectionOfTimeZoneByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TimeZone by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TimeZone">See more about the TimeZone model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TimeZone.ModifiedById))]
		public virtual List<TimeZone> CollectionOfTimeZoneByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TotpSecret by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TotpSecret">See more about the TotpSecret model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TotpSecret.CreatedById))]
		public virtual List<TotpSecret> CollectionOfTotpSecretByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TotpSecret by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TotpSecret">See more about the TotpSecret model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TotpSecret.ModifiedById))]
		public virtual List<TotpSecret> CollectionOfTotpSecretByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TotpSetupToken by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TotpSetupToken">See more about the TotpSetupToken model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TotpSetupToken.CreatedById))]
		public virtual List<TotpSetupToken> CollectionOfTotpSetupTokenByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TotpSetupToken by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TotpSetupToken">See more about the TotpSetupToken model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TotpSetupToken.ModifiedById))]
		public virtual List<TotpSetupToken> CollectionOfTotpSetupTokenByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TranslationColumnLengthExceededBehavior by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TranslationColumnLengthExceededBehavior">See more about the TranslationColumnLengthExceededBehavior model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TranslationColumnLengthExceededBehavior.CreatedById))]
		public virtual List<TranslationColumnLengthExceededBehavior> CollectionOfTranslationColumnLengthExceededBehaviorByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TranslationColumnLengthExceededBehavior by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TranslationColumnLengthExceededBehavior">See more about the TranslationColumnLengthExceededBehavior model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TranslationColumnLengthExceededBehavior.ModifiedById))]
		public virtual List<TranslationColumnLengthExceededBehavior> CollectionOfTranslationColumnLengthExceededBehaviorByModifiedBy { get; set; }

		/// <summary>
		/// Collection of TranslationStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TranslationStatus">See more about the TranslationStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TranslationStatus.CreatedById))]
		public virtual List<TranslationStatus> CollectionOfTranslationStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of TranslationStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TranslationStatus">See more about the TranslationStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TranslationStatus.ModifiedById))]
		public virtual List<TranslationStatus> CollectionOfTranslationStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UIRedirectBlacklist by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UIRedirectBlacklist">See more about the UIRedirectBlacklist model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UIRedirectBlacklist.CreatedById))]
		public virtual List<UIRedirectBlacklist> CollectionOfUIRedirectBlacklistByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UIRedirectBlacklist by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UIRedirectBlacklist">See more about the UIRedirectBlacklist model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UIRedirectBlacklist.ModifiedById))]
		public virtual List<UIRedirectBlacklist> CollectionOfUIRedirectBlacklistByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UISwitcherAdminUnitUIType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UISwitcherAdminUnitUIType">See more about the UISwitcherAdminUnitUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UISwitcherAdminUnitUIType.CreatedById))]
		public virtual List<UISwitcherAdminUnitUIType> CollectionOfUISwitcherAdminUnitUITypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UISwitcherAdminUnitUIType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UISwitcherAdminUnitUIType">See more about the UISwitcherAdminUnitUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UISwitcherAdminUnitUIType.ModifiedById))]
		public virtual List<UISwitcherAdminUnitUIType> CollectionOfUISwitcherAdminUnitUITypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UIType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UIType">See more about the UIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UIType.CreatedById))]
		public virtual List<UIType> CollectionOfUITypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UIType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UIType">See more about the UIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UIType.ModifiedById))]
		public virtual List<UIType> CollectionOfUITypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Unit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Unit">See more about the Unit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Unit.CreatedById))]
		public virtual List<Unit> CollectionOfUnitByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Unit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Unit">See more about the Unit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Unit.ModifiedById))]
		public virtual List<Unit> CollectionOfUnitByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UnitForCalculation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UnitForCalculation">See more about the UnitForCalculation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UnitForCalculation.CreatedById))]
		public virtual List<UnitForCalculation> CollectionOfUnitForCalculationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UnitForCalculation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UnitForCalculation">See more about the UnitForCalculation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UnitForCalculation.ModifiedById))]
		public virtual List<UnitForCalculation> CollectionOfUnitForCalculationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UserAttributes by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UserAttributes">See more about the UserAttributes model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UserAttributes.CreatedById))]
		public virtual List<UserAttributes> CollectionOfUserAttributesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UserAttributes by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UserAttributes">See more about the UserAttributes model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UserAttributes.ModifiedById))]
		public virtual List<UserAttributes> CollectionOfUserAttributesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UserConsentHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UserConsentHistory">See more about the UserConsentHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UserConsentHistory.CreatedById))]
		public virtual List<UserConsentHistory> CollectionOfUserConsentHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UserConsentHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UserConsentHistory">See more about the UserConsentHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UserConsentHistory.ModifiedById))]
		public virtual List<UserConsentHistory> CollectionOfUserConsentHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UserOAuthSharedAccess by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UserOAuthSharedAccess">See more about the UserOAuthSharedAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UserOAuthSharedAccess.CreatedById))]
		public virtual List<UserOAuthSharedAccess> CollectionOfUserOAuthSharedAccessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UserOAuthSharedAccess by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UserOAuthSharedAccess">See more about the UserOAuthSharedAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UserOAuthSharedAccess.ModifiedById))]
		public virtual List<UserOAuthSharedAccess> CollectionOfUserOAuthSharedAccessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorApplication by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorApplication">See more about the UsrVendorApplication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorApplication.CreatedById))]
		public virtual List<UsrVendorApplication> CollectionOfUsrVendorApplicationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorApplication by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorApplication">See more about the UsrVendorApplication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorApplication.ModifiedById))]
		public virtual List<UsrVendorApplication> CollectionOfUsrVendorApplicationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorApplicationStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorApplicationStatus">See more about the UsrVendorApplicationStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorApplicationStatus.CreatedById))]
		public virtual List<UsrVendorApplicationStatus> CollectionOfUsrVendorApplicationStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorApplicationStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorApplicationStatus">See more about the UsrVendorApplicationStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorApplicationStatus.ModifiedById))]
		public virtual List<UsrVendorApplicationStatus> CollectionOfUsrVendorApplicationStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorDocumentType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorDocumentType">See more about the UsrVendorDocumentType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorDocumentType.CreatedById))]
		public virtual List<UsrVendorDocumentType> CollectionOfUsrVendorDocumentTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorDocumentType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorDocumentType">See more about the UsrVendorDocumentType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorDocumentType.ModifiedById))]
		public virtual List<UsrVendorDocumentType> CollectionOfUsrVendorDocumentTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorEvidence by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorEvidence">See more about the UsrVendorEvidence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorEvidence.CreatedById))]
		public virtual List<UsrVendorEvidence> CollectionOfUsrVendorEvidenceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorEvidence by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorEvidence">See more about the UsrVendorEvidence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorEvidence.ModifiedById))]
		public virtual List<UsrVendorEvidence> CollectionOfUsrVendorEvidenceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorEvidenceStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorEvidenceStatus">See more about the UsrVendorEvidenceStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorEvidenceStatus.CreatedById))]
		public virtual List<UsrVendorEvidenceStatus> CollectionOfUsrVendorEvidenceStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorEvidenceStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorEvidenceStatus">See more about the UsrVendorEvidenceStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorEvidenceStatus.ModifiedById))]
		public virtual List<UsrVendorEvidenceStatus> CollectionOfUsrVendorEvidenceStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorRequirementDocument by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorRequirementDocument">See more about the UsrVendorRequirementDocument model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorRequirementDocument.CreatedById))]
		public virtual List<UsrVendorRequirementDocument> CollectionOfUsrVendorRequirementDocumentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorRequirementDocument by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorRequirementDocument">See more about the UsrVendorRequirementDocument model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorRequirementDocument.ModifiedById))]
		public virtual List<UsrVendorRequirementDocument> CollectionOfUsrVendorRequirementDocumentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorRequirementRule by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorRequirementRule">See more about the UsrVendorRequirementRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorRequirementRule.CreatedById))]
		public virtual List<UsrVendorRequirementRule> CollectionOfUsrVendorRequirementRuleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of UsrVendorRequirementRule by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorRequirementRule">See more about the UsrVendorRequirementRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorRequirementRule.ModifiedById))]
		public virtual List<UsrVendorRequirementRule> CollectionOfUsrVendorRequirementRuleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VideoHelp by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VideoHelp">See more about the VideoHelp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VideoHelp.CreatedById))]
		public virtual List<VideoHelp> CollectionOfVideoHelpByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VideoHelp by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VideoHelp">See more about the VideoHelp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VideoHelp.ModifiedById))]
		public virtual List<VideoHelp> CollectionOfVideoHelpByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VirtualEmailTplContent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VirtualEmailTplContent">See more about the VirtualEmailTplContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VirtualEmailTplContent.CreatedById))]
		public virtual List<VirtualEmailTplContent> CollectionOfVirtualEmailTplContentByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VirtualEmailTplContent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VirtualEmailTplContent">See more about the VirtualEmailTplContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VirtualEmailTplContent.ModifiedById))]
		public virtual List<VirtualEmailTplContent> CollectionOfVirtualEmailTplContentByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VisaStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VisaStatus">See more about the VisaStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VisaStatus.CreatedById))]
		public virtual List<VisaStatus> CollectionOfVisaStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VisaStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VisaStatus">See more about the VisaStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VisaStatus.ModifiedById))]
		public virtual List<VisaStatus> CollectionOfVisaStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwAccountDuplicate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountDuplicate">See more about the VwAccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountDuplicate.CreatedById))]
		public virtual List<VwAccountDuplicate> CollectionOfVwAccountDuplicateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwAccountDuplicate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountDuplicate">See more about the VwAccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountDuplicate.ModifiedById))]
		public virtual List<VwAccountDuplicate> CollectionOfVwAccountDuplicateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwAccountModuleHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountModuleHistory">See more about the VwAccountModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountModuleHistory.CreatedById))]
		public virtual List<VwAccountModuleHistory> CollectionOfVwAccountModuleHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwAccountModuleHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountModuleHistory">See more about the VwAccountModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountModuleHistory.ModifiedById))]
		public virtual List<VwAccountModuleHistory> CollectionOfVwAccountModuleHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwAccountRelationship by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountRelationship">See more about the VwAccountRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountRelationship.CreatedById))]
		public virtual List<VwAccountRelationship> CollectionOfVwAccountRelationshipByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwAccountRelationship by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountRelationship">See more about the VwAccountRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountRelationship.ModifiedById))]
		public virtual List<VwAccountRelationship> CollectionOfVwAccountRelationshipByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwAccountRelationship by column RelatedContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountRelationship">See more about the VwAccountRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountRelationship.RelatedContactId))]
		public virtual List<VwAccountRelationship> CollectionOfVwAccountRelationshipByRelatedContact { get; set; }

		/// <summary>
		/// Collection of VwAdministrativeObjects by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAdministrativeObjects">See more about the VwAdministrativeObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAdministrativeObjects.CreatedById))]
		public virtual List<VwAdministrativeObjects> CollectionOfVwAdministrativeObjectsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwAdministrativeObjects by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAdministrativeObjects">See more about the VwAdministrativeObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAdministrativeObjects.ModifiedById))]
		public virtual List<VwAdministrativeObjects> CollectionOfVwAdministrativeObjectsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwAnniversary by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAnniversary">See more about the VwAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAnniversary.ContactId))]
		public virtual List<VwAnniversary> CollectionOfVwAnniversaryByContact { get; set; }

		/// <summary>
		/// Collection of VwAnniversary by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAnniversary">See more about the VwAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAnniversary.CreatedById))]
		public virtual List<VwAnniversary> CollectionOfVwAnniversaryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwAnniversary by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAnniversary">See more about the VwAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAnniversary.ModifiedById))]
		public virtual List<VwAnniversary> CollectionOfVwAnniversaryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwCommandAction by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCommandAction">See more about the VwCommandAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCommandAction.CreatedById))]
		public virtual List<VwCommandAction> CollectionOfVwCommandActionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwCommandAction by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCommandAction">See more about the VwCommandAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCommandAction.ModifiedById))]
		public virtual List<VwCommandAction> CollectionOfVwCommandActionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwCompilationErrors by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCompilationErrors">See more about the VwCompilationErrors model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCompilationErrors.CreatedById))]
		public virtual List<VwCompilationErrors> CollectionOfVwCompilationErrorsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwCompilationErrors by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCompilationErrors">See more about the VwCompilationErrors model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCompilationErrors.ModifiedById))]
		public virtual List<VwCompilationErrors> CollectionOfVwCompilationErrorsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwContactDuplicate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactDuplicate">See more about the VwContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactDuplicate.CreatedById))]
		public virtual List<VwContactDuplicate> CollectionOfVwContactDuplicateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwContactDuplicate by column Entity1Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactDuplicate">See more about the VwContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactDuplicate.Entity1Id))]
		public virtual List<VwContactDuplicate> CollectionOfVwContactDuplicateByEntity1 { get; set; }

		/// <summary>
		/// Collection of VwContactDuplicate by column Entity2Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactDuplicate">See more about the VwContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactDuplicate.Entity2Id))]
		public virtual List<VwContactDuplicate> CollectionOfVwContactDuplicateByEntity2 { get; set; }

		/// <summary>
		/// Collection of VwContactDuplicate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactDuplicate">See more about the VwContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactDuplicate.ModifiedById))]
		public virtual List<VwContactDuplicate> CollectionOfVwContactDuplicateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwContactModuleHistory by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactModuleHistory">See more about the VwContactModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactModuleHistory.ContactId))]
		public virtual List<VwContactModuleHistory> CollectionOfVwContactModuleHistoryByContact { get; set; }

		/// <summary>
		/// Collection of VwContactModuleHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactModuleHistory">See more about the VwContactModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactModuleHistory.CreatedById))]
		public virtual List<VwContactModuleHistory> CollectionOfVwContactModuleHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwContactModuleHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactModuleHistory">See more about the VwContactModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactModuleHistory.ModifiedById))]
		public virtual List<VwContactModuleHistory> CollectionOfVwContactModuleHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwContactRelationship by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactRelationship">See more about the VwContactRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactRelationship.ContactId))]
		public virtual List<VwContactRelationship> CollectionOfVwContactRelationshipByContact { get; set; }

		/// <summary>
		/// Collection of VwContactRelationship by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactRelationship">See more about the VwContactRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactRelationship.CreatedById))]
		public virtual List<VwContactRelationship> CollectionOfVwContactRelationshipByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwContactRelationship by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactRelationship">See more about the VwContactRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactRelationship.ModifiedById))]
		public virtual List<VwContactRelationship> CollectionOfVwContactRelationshipByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwContactRelationship by column RelatedContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactRelationship">See more about the VwContactRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactRelationship.RelatedContactId))]
		public virtual List<VwContactRelationship> CollectionOfVwContactRelationshipByRelatedContact { get; set; }

		/// <summary>
		/// Collection of VwCopilotRequest by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotRequest">See more about the VwCopilotRequest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotRequest.CreatedById))]
		public virtual List<VwCopilotRequest> CollectionOfVwCopilotRequestByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwCopilotRequest by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotRequest">See more about the VwCopilotRequest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotRequest.ModifiedById))]
		public virtual List<VwCopilotRequest> CollectionOfVwCopilotRequestByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionEx by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx">See more about the VwCopilotSessionEx model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx.CreatedById))]
		public virtual List<VwCopilotSessionEx> CollectionOfVwCopilotSessionExByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionEx by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx">See more about the VwCopilotSessionEx model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx.ModifiedById))]
		public virtual List<VwCopilotSessionEx> CollectionOfVwCopilotSessionExByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwDuplicatesRuleType by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwDuplicatesRuleType">See more about the VwDuplicatesRuleType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwDuplicatesRuleType.CreatedById))]
		public virtual List<VwDuplicatesRuleType> CollectionOfVwDuplicatesRuleTypeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwDuplicatesRuleType by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwDuplicatesRuleType">See more about the VwDuplicatesRuleType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwDuplicatesRuleType.ModifiedById))]
		public virtual List<VwDuplicatesRuleType> CollectionOfVwDuplicatesRuleTypeByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwEmployeesHierarchy by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEmployeesHierarchy">See more about the VwEmployeesHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEmployeesHierarchy.CreatedById))]
		public virtual List<VwEmployeesHierarchy> CollectionOfVwEmployeesHierarchyByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwEmployeesHierarchy by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEmployeesHierarchy">See more about the VwEmployeesHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEmployeesHierarchy.ModifiedById))]
		public virtual List<VwEmployeesHierarchy> CollectionOfVwEmployeesHierarchyByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwEntityInProcess by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEntityInProcess">See more about the VwEntityInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEntityInProcess.CreatedById))]
		public virtual List<VwEntityInProcess> CollectionOfVwEntityInProcessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwEntityInProcess by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEntityInProcess">See more about the VwEntityInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEntityInProcess.ModifiedById))]
		public virtual List<VwEntityInProcess> CollectionOfVwEntityInProcessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwEntityObjects by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEntityObjects">See more about the VwEntityObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEntityObjects.CreatedById))]
		public virtual List<VwEntityObjects> CollectionOfVwEntityObjectsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwEntityObjects by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEntityObjects">See more about the VwEntityObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEntityObjects.ModifiedById))]
		public virtual List<VwEntityObjects> CollectionOfVwEntityObjectsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwExpiringLicense by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwExpiringLicense">See more about the VwExpiringLicense model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwExpiringLicense.CreatedById))]
		public virtual List<VwExpiringLicense> CollectionOfVwExpiringLicenseByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwExpiringLicense by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwExpiringLicense">See more about the VwExpiringLicense model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwExpiringLicense.ModifiedById))]
		public virtual List<VwExpiringLicense> CollectionOfVwExpiringLicenseByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwIsolatedRecord by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwIsolatedRecord">See more about the VwIsolatedRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwIsolatedRecord.CreatedById))]
		public virtual List<VwIsolatedRecord> CollectionOfVwIsolatedRecordByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwIsolatedRecord by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwIsolatedRecord">See more about the VwIsolatedRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwIsolatedRecord.ModifiedById))]
		public virtual List<VwIsolatedRecord> CollectionOfVwIsolatedRecordByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwLogObjects by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwLogObjects">See more about the VwLogObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwLogObjects.CreatedById))]
		public virtual List<VwLogObjects> CollectionOfVwLogObjectsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwLogObjects by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwLogObjects">See more about the VwLogObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwLogObjects.ModifiedById))]
		public virtual List<VwLogObjects> CollectionOfVwLogObjectsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwMobileSysSchema by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwMobileSysSchema">See more about the VwMobileSysSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwMobileSysSchema.CreatedById))]
		public virtual List<VwMobileSysSchema> CollectionOfVwMobileSysSchemaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwMobileSysSchema by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwMobileSysSchema">See more about the VwMobileSysSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwMobileSysSchema.ModifiedById))]
		public virtual List<VwMobileSysSchema> CollectionOfVwMobileSysSchemaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwModuleHistory by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwModuleHistory">See more about the VwModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwModuleHistory.ContactId))]
		public virtual List<VwModuleHistory> CollectionOfVwModuleHistoryByContact { get; set; }

		/// <summary>
		/// Collection of VwModuleHistory by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwModuleHistory">See more about the VwModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwModuleHistory.CreatedById))]
		public virtual List<VwModuleHistory> CollectionOfVwModuleHistoryByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwModuleHistory by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwModuleHistory">See more about the VwModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwModuleHistory.ModifiedById))]
		public virtual List<VwModuleHistory> CollectionOfVwModuleHistoryByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwOAuthAppUser by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwOAuthAppUser">See more about the VwOAuthAppUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwOAuthAppUser.CreatedById))]
		public virtual List<VwOAuthAppUser> CollectionOfVwOAuthAppUserByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwOAuthAppUser by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwOAuthAppUser">See more about the VwOAuthAppUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwOAuthAppUser.ModifiedById))]
		public virtual List<VwOAuthAppUser> CollectionOfVwOAuthAppUserByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwPageTemplate by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwPageTemplate">See more about the VwPageTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwPageTemplate.CreatedById))]
		public virtual List<VwPageTemplate> CollectionOfVwPageTemplateByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwPageTemplate by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwPageTemplate">See more about the VwPageTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwPageTemplate.ModifiedById))]
		public virtual List<VwPageTemplate> CollectionOfVwPageTemplateByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessDashboard by column ElementOwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessDashboard">See more about the VwProcessDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessDashboard.ElementOwnerId))]
		public virtual List<VwProcessDashboard> CollectionOfVwProcessDashboardByElementOwner { get; set; }

		/// <summary>
		/// Collection of VwProcessDashboard by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessDashboard">See more about the VwProcessDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessDashboard.OwnerId))]
		public virtual List<VwProcessDashboard> CollectionOfVwProcessDashboardByOwner { get; set; }

		/// <summary>
		/// Collection of VwProcessDashboard by column ProcessOwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessDashboard">See more about the VwProcessDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessDashboard.ProcessOwnerId))]
		public virtual List<VwProcessDashboard> CollectionOfVwProcessDashboardByProcessOwner { get; set; }

		/// <summary>
		/// Collection of VwProcessLib by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLib">See more about the VwProcessLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLib.CreatedById))]
		public virtual List<VwProcessLib> CollectionOfVwProcessLibByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessLib by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLib">See more about the VwProcessLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLib.ModifiedById))]
		public virtual List<VwProcessLib> CollectionOfVwProcessLibByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFile">See more about the VwProcessLibFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFile.CreatedById))]
		public virtual List<VwProcessLibFile> CollectionOfVwProcessLibFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFile">See more about the VwProcessLibFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFile.LockedById))]
		public virtual List<VwProcessLibFile> CollectionOfVwProcessLibFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFile">See more about the VwProcessLibFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFile.ModifiedById))]
		public virtual List<VwProcessLibFile> CollectionOfVwProcessLibFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFolder">See more about the VwProcessLibFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFolder.CreatedById))]
		public virtual List<VwProcessLibFolder> CollectionOfVwProcessLibFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFolder">See more about the VwProcessLibFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFolder.ModifiedById))]
		public virtual List<VwProcessLibFolder> CollectionOfVwProcessLibFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessLibInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibInFolder">See more about the VwProcessLibInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibInFolder.CreatedById))]
		public virtual List<VwProcessLibInFolder> CollectionOfVwProcessLibInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessLibInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibInFolder">See more about the VwProcessLibInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibInFolder.ModifiedById))]
		public virtual List<VwProcessLibInFolder> CollectionOfVwProcessLibInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessStartEvent by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessStartEvent">See more about the VwProcessStartEvent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessStartEvent.CreatedById))]
		public virtual List<VwProcessStartEvent> CollectionOfVwProcessStartEventByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwProcessStartEvent by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessStartEvent">See more about the VwProcessStartEvent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessStartEvent.ModifiedById))]
		public virtual List<VwProcessStartEvent> CollectionOfVwProcessStartEventByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwRelationship by column ContactAId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRelationship">See more about the VwRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRelationship.ContactAId))]
		public virtual List<VwRelationship> CollectionOfVwRelationshipByContactA { get; set; }

		/// <summary>
		/// Collection of VwRelationship by column ContactBId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRelationship">See more about the VwRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRelationship.ContactBId))]
		public virtual List<VwRelationship> CollectionOfVwRelationshipByContactB { get; set; }

		/// <summary>
		/// Collection of VwRelationship by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRelationship">See more about the VwRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRelationship.CreatedById))]
		public virtual List<VwRelationship> CollectionOfVwRelationshipByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwRelationship by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRelationship">See more about the VwRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRelationship.ModifiedById))]
		public virtual List<VwRelationship> CollectionOfVwRelationshipByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwRemindings by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRemindings">See more about the VwRemindings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRemindings.ContactId))]
		public virtual List<VwRemindings> CollectionOfVwRemindingsByContact { get; set; }

		/// <summary>
		/// Collection of VwRemindings by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRemindings">See more about the VwRemindings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRemindings.CreatedById))]
		public virtual List<VwRemindings> CollectionOfVwRemindingsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwRemindings by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRemindings">See more about the VwRemindings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRemindings.ModifiedById))]
		public virtual List<VwRemindings> CollectionOfVwRemindingsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwRemindingsCount by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRemindingsCount">See more about the VwRemindingsCount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRemindingsCount.ContactId))]
		public virtual List<VwRemindingsCount> CollectionOfVwRemindingsCountByContact { get; set; }

		/// <summary>
		/// Collection of VwSocialSubscription by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSocialSubscription">See more about the VwSocialSubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSocialSubscription.CreatedById))]
		public virtual List<VwSocialSubscription> CollectionOfVwSocialSubscriptionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSocialSubscription by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSocialSubscription">See more about the VwSocialSubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSocialSubscription.ModifiedById))]
		public virtual List<VwSocialSubscription> CollectionOfVwSocialSubscriptionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSocialUnsubscription by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSocialUnsubscription">See more about the VwSocialUnsubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSocialUnsubscription.CreatedById))]
		public virtual List<VwSocialUnsubscription> CollectionOfVwSocialUnsubscriptionByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSocialUnsubscription by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSocialUnsubscription">See more about the VwSocialUnsubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSocialUnsubscription.ModifiedById))]
		public virtual List<VwSocialUnsubscription> CollectionOfVwSocialUnsubscriptionByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSspAdminUnit by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSspAdminUnit">See more about the VwSspAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSspAdminUnit.ContactId))]
		public virtual List<VwSspAdminUnit> CollectionOfVwSspAdminUnitByContact { get; set; }

		/// <summary>
		/// Collection of VwSspAdminUnit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSspAdminUnit">See more about the VwSspAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSspAdminUnit.CreatedById))]
		public virtual List<VwSspAdminUnit> CollectionOfVwSspAdminUnitByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSspAdminUnit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSspAdminUnit">See more about the VwSspAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSspAdminUnit.ModifiedById))]
		public virtual List<VwSspAdminUnit> CollectionOfVwSspAdminUnitByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSSPSysAdminUnit by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit">See more about the VwSSPSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit.ContactId))]
		public virtual List<VwSSPSysAdminUnit> CollectionOfVwSSPSysAdminUnitByContact { get; set; }

		/// <summary>
		/// Collection of VwSSPSysAdminUnit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit">See more about the VwSSPSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit.CreatedById))]
		public virtual List<VwSSPSysAdminUnit> CollectionOfVwSSPSysAdminUnitByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSSPSysAdminUnit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit">See more about the VwSSPSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit.ModifiedById))]
		public virtual List<VwSSPSysAdminUnit> CollectionOfVwSSPSysAdminUnitByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSubProcessInProcess by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess">See more about the VwSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess.CreatedById))]
		public virtual List<VwSubProcessInProcess> CollectionOfVwSubProcessInProcessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSubProcessInProcess by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess">See more about the VwSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess.ModifiedById))]
		public virtual List<VwSubProcessInProcess> CollectionOfVwSubProcessInProcessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.ContactId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByContact { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.CreatedById))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.ModifiedById))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysClientUnitSchema by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchema">See more about the VwSysClientUnitSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchema.CreatedById))]
		public virtual List<VwSysClientUnitSchema> CollectionOfVwSysClientUnitSchemaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysClientUnitSchema by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchema">See more about the VwSysClientUnitSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchema.ModifiedById))]
		public virtual List<VwSysClientUnitSchema> CollectionOfVwSysClientUnitSchemaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysClientUnitSchemaInPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage">See more about the VwSysClientUnitSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage.CreatedById))]
		public virtual List<VwSysClientUnitSchemaInPackage> CollectionOfVwSysClientUnitSchemaInPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysClientUnitSchemaInPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage">See more about the VwSysClientUnitSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage.ModifiedById))]
		public virtual List<VwSysClientUnitSchemaInPackage> CollectionOfVwSysClientUnitSchemaInPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysCspViolation by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysCspViolation">See more about the VwSysCspViolation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysCspViolation.CreatedById))]
		public virtual List<VwSysCspViolation> CollectionOfVwSysCspViolationByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysCspViolation by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysCspViolation">See more about the VwSysCspViolation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysCspViolation.ModifiedById))]
		public virtual List<VwSysCspViolation> CollectionOfVwSysCspViolationByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLib by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLib">See more about the VwSysDcmLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLib.CreatedById))]
		public virtual List<VwSysDcmLib> CollectionOfVwSysDcmLibByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLib by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLib">See more about the VwSysDcmLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLib.ModifiedById))]
		public virtual List<VwSysDcmLib> CollectionOfVwSysDcmLibByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLibFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLibFolder">See more about the VwSysDcmLibFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLibFolder.CreatedById))]
		public virtual List<VwSysDcmLibFolder> CollectionOfVwSysDcmLibFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLibFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLibFolder">See more about the VwSysDcmLibFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLibFolder.ModifiedById))]
		public virtual List<VwSysDcmLibFolder> CollectionOfVwSysDcmLibFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLibInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLibInFolder">See more about the VwSysDcmLibInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLibInFolder.CreatedById))]
		public virtual List<VwSysDcmLibInFolder> CollectionOfVwSysDcmLibInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLibInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLibInFolder">See more about the VwSysDcmLibInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLibInFolder.ModifiedById))]
		public virtual List<VwSysDcmLibInFolder> CollectionOfVwSysDcmLibInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaColumnRight by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaColumnRight">See more about the VwSysEntitySchemaColumnRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaColumnRight.CreatedById))]
		public virtual List<VwSysEntitySchemaColumnRight> CollectionOfVwSysEntitySchemaColumnRightByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaColumnRight by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaColumnRight">See more about the VwSysEntitySchemaColumnRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaColumnRight.ModifiedById))]
		public virtual List<VwSysEntitySchemaColumnRight> CollectionOfVwSysEntitySchemaColumnRightByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage">See more about the VwSysEntitySchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage.CreatedById))]
		public virtual List<VwSysEntitySchemaInPackage> CollectionOfVwSysEntitySchemaInPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage">See more about the VwSysEntitySchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage.ModifiedById))]
		public virtual List<VwSysEntitySchemaInPackage> CollectionOfVwSysEntitySchemaInPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInWorkspace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace">See more about the VwSysEntitySchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace.CreatedById))]
		public virtual List<VwSysEntitySchemaInWorkspace> CollectionOfVwSysEntitySchemaInWorkspaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInWorkspace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace">See more about the VwSysEntitySchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace.ModifiedById))]
		public virtual List<VwSysEntitySchemaInWorkspace> CollectionOfVwSysEntitySchemaInWorkspaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysLookup by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysLookup">See more about the VwSysLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysLookup.CreatedById))]
		public virtual List<VwSysLookup> CollectionOfVwSysLookupByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysLookup by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysLookup">See more about the VwSysLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysLookup.ModifiedById))]
		public virtual List<VwSysLookup> CollectionOfVwSysLookupByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysLookupInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysLookupInFolder">See more about the VwSysLookupInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysLookupInFolder.CreatedById))]
		public virtual List<VwSysLookupInFolder> CollectionOfVwSysLookupInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysLookupInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysLookupInFolder">See more about the VwSysLookupInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysLookupInFolder.ModifiedById))]
		public virtual List<VwSysLookupInFolder> CollectionOfVwSysLookupInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEdit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEdit">See more about the VwSysModuleEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEdit.CreatedById))]
		public virtual List<VwSysModuleEdit> CollectionOfVwSysModuleEditByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEdit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEdit">See more about the VwSysModuleEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEdit.ModifiedById))]
		public virtual List<VwSysModuleEdit> CollectionOfVwSysModuleEditByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEntity">See more about the VwSysModuleEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEntity.CreatedById))]
		public virtual List<VwSysModuleEntity> CollectionOfVwSysModuleEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEntity">See more about the VwSysModuleEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEntity.ModifiedById))]
		public virtual List<VwSysModuleEntity> CollectionOfVwSysModuleEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEntityForEdit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEntityForEdit">See more about the VwSysModuleEntityForEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEntityForEdit.CreatedById))]
		public virtual List<VwSysModuleEntityForEdit> CollectionOfVwSysModuleEntityForEditByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEntityForEdit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEntityForEdit">See more about the VwSysModuleEntityForEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEntityForEdit.ModifiedById))]
		public virtual List<VwSysModuleEntityForEdit> CollectionOfVwSysModuleEntityForEditByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysModuleSchemaEdit by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleSchemaEdit">See more about the VwSysModuleSchemaEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleSchemaEdit.CreatedById))]
		public virtual List<VwSysModuleSchemaEdit> CollectionOfVwSysModuleSchemaEditByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysModuleSchemaEdit by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleSchemaEdit">See more about the VwSysModuleSchemaEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleSchemaEdit.ModifiedById))]
		public virtual List<VwSysModuleSchemaEdit> CollectionOfVwSysModuleSchemaEditByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysPackages by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysPackages">See more about the VwSysPackages model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysPackages.CreatedById))]
		public virtual List<VwSysPackages> CollectionOfVwSysPackagesByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysPackages by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysPackages">See more about the VwSysPackages model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysPackages.ModifiedById))]
		public virtual List<VwSysPackages> CollectionOfVwSysPackagesByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysPageSchemaInWorkspace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace">See more about the VwSysPageSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace.CreatedById))]
		public virtual List<VwSysPageSchemaInWorkspace> CollectionOfVwSysPageSchemaInWorkspaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysPageSchemaInWorkspace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace">See more about the VwSysPageSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace.ModifiedById))]
		public virtual List<VwSysPageSchemaInWorkspace> CollectionOfVwSysPageSchemaInWorkspaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcess by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcess">See more about the VwSysProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcess.CreatedById))]
		public virtual List<VwSysProcess> CollectionOfVwSysProcessByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcess by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcess">See more about the VwSysProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcess.ModifiedById))]
		public virtual List<VwSysProcess> CollectionOfVwSysProcessByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessElementLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessElementLog">See more about the VwSysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessElementLog.CreatedById))]
		public virtual List<VwSysProcessElementLog> CollectionOfVwSysProcessElementLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessElementLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessElementLog">See more about the VwSysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessElementLog.ModifiedById))]
		public virtual List<VwSysProcessElementLog> CollectionOfVwSysProcessElementLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessElementLog by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessElementLog">See more about the VwSysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessElementLog.OwnerId))]
		public virtual List<VwSysProcessElementLog> CollectionOfVwSysProcessElementLogByOwner { get; set; }

		/// <summary>
		/// Collection of VwSysProcessEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessEntity">See more about the VwSysProcessEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessEntity.CreatedById))]
		public virtual List<VwSysProcessEntity> CollectionOfVwSysProcessEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessEntity">See more about the VwSysProcessEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessEntity.ModifiedById))]
		public virtual List<VwSysProcessEntity> CollectionOfVwSysProcessEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFile by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFile">See more about the VwSysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFile.CreatedById))]
		public virtual List<VwSysProcessFile> CollectionOfVwSysProcessFileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFile by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFile">See more about the VwSysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFile.LockedById))]
		public virtual List<VwSysProcessFile> CollectionOfVwSysProcessFileByLockedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFile by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFile">See more about the VwSysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFile.ModifiedById))]
		public virtual List<VwSysProcessFile> CollectionOfVwSysProcessFileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFolder">See more about the VwSysProcessFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFolder.CreatedById))]
		public virtual List<VwSysProcessFolder> CollectionOfVwSysProcessFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFolder">See more about the VwSysProcessFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFolder.ModifiedById))]
		public virtual List<VwSysProcessFolder> CollectionOfVwSysProcessFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessInFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessInFolder">See more about the VwSysProcessInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessInFolder.CreatedById))]
		public virtual List<VwSysProcessInFolder> CollectionOfVwSysProcessInFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessInFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessInFolder">See more about the VwSysProcessInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessInFolder.ModifiedById))]
		public virtual List<VwSysProcessInFolder> CollectionOfVwSysProcessInFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessLog">See more about the VwSysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessLog.CreatedById))]
		public virtual List<VwSysProcessLog> CollectionOfVwSysProcessLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessLog">See more about the VwSysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessLog.ModifiedById))]
		public virtual List<VwSysProcessLog> CollectionOfVwSysProcessLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessLog by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessLog">See more about the VwSysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessLog.OwnerId))]
		public virtual List<VwSysProcessLog> CollectionOfVwSysProcessLogByOwner { get; set; }

		/// <summary>
		/// Collection of VwSysProcessMILog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessMILog">See more about the VwSysProcessMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessMILog.CreatedById))]
		public virtual List<VwSysProcessMILog> CollectionOfVwSysProcessMILogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessMILog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessMILog">See more about the VwSysProcessMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessMILog.ModifiedById))]
		public virtual List<VwSysProcessMILog> CollectionOfVwSysProcessMILogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysProcessMILog by column OwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessMILog">See more about the VwSysProcessMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessMILog.OwnerId))]
		public virtual List<VwSysProcessMILog> CollectionOfVwSysProcessMILogByOwner { get; set; }

		/// <summary>
		/// Collection of VwSysRole by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysRole">See more about the VwSysRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysRole.CreatedById))]
		public virtual List<VwSysRole> CollectionOfVwSysRoleByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysRole by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysRole">See more about the VwSysRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysRole.ModifiedById))]
		public virtual List<VwSysRole> CollectionOfVwSysRoleByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaDataInPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaDataInPackage">See more about the VwSysSchemaDataInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaDataInPackage.CreatedById))]
		public virtual List<VwSysSchemaDataInPackage> CollectionOfVwSysSchemaDataInPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaDataInPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaDataInPackage">See more about the VwSysSchemaDataInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaDataInPackage.ModifiedById))]
		public virtual List<VwSysSchemaDataInPackage> CollectionOfVwSysSchemaDataInPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInfo by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo">See more about the VwSysSchemaInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo.CreatedById))]
		public virtual List<VwSysSchemaInfo> CollectionOfVwSysSchemaInfoByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInfo by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo">See more about the VwSysSchemaInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo.ModifiedById))]
		public virtual List<VwSysSchemaInfo> CollectionOfVwSysSchemaInfoByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage">See more about the VwSysSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage.CreatedById))]
		public virtual List<VwSysSchemaInPackage> CollectionOfVwSysSchemaInPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage">See more about the VwSysSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage.ModifiedById))]
		public virtual List<VwSysSchemaInPackage> CollectionOfVwSysSchemaInPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInWorkspace by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace">See more about the VwSysSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace.CreatedById))]
		public virtual List<VwSysSchemaInWorkspace> CollectionOfVwSysSchemaInWorkspaceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInWorkspace by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace">See more about the VwSysSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace.ModifiedById))]
		public virtual List<VwSysSchemaInWorkspace> CollectionOfVwSysSchemaInWorkspaceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSqlScriptInPackage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSqlScriptInPackage">See more about the VwSysSqlScriptInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSqlScriptInPackage.CreatedById))]
		public virtual List<VwSysSqlScriptInPackage> CollectionOfVwSysSqlScriptInPackageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSqlScriptInPackage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSqlScriptInPackage">See more about the VwSysSqlScriptInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSqlScriptInPackage.ModifiedById))]
		public virtual List<VwSysSqlScriptInPackage> CollectionOfVwSysSqlScriptInPackageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSSPEntitySchemaAccessList by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSSPEntitySchemaAccessList">See more about the VwSysSSPEntitySchemaAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSSPEntitySchemaAccessList.CreatedById))]
		public virtual List<VwSysSSPEntitySchemaAccessList> CollectionOfVwSysSSPEntitySchemaAccessListByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysSSPEntitySchemaAccessList by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSSPEntitySchemaAccessList">See more about the VwSysSSPEntitySchemaAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSSPEntitySchemaAccessList.ModifiedById))]
		public virtual List<VwSysSSPEntitySchemaAccessList> CollectionOfVwSysSSPEntitySchemaAccessListByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSystemUsers by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSystemUsers">See more about the VwSystemUsers model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSystemUsers.ContactId))]
		public virtual List<VwSystemUsers> CollectionOfVwSystemUsersByContact { get; set; }

		/// <summary>
		/// Collection of VwSystemUsers by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSystemUsers">See more about the VwSystemUsers model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSystemUsers.CreatedById))]
		public virtual List<VwSystemUsers> CollectionOfVwSystemUsersByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSystemUsers by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSystemUsers">See more about the VwSystemUsers model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSystemUsers.ModifiedById))]
		public virtual List<VwSystemUsers> CollectionOfVwSystemUsersByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwSysUser by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysUser">See more about the VwSysUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysUser.CreatedById))]
		public virtual List<VwSysUser> CollectionOfVwSysUserByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwSysUser by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysUser">See more about the VwSysUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysUser.ModifiedById))]
		public virtual List<VwSysUser> CollectionOfVwSysUserByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwTechnicalUser by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwTechnicalUser">See more about the VwTechnicalUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwTechnicalUser.ContactId))]
		public virtual List<VwTechnicalUser> CollectionOfVwTechnicalUserByContact { get; set; }

		/// <summary>
		/// Collection of VwTechnicalUser by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwTechnicalUser">See more about the VwTechnicalUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwTechnicalUser.CreatedById))]
		public virtual List<VwTechnicalUser> CollectionOfVwTechnicalUserByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwTechnicalUser by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwTechnicalUser">See more about the VwTechnicalUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwTechnicalUser.ModifiedById))]
		public virtual List<VwTechnicalUser> CollectionOfVwTechnicalUserByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwVisa by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwVisa">See more about the VwVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwVisa.CreatedById))]
		public virtual List<VwVisa> CollectionOfVwVisaByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwVisa by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwVisa">See more about the VwVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwVisa.ModifiedById))]
		public virtual List<VwVisa> CollectionOfVwVisaByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwVisa by column SetById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwVisa">See more about the VwVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwVisa.SetById))]
		public virtual List<VwVisa> CollectionOfVwVisaBySetBy { get; set; }

		/// <summary>
		/// Collection of VwWebServiceV2 by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwWebServiceV2">See more about the VwWebServiceV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwWebServiceV2.CreatedById))]
		public virtual List<VwWebServiceV2> CollectionOfVwWebServiceV2ByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwWebServiceV2 by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwWebServiceV2">See more about the VwWebServiceV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwWebServiceV2.ModifiedById))]
		public virtual List<VwWebServiceV2> CollectionOfVwWebServiceV2ByModifiedBy { get; set; }

		/// <summary>
		/// Collection of VwWorkspaceObjects by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwWorkspaceObjects">See more about the VwWorkspaceObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwWorkspaceObjects.CreatedById))]
		public virtual List<VwWorkspaceObjects> CollectionOfVwWorkspaceObjectsByCreatedBy { get; set; }

		/// <summary>
		/// Collection of VwWorkspaceObjects by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwWorkspaceObjects">See more about the VwWorkspaceObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwWorkspaceObjects.ModifiedById))]
		public virtual List<VwWorkspaceObjects> CollectionOfVwWorkspaceObjectsByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WeakPassword by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WeakPassword">See more about the WeakPassword model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WeakPassword.CreatedById))]
		public virtual List<WeakPassword> CollectionOfWeakPasswordByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WeakPassword by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WeakPassword">See more about the WeakPassword model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WeakPassword.ModifiedById))]
		public virtual List<WeakPassword> CollectionOfWeakPasswordByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebFormContactIdentifier by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormContactIdentifier">See more about the WebFormContactIdentifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormContactIdentifier.CreatedById))]
		public virtual List<WebFormContactIdentifier> CollectionOfWebFormContactIdentifierByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebFormContactIdentifier by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormContactIdentifier">See more about the WebFormContactIdentifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormContactIdentifier.ModifiedById))]
		public virtual List<WebFormContactIdentifier> CollectionOfWebFormContactIdentifierByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebFormData by column ContactId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormData">See more about the WebFormData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormData.ContactId))]
		public virtual List<WebFormData> CollectionOfWebFormDataByContact { get; set; }

		/// <summary>
		/// Collection of WebFormData by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormData">See more about the WebFormData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormData.CreatedById))]
		public virtual List<WebFormData> CollectionOfWebFormDataByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebFormData by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormData">See more about the WebFormData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormData.ModifiedById))]
		public virtual List<WebFormData> CollectionOfWebFormDataByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebFormProcessHandlers by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormProcessHandlers">See more about the WebFormProcessHandlers model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormProcessHandlers.CreatedById))]
		public virtual List<WebFormProcessHandlers> CollectionOfWebFormProcessHandlersByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebFormProcessHandlers by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormProcessHandlers">See more about the WebFormProcessHandlers model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormProcessHandlers.ModifiedById))]
		public virtual List<WebFormProcessHandlers> CollectionOfWebFormProcessHandlersByModifiedBy { get; set; }

		/// <summary>
		/// Collection of Webhook by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Webhook">See more about the Webhook model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Webhook.CreatedById))]
		public virtual List<Webhook> CollectionOfWebhookByCreatedBy { get; set; }

		/// <summary>
		/// Collection of Webhook by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Webhook">See more about the Webhook model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Webhook.ModifiedById))]
		public virtual List<Webhook> CollectionOfWebhookByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebhookEntity by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebhookEntity">See more about the WebhookEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebhookEntity.CreatedById))]
		public virtual List<WebhookEntity> CollectionOfWebhookEntityByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebhookEntity by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebhookEntity">See more about the WebhookEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebhookEntity.ModifiedById))]
		public virtual List<WebhookEntity> CollectionOfWebhookEntityByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebhookLog by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebhookLog">See more about the WebhookLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebhookLog.CreatedById))]
		public virtual List<WebhookLog> CollectionOfWebhookLogByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebhookLog by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebhookLog">See more about the WebhookLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebhookLog.ModifiedById))]
		public virtual List<WebhookLog> CollectionOfWebhookLogByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebhookStatus by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebhookStatus">See more about the WebhookStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebhookStatus.CreatedById))]
		public virtual List<WebhookStatus> CollectionOfWebhookStatusByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebhookStatus by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebhookStatus">See more about the WebhookStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebhookStatus.ModifiedById))]
		public virtual List<WebhookStatus> CollectionOfWebhookStatusByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebPage by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebPage">See more about the WebPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebPage.CreatedById))]
		public virtual List<WebPage> CollectionOfWebPageByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebPage by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebPage">See more about the WebPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebPage.ModifiedById))]
		public virtual List<WebPage> CollectionOfWebPageByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebService by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebService">See more about the WebService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebService.CreatedById))]
		public virtual List<WebService> CollectionOfWebServiceByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebService by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebService">See more about the WebService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebService.ModifiedById))]
		public virtual List<WebService> CollectionOfWebServiceByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceRequestBuilder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceRequestBuilder">See more about the WebServiceRequestBuilder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceRequestBuilder.CreatedById))]
		public virtual List<WebServiceRequestBuilder> CollectionOfWebServiceRequestBuilderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceRequestBuilder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceRequestBuilder">See more about the WebServiceRequestBuilder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceRequestBuilder.ModifiedById))]
		public virtual List<WebServiceRequestBuilder> CollectionOfWebServiceRequestBuilderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceURL by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceURL">See more about the WebServiceURL model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceURL.CreatedById))]
		public virtual List<WebServiceURL> CollectionOfWebServiceURLByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceURL by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceURL">See more about the WebServiceURL model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceURL.ModifiedById))]
		public virtual List<WebServiceURL> CollectionOfWebServiceURLByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2File by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2File">See more about the WebServiceV2File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2File.CreatedById))]
		public virtual List<WebServiceV2File> CollectionOfWebServiceV2FileByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2File by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2File">See more about the WebServiceV2File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2File.LockedById))]
		public virtual List<WebServiceV2File> CollectionOfWebServiceV2FileByLockedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2File by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2File">See more about the WebServiceV2File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2File.ModifiedById))]
		public virtual List<WebServiceV2File> CollectionOfWebServiceV2FileByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2Folder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2Folder">See more about the WebServiceV2Folder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2Folder.CreatedById))]
		public virtual List<WebServiceV2Folder> CollectionOfWebServiceV2FolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2Folder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2Folder">See more about the WebServiceV2Folder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2Folder.ModifiedById))]
		public virtual List<WebServiceV2Folder> CollectionOfWebServiceV2FolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2InFolder by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2InFolder">See more about the WebServiceV2InFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2InFolder.CreatedById))]
		public virtual List<WebServiceV2InFolder> CollectionOfWebServiceV2InFolderByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2InFolder by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2InFolder">See more about the WebServiceV2InFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2InFolder.ModifiedById))]
		public virtual List<WebServiceV2InFolder> CollectionOfWebServiceV2InFolderByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2InTag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2InTag">See more about the WebServiceV2InTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2InTag.CreatedById))]
		public virtual List<WebServiceV2InTag> CollectionOfWebServiceV2InTagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2InTag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2InTag">See more about the WebServiceV2InTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2InTag.ModifiedById))]
		public virtual List<WebServiceV2InTag> CollectionOfWebServiceV2InTagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2Tag by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2Tag">See more about the WebServiceV2Tag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2Tag.CreatedById))]
		public virtual List<WebServiceV2Tag> CollectionOfWebServiceV2TagByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WebServiceV2Tag by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2Tag">See more about the WebServiceV2Tag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2Tag.ModifiedById))]
		public virtual List<WebServiceV2Tag> CollectionOfWebServiceV2TagByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WeekFirstDay by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WeekFirstDay">See more about the WeekFirstDay model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WeekFirstDay.CreatedById))]
		public virtual List<WeekFirstDay> CollectionOfWeekFirstDayByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WeekFirstDay by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WeekFirstDay">See more about the WeekFirstDay model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WeekFirstDay.ModifiedById))]
		public virtual List<WeekFirstDay> CollectionOfWeekFirstDayByModifiedBy { get; set; }

		/// <summary>
		/// Collection of WorkingTimeInterval by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WorkingTimeInterval">See more about the WorkingTimeInterval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WorkingTimeInterval.CreatedById))]
		public virtual List<WorkingTimeInterval> CollectionOfWorkingTimeIntervalByCreatedBy { get; set; }

		/// <summary>
		/// Collection of WorkingTimeInterval by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WorkingTimeInterval">See more about the WorkingTimeInterval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WorkingTimeInterval.ModifiedById))]
		public virtual List<WorkingTimeInterval> CollectionOfWorkingTimeIntervalByModifiedBy { get; set; }

		/// <summary>
		/// Collection of XssProtectionMode by column CreatedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.XssProtectionMode">See more about the XssProtectionMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.XssProtectionMode.CreatedById))]
		public virtual List<XssProtectionMode> CollectionOfXssProtectionModeByCreatedBy { get; set; }

		/// <summary>
		/// Collection of XssProtectionMode by column ModifiedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.XssProtectionMode">See more about the XssProtectionMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.XssProtectionMode.ModifiedById))]
		public virtual List<XssProtectionMode> CollectionOfXssProtectionModeByModifiedBy { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
