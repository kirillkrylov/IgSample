#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSSPSysAdminUnit")]
	public class VwSSPSysAdminUnit: BaseModel {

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysAdminUnitTypeValue")]
		public int SysAdminUnitTypeValue { get; set; }

		[SchemaProperty("ParentRole")]
		public Guid ParentRoleId { get; set; }

		[LookupProperty("ParentRole")]
		public virtual VwSSPSysAdminUnit ParentRole { get; set; }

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("TimeZoneId")]
		public string TimeZoneId { get; set; }

		[SchemaProperty("UserPassword")]
		public String UserPassword { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("SynchronizeWithLDAP")]
		public bool SynchronizeWithLDAP { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LDAPEntry")]
		public string LDAPEntry { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LDAPEntryId")]
		public string LDAPEntryId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LDAPEntryDN")]
		public string LDAPEntryDN { get; set; }

		[SchemaProperty("LoggedIn")]
		public bool LoggedIn { get; set; }

		[SchemaProperty("SysCulture")]
		public Guid SysCultureId { get; set; }

		[LookupProperty("SysCulture")]
		public virtual SysCulture SysCulture { get; set; }

		[SchemaProperty("LoginAttemptCount")]
		public int LoginAttemptCount { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SourceControlLogin")]
		public string SourceControlLogin { get; set; }

		[SchemaProperty("SourceControlPassword")]
		public String SourceControlPassword { get; set; }

		[SchemaProperty("PasswordExpireDate")]
		public DateTime PasswordExpireDate { get; set; }

		[SchemaProperty("HomePage")]
		public Guid HomePageId { get; set; }

		[LookupProperty("HomePage")]
		public virtual SysModule HomePage { get; set; }

		[SchemaProperty("ConnectionType")]
		public int ConnectionType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of VwSSPSysAdminUnit by column ParentRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit">See more about the VwSSPSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit.ParentRoleId))]
		public virtual List<VwSSPSysAdminUnit> CollectionOfVwSSPSysAdminUnitByParentRole { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
