#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MLClassificationResult")]
	public class MLClassificationResult: BaseModel {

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

		[SchemaProperty("Key")]
		public Guid Key { get; set; }

		[SchemaProperty("Value")]
		public Guid Value { get; set; }

		[SchemaProperty("Probability")]
		public decimal Probability { get; set; }

		/// <summary>
		/// Model instance Id
		/// </summary>
		[SchemaProperty("ModelInstanceUId")]
		public Guid ModelInstanceUId { get; set; }

		[SchemaProperty("Model")]
		public Guid ModelId { get; set; }

		[LookupProperty("Model")]
		public virtual MLModel Model { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Significance")]
		public string Significance { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
