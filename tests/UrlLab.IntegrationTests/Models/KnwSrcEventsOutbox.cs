#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("KnwSrcEventsOutbox")]
	public class KnwSrcEventsOutbox: BaseModel {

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

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ProcessingToken")]
		public string ProcessingToken { get; set; }

		[SchemaProperty("LeaseUntil")]
		public DateTime LeaseUntil { get; set; }

		[SchemaProperty("NextAttemptOn")]
		public DateTime NextAttemptOn { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LastError")]
		public string LastError { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Attempts")]
		public int Attempts { get; set; }

		[SchemaProperty("ProcessedOn")]
		public DateTime ProcessedOn { get; set; }

		[SchemaProperty("DeadLetteredOn")]
		public DateTime DeadLetteredOn { get; set; }

		[SchemaProperty("IsProcessed")]
		public bool IsProcessed { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EventOn")]
		public DateTime EventOn { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ChangedColumns")]
		public string ChangedColumns { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EventType")]
		public int EventType { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EntitySchemaUId")]
		public Guid EntitySchemaUId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("RecordId")]
		public Guid RecordId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("KnwSource")]
		public Guid KnwSourceId { get; set; }

		[LookupProperty("KnwSource")]
		public virtual KnwSource KnwSource { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
