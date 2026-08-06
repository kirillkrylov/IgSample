#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MLModelColumn")]
	public class MLModelColumn: BaseModel {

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

		[SchemaProperty("MLModel")]
		public Guid MLModelId { get; set; }

		[LookupProperty("MLModel")]
		public virtual MLModel MLModel { get; set; }

		[SchemaProperty("ColumnUId")]
		public Guid ColumnUId { get; set; }

		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ColumnPath")]
		public string ColumnPath { get; set; }

		[SchemaProperty("AggregationType")]
		public int AggregationType { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SubFilters")]
		public string SubFilters { get; set; }

		[SchemaProperty("ColumnType")]
		public Guid ColumnTypeId { get; set; }

		[LookupProperty("ColumnType")]
		public virtual MLModelColumnType ColumnType { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
