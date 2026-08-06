#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysEntityPrcStartEvent")]
	public class SysEntityPrcStartEvent: BaseModel {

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
		[SchemaProperty("ProcessSchema")]
		public Guid ProcessSchemaId { get; set; }

		[LookupProperty("ProcessSchema")]
		public virtual SysSchema ProcessSchema { get; set; }

		[SchemaProperty("ProcessSchemaElementUId")]
		public Guid ProcessSchemaElementUId { get; set; }

		[SchemaProperty("RecordChangeType")]
		public int RecordChangeType { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ConditionData")]
		public string ConditionData { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ChangedColumns")]
		public string ChangedColumns { get; set; }

		[SchemaProperty("WaitingRandomSignal")]
		public bool WaitingRandomSignal { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Signal")]
		public string Signal { get; set; }

		[SchemaProperty("EntitySchemaUId")]
		public Guid EntitySchemaUId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
