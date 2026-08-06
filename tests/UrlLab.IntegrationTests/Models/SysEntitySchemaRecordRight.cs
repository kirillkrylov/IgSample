#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysEntitySchemaRecordRight")]
	public class SysEntitySchemaRecordRight: BaseModel {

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

		[SchemaProperty("RecordId")]
		public Guid RecordId { get; set; }

		[SchemaProperty("SysAdminUnit")]
		public Guid SysAdminUnitId { get; set; }

		[LookupProperty("SysAdminUnit")]
		public virtual SysAdminUnit SysAdminUnit { get; set; }

		[SchemaProperty("Operation")]
		public Guid OperationId { get; set; }

		[LookupProperty("Operation")]
		public virtual EntitySchemaRecRightOperation Operation { get; set; }

		[SchemaProperty("Column4")]
		public Guid Column4Id { get; set; }

		[LookupProperty("Column4")]
		public virtual SysEntitySchemaRecOprRightLvl Column4 { get; set; }

		[SchemaProperty("Source")]
		public Guid SourceId { get; set; }

		[LookupProperty("Source")]
		public virtual SysEntitySchemaRecRightSource Source { get; set; }

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
