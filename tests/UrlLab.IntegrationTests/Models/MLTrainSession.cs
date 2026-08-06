#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MLTrainSession")]
	public class MLTrainSession: BaseModel {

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

		[SchemaProperty("State")]
		public Guid StateId { get; set; }

		[LookupProperty("State")]
		public virtual MLModelState State { get; set; }

		[SchemaProperty("InUse")]
		public bool InUse { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Error")]
		public string Error { get; set; }

		[SchemaProperty("TrainedOn")]
		public DateTime TrainedOn { get; set; }

		[SchemaProperty("TrainSetSize")]
		public int TrainSetSize { get; set; }

		[SchemaProperty("InstanceMetric")]
		public decimal InstanceMetric { get; set; }

		[SchemaProperty("TrainingTimeMinutes")]
		public int TrainingTimeMinutes { get; set; }

		[SchemaProperty("IgnoreMetricThreshold")]
		public bool IgnoreMetricThreshold { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FeatureImportances")]
		public string FeatureImportances { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
