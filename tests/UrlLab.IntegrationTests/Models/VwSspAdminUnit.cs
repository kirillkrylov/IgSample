#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSspAdminUnit")]
	public class VwSspAdminUnit: BaseModel {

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("ParentRole")]
		public Guid ParentRoleId { get; set; }

		[LookupProperty("ParentRole")]
		public virtual VwSspAdminUnit ParentRole { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("SysCulture")]
		public Guid SysCultureId { get; set; }

		[LookupProperty("SysCulture")]
		public virtual SysCulture SysCulture { get; set; }

		[SchemaProperty("ConnectionType")]
		public int ConnectionType { get; set; }

		[SchemaProperty("PortalAccount")]
		public Guid PortalAccountId { get; set; }

		[LookupProperty("PortalAccount")]
		public virtual Account PortalAccount { get; set; }

		[SchemaProperty("SysAdminUnitType")]
		public Guid SysAdminUnitTypeId { get; set; }

		[LookupProperty("SysAdminUnitType")]
		public virtual SysAdminUnitType SysAdminUnitType { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LicenseName")]
		public string LicenseName { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of VwSspAdminUnit by column ParentRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSspAdminUnit">See more about the VwSspAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSspAdminUnit.ParentRoleId))]
		public virtual List<VwSspAdminUnit> CollectionOfVwSspAdminUnitByParentRole { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
