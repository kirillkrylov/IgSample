#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysAdminUnitGrantedRight")]
	public class SysAdminUnitGrantedRight: BaseModel {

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
		[SchemaProperty("GrantorSysAdminUnit")]
		public Guid GrantorSysAdminUnitId { get; set; }

		[LookupProperty("GrantorSysAdminUnit")]
		public virtual VwSysAdminUnit GrantorSysAdminUnit { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("GranteeSysAdminUnit")]
		public Guid GranteeSysAdminUnitId { get; set; }

		[LookupProperty("GranteeSysAdminUnit")]
		public virtual VwSysAdminUnit GranteeSysAdminUnit { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
