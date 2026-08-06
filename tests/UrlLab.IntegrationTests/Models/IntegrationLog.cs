#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("IntegrationLog")]
	public class IntegrationLog: BaseModel {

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
		[SchemaProperty("IntegrationSystem")]
		public Guid IntegrationSystemId { get; set; }

		[LookupProperty("IntegrationSystem")]
		public virtual IntegrationSystem IntegrationSystem { get; set; }

		[SchemaProperty("SessionNumber")]
		public int SessionNumber { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Date")]
		public DateTime Date { get; set; }

		[SchemaProperty("Direction")]
		public Guid DirectionId { get; set; }

		[LookupProperty("Direction")]
		public virtual IntegrationDirection Direction { get; set; }

		[SchemaProperty("Operation")]
		public Guid OperationId { get; set; }

		[LookupProperty("Operation")]
		public virtual IntegrationOperation Operation { get; set; }

		[SchemaProperty("Result")]
		public Guid ResultId { get; set; }

		[LookupProperty("Result")]
		public virtual IntegrationResult Result { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ErrorDescription")]
		public string ErrorDescription { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
