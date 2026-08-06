#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysEntityRightByAdminOperation")]
	public class SysEntityRightByAdminOperation: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysSchema")]
		public Guid SysSchemaId { get; set; }

		[LookupProperty("SysSchema")]
		public virtual VwEntityObjects SysSchema { get; set; }

		[SchemaProperty("SysAdminOperation")]
		public Guid SysAdminOperationId { get; set; }

		[LookupProperty("SysAdminOperation")]
		public virtual SysAdminOperation SysAdminOperation { get; set; }

		[SchemaProperty("CanRead")]
		public bool CanRead { get; set; }

		[SchemaProperty("CanEdit")]
		public bool CanEdit { get; set; }

		[SchemaProperty("CanDelete")]
		public bool CanDelete { get; set; }

		[SchemaProperty("CanAppend")]
		public bool CanAppend { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
