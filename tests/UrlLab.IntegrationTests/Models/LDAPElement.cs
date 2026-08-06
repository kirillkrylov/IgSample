#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("LDAPElement")]
	public class LDAPElement: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LDAPEntryId")]
		public string LDAPEntryId { get; set; }

		[SchemaProperty("LDAPEntryDN")]
		public string LDAPEntryDN { get; set; }

		[SchemaProperty("Type")]
		public int Type { get; set; }

		[SchemaProperty("FullName")]
		public string FullName { get; set; }

		[SchemaProperty("Company")]
		public string Company { get; set; }

		[SchemaProperty("Email")]
		public string Email { get; set; }

		[SchemaProperty("Phone")]
		public string Phone { get; set; }

		[SchemaProperty("JobTitle")]
		public string JobTitle { get; set; }

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of LDAPUserInLDAPGroup by column LDAPGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LDAPUserInLDAPGroup">See more about the LDAPUserInLDAPGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LDAPUserInLDAPGroup.LDAPGroupId))]
		public virtual List<LDAPUserInLDAPGroup> CollectionOfLDAPUserInLDAPGroupByLDAPGroup { get; set; }

		/// <summary>
		/// Collection of LDAPUserInLDAPGroup by column LDAPUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LDAPUserInLDAPGroup">See more about the LDAPUserInLDAPGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LDAPUserInLDAPGroup.LDAPUserId))]
		public virtual List<LDAPUserInLDAPGroup> CollectionOfLDAPUserInLDAPGroupByLDAPUser { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column LDAPElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.LDAPElementId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByLDAPElement { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column LDAPElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.LDAPElementId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByLDAPElement { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
