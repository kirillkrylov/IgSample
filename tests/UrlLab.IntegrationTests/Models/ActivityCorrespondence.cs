#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ActivityCorrespondence")]
	public class ActivityCorrespondence: BaseModel {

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

		[SchemaProperty("Activity")]
		public Guid ActivityId { get; set; }

		[LookupProperty("Activity")]
		public virtual Activity Activity { get; set; }

		[SchemaProperty("IsDeleted")]
		public bool IsDeleted { get; set; }

		[SchemaProperty("SourceActivityId")]
		public string SourceActivityId { get; set; }

		[SchemaProperty("SourceAccount")]
		public Guid SourceAccountId { get; set; }

		[LookupProperty("SourceAccount")]
		public virtual SocialAccount SourceAccount { get; set; }

		[SchemaProperty("CreatedInBPMonline")]
		public bool CreatedInBPMonline { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExtraParameters")]
		public string ExtraParameters { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
