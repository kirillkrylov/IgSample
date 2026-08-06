#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Account")]
	public class Account: BaseModel {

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

		[SchemaProperty("Ownership")]
		public Guid OwnershipId { get; set; }

		[LookupProperty("Ownership")]
		public virtual AccountOwnership Ownership { get; set; }

		[SchemaProperty("PrimaryContact")]
		public Guid PrimaryContactId { get; set; }

		[LookupProperty("PrimaryContact")]
		public virtual Contact PrimaryContact { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual Account Parent { get; set; }

		[SchemaProperty("Industry")]
		public Guid IndustryId { get; set; }

		[LookupProperty("Industry")]
		public virtual AccountIndustry Industry { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual AccountType Type { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Phone")]
		public string Phone { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AdditionalPhone")]
		public string AdditionalPhone { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Fax")]
		public string Fax { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Web")]
		public string Web { get; set; }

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

		[SchemaProperty("AccountCategory")]
		public Guid AccountCategoryId { get; set; }

		[LookupProperty("AccountCategory")]
		public virtual AccountCategory AccountCategory { get; set; }

		[SchemaProperty("EmployeesNumber")]
		public Guid EmployeesNumberId { get; set; }

		[LookupProperty("EmployeesNumber")]
		public virtual AccountEmployeesNumber EmployeesNumber { get; set; }

		[SchemaProperty("AnnualRevenue")]
		public Guid AnnualRevenueId { get; set; }

		[LookupProperty("AnnualRevenue")]
		public virtual AccountAnnualRevenue AnnualRevenue { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[SchemaProperty("Logo")]
		public string Logo { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AlternativeName")]
		public string AlternativeName { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("GPSN")]
		public string GPSN { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("GPSE")]
		public string GPSE { get; set; }

		[SchemaProperty("Completeness")]
		public int Completeness { get; set; }

		[SchemaProperty("AccountLogo")]
		public string AccountLogoId { get; set; }

		[LookupProperty("AccountLogo")]
		public virtual SysImage AccountLogo { get; set; }

		[SchemaProperty("AUM")]
		public string AUM { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountAddress by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAddress">See more about the AccountAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAddress.AccountId))]
		public virtual List<AccountAddress> CollectionOfAccountAddressByAccount { get; set; }

		/// <summary>
		/// Collection of AccountAlternativeName by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAlternativeName">See more about the AccountAlternativeName model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAlternativeName.AccountId))]
		public virtual List<AccountAlternativeName> CollectionOfAccountAlternativeNameByAccount { get; set; }

		/// <summary>
		/// Collection of AccountAnniversary by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAnniversary">See more about the AccountAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAnniversary.AccountId))]
		public virtual List<AccountAnniversary> CollectionOfAccountAnniversaryByAccount { get; set; }

		/// <summary>
		/// Collection of AccountBillingInfo by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountBillingInfo">See more about the AccountBillingInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountBillingInfo.AccountId))]
		public virtual List<AccountBillingInfo> CollectionOfAccountBillingInfoByAccount { get; set; }

		/// <summary>
		/// Collection of Account by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.ParentId))]
		public virtual List<Account> CollectionOfAccountByParent { get; set; }

		/// <summary>
		/// Collection of AccountCommunication by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountCommunication">See more about the AccountCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountCommunication.AccountId))]
		public virtual List<AccountCommunication> CollectionOfAccountCommunicationByAccount { get; set; }

		/// <summary>
		/// Collection of AccountDuplicate by column Entity1Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountDuplicate">See more about the AccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountDuplicate.Entity1Id))]
		public virtual List<AccountDuplicate> CollectionOfAccountDuplicateByEntity1 { get; set; }

		/// <summary>
		/// Collection of AccountDuplicate by column Entity2Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountDuplicate">See more about the AccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountDuplicate.Entity2Id))]
		public virtual List<AccountDuplicate> CollectionOfAccountDuplicateByEntity2 { get; set; }

		/// <summary>
		/// Collection of AccountEnrichedData by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountEnrichedData">See more about the AccountEnrichedData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountEnrichedData.AccountId))]
		public virtual List<AccountEnrichedData> CollectionOfAccountEnrichedDataByAccount { get; set; }

		/// <summary>
		/// Collection of AccountFile by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFile">See more about the AccountFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFile.AccountId))]
		public virtual List<AccountFile> CollectionOfAccountFileByAccount { get; set; }

		/// <summary>
		/// Collection of AccountInFolder by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountInFolder">See more about the AccountInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountInFolder.AccountId))]
		public virtual List<AccountInFolder> CollectionOfAccountInFolderByAccount { get; set; }

		/// <summary>
		/// Collection of AccountInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountInTag">See more about the AccountInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountInTag.EntityId))]
		public virtual List<AccountInTag> CollectionOfAccountInTagByEntity { get; set; }

		/// <summary>
		/// Collection of AccountOrganizationChart by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountOrganizationChart">See more about the AccountOrganizationChart model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountOrganizationChart.AccountId))]
		public virtual List<AccountOrganizationChart> CollectionOfAccountOrganizationChartByAccount { get; set; }

		/// <summary>
		/// Collection of Activity by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.AccountId))]
		public virtual List<Activity> CollectionOfActivityByAccount { get; set; }

		/// <summary>
		/// Collection of Call by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Call">See more about the Call model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Call.AccountId))]
		public virtual List<Call> CollectionOfCallByAccount { get; set; }

		/// <summary>
		/// Collection of CompetitorProduct by column CompetitorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CompetitorProduct">See more about the CompetitorProduct model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CompetitorProduct.CompetitorId))]
		public virtual List<CompetitorProduct> CollectionOfCompetitorProductByCompetitor { get; set; }

		/// <summary>
		/// Collection of Contact by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.AccountId))]
		public virtual List<Contact> CollectionOfContactByAccount { get; set; }

		/// <summary>
		/// Collection of ContactCareer by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCareer">See more about the ContactCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCareer.AccountId))]
		public virtual List<ContactCareer> CollectionOfContactCareerByAccount { get; set; }

		/// <summary>
		/// Collection of CTISearchResult by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CTISearchResult">See more about the CTISearchResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CTISearchResult.AccountId))]
		public virtual List<CTISearchResult> CollectionOfCTISearchResultByAccount { get; set; }

		/// <summary>
		/// Collection of EmailFolderColumnValuesSetting by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting">See more about the EmailFolderColumnValuesSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting.AccountId))]
		public virtual List<EmailFolderColumnValuesSetting> CollectionOfEmailFolderColumnValuesSettingByAccount { get; set; }

		/// <summary>
		/// Collection of Employee by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Employee">See more about the Employee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Employee.AccountId))]
		public virtual List<Employee> CollectionOfEmployeeByAccount { get; set; }

		/// <summary>
		/// Collection of EmployeeCareer by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeCareer">See more about the EmployeeCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeCareer.AccountId))]
		public virtual List<EmployeeCareer> CollectionOfEmployeeCareerByAccount { get; set; }

		/// <summary>
		/// Collection of EnrchFoundAccount by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchFoundAccount">See more about the EnrchFoundAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchFoundAccount.AccountId))]
		public virtual List<EnrchFoundAccount> CollectionOfEnrchFoundAccountByAccount { get; set; }

		/// <summary>
		/// Collection of QuickDialUserSettings by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickDialUserSettings">See more about the QuickDialUserSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickDialUserSettings.AccountId))]
		public virtual List<QuickDialUserSettings> CollectionOfQuickDialUserSettingsByAccount { get; set; }

		/// <summary>
		/// Collection of Relationship by column AccountAId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Relationship">See more about the Relationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Relationship.AccountAId))]
		public virtual List<Relationship> CollectionOfRelationshipByAccountA { get; set; }

		/// <summary>
		/// Collection of Relationship by column AccountBId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Relationship">See more about the Relationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Relationship.AccountBId))]
		public virtual List<Relationship> CollectionOfRelationshipByAccountB { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.AccountId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByAccount { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column PortalAccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.PortalAccountId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByPortalAccount { get; set; }

		/// <summary>
		/// Collection of VwAccountDuplicate by column Entity1Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountDuplicate">See more about the VwAccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountDuplicate.Entity1Id))]
		public virtual List<VwAccountDuplicate> CollectionOfVwAccountDuplicateByEntity1 { get; set; }

		/// <summary>
		/// Collection of VwAccountDuplicate by column Entity2Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountDuplicate">See more about the VwAccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountDuplicate.Entity2Id))]
		public virtual List<VwAccountDuplicate> CollectionOfVwAccountDuplicateByEntity2 { get; set; }

		/// <summary>
		/// Collection of VwAccountModuleHistory by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountModuleHistory">See more about the VwAccountModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountModuleHistory.AccountId))]
		public virtual List<VwAccountModuleHistory> CollectionOfVwAccountModuleHistoryByAccount { get; set; }

		/// <summary>
		/// Collection of VwAccountRelationship by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountRelationship">See more about the VwAccountRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountRelationship.AccountId))]
		public virtual List<VwAccountRelationship> CollectionOfVwAccountRelationshipByAccount { get; set; }

		/// <summary>
		/// Collection of VwAccountRelationship by column RelatedAccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountRelationship">See more about the VwAccountRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountRelationship.RelatedAccountId))]
		public virtual List<VwAccountRelationship> CollectionOfVwAccountRelationshipByRelatedAccount { get; set; }

		/// <summary>
		/// Collection of VwAnniversary by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAnniversary">See more about the VwAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAnniversary.AccountId))]
		public virtual List<VwAnniversary> CollectionOfVwAnniversaryByAccount { get; set; }

		/// <summary>
		/// Collection of VwContactRelationship by column RelatedAccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactRelationship">See more about the VwContactRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactRelationship.RelatedAccountId))]
		public virtual List<VwContactRelationship> CollectionOfVwContactRelationshipByRelatedAccount { get; set; }

		/// <summary>
		/// Collection of VwModuleHistory by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwModuleHistory">See more about the VwModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwModuleHistory.AccountId))]
		public virtual List<VwModuleHistory> CollectionOfVwModuleHistoryByAccount { get; set; }

		/// <summary>
		/// Collection of VwRelationship by column AccountAId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRelationship">See more about the VwRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRelationship.AccountAId))]
		public virtual List<VwRelationship> CollectionOfVwRelationshipByAccountA { get; set; }

		/// <summary>
		/// Collection of VwRelationship by column AccountBId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRelationship">See more about the VwRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRelationship.AccountBId))]
		public virtual List<VwRelationship> CollectionOfVwRelationshipByAccountB { get; set; }

		/// <summary>
		/// Collection of VwSspAdminUnit by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSspAdminUnit">See more about the VwSspAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSspAdminUnit.AccountId))]
		public virtual List<VwSspAdminUnit> CollectionOfVwSspAdminUnitByAccount { get; set; }

		/// <summary>
		/// Collection of VwSspAdminUnit by column PortalAccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSspAdminUnit">See more about the VwSspAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSspAdminUnit.PortalAccountId))]
		public virtual List<VwSspAdminUnit> CollectionOfVwSspAdminUnitByPortalAccount { get; set; }

		/// <summary>
		/// Collection of VwSSPSysAdminUnit by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit">See more about the VwSSPSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit.AccountId))]
		public virtual List<VwSSPSysAdminUnit> CollectionOfVwSSPSysAdminUnitByAccount { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column AccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.AccountId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByAccount { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
