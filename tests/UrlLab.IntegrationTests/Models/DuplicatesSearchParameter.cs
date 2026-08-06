#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("DuplicatesSearchParameter")]
	public class DuplicatesSearchParameter: BaseModel {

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

		[SchemaProperty("PerformSearchOnSave")]
		public bool PerformSearchOnSave { get; set; }

		[SchemaProperty("PerformSheduledSearch")]
		public bool PerformSheduledSearch { get; set; }

		[SchemaProperty("SearchTime")]
		public DateTime SearchTime { get; set; }

		[SchemaProperty("SearchByModifiedOnly")]
		public bool SearchByModifiedOnly { get; set; }

		[SchemaProperty("SearchByAll")]
		public bool SearchByAll { get; set; }

		[SchemaProperty("Days")]
		public int Days { get; set; }

		[SchemaProperty("SchemaToSearch")]
		public Guid SchemaToSearch { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SchemaToSearchName")]
		public string SchemaToSearchName { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
