#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ActivityResult")]
	public class ActivityResult: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Category")]
		public Guid CategoryId { get; set; }

		[LookupProperty("Category")]
		public virtual ActivityResultCategory Category { get; set; }

		[SchemaProperty("BusinessProcessOnly")]
		public bool BusinessProcessOnly { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Activity by column ResultId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.ResultId))]
		public virtual List<Activity> CollectionOfActivityByResult { get; set; }

		/// <summary>
		/// Collection of ActivityCategoryResultEntry by column ActivityResultId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCategoryResultEntry">See more about the ActivityCategoryResultEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCategoryResultEntry.ActivityResultId))]
		public virtual List<ActivityCategoryResultEntry> CollectionOfActivityCategoryResultEntryByActivityResult { get; set; }

		/// <summary>
		/// Collection of Call by column ResultId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Call">See more about the Call model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Call.ResultId))]
		public virtual List<Call> CollectionOfCallByResult { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
