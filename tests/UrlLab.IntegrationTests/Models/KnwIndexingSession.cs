#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("KnwIndexingSession")]
	public class KnwIndexingSession: BaseModel {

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
		[SchemaProperty("KnwIndexingStatus")]
		public Guid KnwIndexingStatusId { get; set; }

		[LookupProperty("KnwIndexingStatus")]
		public virtual KnwIndexingStatus KnwIndexingStatus { get; set; }

		[SchemaProperty("CompletedOn")]
		public DateTime CompletedOn { get; set; }

		[SchemaProperty("TransferredOn")]
		public DateTime TransferredOn { get; set; }

		[SchemaProperty("StartedOn")]
		public DateTime StartedOn { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("KnwSource")]
		public Guid KnwSourceId { get; set; }

		[LookupProperty("KnwSource")]
		public virtual KnwSource KnwSource { get; set; }

		/// <summary>
		/// Index on microservice side
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("IndexId")]
		public string IndexId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SessionId")]
		public string SessionId { get; set; }

		[SchemaProperty("IsCompleted")]
		public bool IsCompleted { get; set; }

		[SchemaProperty("Details")]
		public string Details { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
