#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("GlobalDuplicateSearchState")]
	public class GlobalDuplicateSearchState: BaseModel {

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

		[SchemaProperty("EntityRowNumber")]
		public int EntityRowNumber { get; set; }

		[SchemaProperty("SchemaToSearchId")]
		public Guid SchemaToSearchId { get; set; }

		[SchemaProperty("ProcessedCount")]
		public int ProcessedCount { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SearchStatus")]
		public Guid SearchStatusId { get; set; }

		[LookupProperty("SearchStatus")]
		public virtual GlobalDuplicateSearchStatus SearchStatus { get; set; }

		[SchemaProperty("SearchStatusChangedOn")]
		public DateTime SearchStatusChangedOn { get; set; }

		[SchemaProperty("TotalCount")]
		public int TotalCount { get; set; }

		[SchemaProperty("IsManuallyTriggered")]
		public bool IsManuallyTriggered { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SchemaToSearchName")]
		public string SchemaToSearchName { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
