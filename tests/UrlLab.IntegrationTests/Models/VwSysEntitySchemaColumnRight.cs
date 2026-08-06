#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysEntitySchemaColumnRight")]
	public class VwSysEntitySchemaColumnRight: BaseModel {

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

		[SchemaProperty("SysAdminUnit")]
		public Guid SysAdminUnitId { get; set; }

		[LookupProperty("SysAdminUnit")]
		public virtual VwSysAdminUnit SysAdminUnit { get; set; }

		[SchemaProperty("RightLevel")]
		public Guid RightLevelId { get; set; }

		[LookupProperty("RightLevel")]
		public virtual SysEntitySchemaColRightLevel RightLevel { get; set; }

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[SchemaProperty("SubjectColumnUId")]
		public Guid SubjectColumnUId { get; set; }

		[SchemaProperty("SubjectSchemaUId")]
		public Guid SubjectSchemaUId { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
