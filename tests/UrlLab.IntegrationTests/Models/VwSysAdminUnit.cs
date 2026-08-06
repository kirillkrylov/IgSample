#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysAdminUnit")]
	public class VwSysAdminUnit: BaseModel {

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

		[SchemaProperty("SysAdminUnitType")]
		public Guid SysAdminUnitTypeId { get; set; }

		[LookupProperty("SysAdminUnitType")]
		public virtual SysAdminUnitType SysAdminUnitType { get; set; }

		[SchemaProperty("ParentRole")]
		public Guid ParentRoleId { get; set; }

		[LookupProperty("ParentRole")]
		public virtual VwSysAdminUnit ParentRole { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		[SchemaProperty("IsDirectoryEntry")]
		public bool IsDirectoryEntry { get; set; }

		[SchemaProperty("TimeZone")]
		public Guid TimeZoneId { get; set; }

		[LookupProperty("TimeZone")]
		public virtual TimeZone TimeZone { get; set; }

		[SchemaProperty("UserPassword")]
		public String UserPassword { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("LoggedIn")]
		public bool LoggedIn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LDAPEntry")]
		public string LDAPEntry { get; set; }

		[SchemaProperty("SynchronizeWithLDAP")]
		public bool SynchronizeWithLDAP { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LDAPEntryId")]
		public string LDAPEntryId { get; set; }

		[SchemaProperty("LDAPEntryDN")]
		public string LDAPEntryDN { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysCulture")]
		public Guid SysCultureId { get; set; }

		[LookupProperty("SysCulture")]
		public virtual SysCulture SysCulture { get; set; }

		[SchemaProperty("PasswordExpireDate")]
		public DateTime PasswordExpireDate { get; set; }

		[SchemaProperty("HomePage")]
		public Guid HomePageId { get; set; }

		[LookupProperty("HomePage")]
		public virtual SysModule HomePage { get; set; }

		[SchemaProperty("ConnectionType")]
		public int ConnectionType { get; set; }

		[SchemaProperty("ForceChangePassword")]
		public bool ForceChangePassword { get; set; }

		[SchemaProperty("LDAPElement")]
		public Guid LDAPElementId { get; set; }

		[LookupProperty("LDAPElement")]
		public virtual LDAPElement LDAPElement { get; set; }

		[SchemaProperty("UserConnectionType")]
		public Guid UserConnectionTypeId { get; set; }

		[LookupProperty("UserConnectionType")]
		public virtual ConnectionType UserConnectionType { get; set; }

		[SchemaProperty("DateTimeFormat")]
		public Guid DateTimeFormatId { get; set; }

		[LookupProperty("DateTimeFormat")]
		public virtual SysLanguage DateTimeFormat { get; set; }

		[SchemaProperty("SysAdminUnit")]
		public Guid SysAdminUnitId { get; set; }

		[LookupProperty("SysAdminUnit")]
		public virtual SysAdminUnit SysAdminUnit { get; set; }

		[SchemaProperty("SessionTimeout")]
		public int SessionTimeout { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Email")]
		public string Email { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[Phone(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("Phone")]
		public string Phone { get; set; }

		[SchemaProperty("WeekFirstDay")]
		public Guid WeekFirstDayId { get; set; }

		[LookupProperty("WeekFirstDay")]
		public virtual WeekFirstDay WeekFirstDay { get; set; }

		[SchemaProperty("MobileHomePage")]
		public Guid MobileHomePageId { get; set; }

		[LookupProperty("MobileHomePage")]
		public virtual SysSchema MobileHomePage { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysAdminUnitGrantedRight by column GranteeSysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitGrantedRight">See more about the SysAdminUnitGrantedRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitGrantedRight.GranteeSysAdminUnitId))]
		public virtual List<SysAdminUnitGrantedRight> CollectionOfSysAdminUnitGrantedRightByGranteeSysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitGrantedRight by column GrantorSysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitGrantedRight">See more about the SysAdminUnitGrantedRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitGrantedRight.GrantorSysAdminUnitId))]
		public virtual List<SysAdminUnitGrantedRight> CollectionOfSysAdminUnitGrantedRightByGrantorSysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecordDefRight by column AuthorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight">See more about the SysEntitySchemaRecordDefRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight.AuthorId))]
		public virtual List<SysEntitySchemaRecordDefRight> CollectionOfSysEntitySchemaRecordDefRightByAuthor { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecordDefRight by column GranteeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight">See more about the SysEntitySchemaRecordDefRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight.GranteeId))]
		public virtual List<SysEntitySchemaRecordDefRight> CollectionOfSysEntitySchemaRecordDefRightByGrantee { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column ParentRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.ParentRoleId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByParentRole { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaColumnRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaColumnRight">See more about the VwSysEntitySchemaColumnRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaColumnRight.SysAdminUnitId))]
		public virtual List<VwSysEntitySchemaColumnRight> CollectionOfVwSysEntitySchemaColumnRightBySysAdminUnit { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
