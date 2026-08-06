#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Activity type
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("ActivityType")]
	public class ActivityType: BaseModel {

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

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("TypeImage")]
		public string TypeImage { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Activity by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.TypeId))]
		public virtual List<Activity> CollectionOfActivityByType { get; set; }

		/// <summary>
		/// Collection of ActivityCategory by column ActivityTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCategory">See more about the ActivityCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCategory.ActivityTypeId))]
		public virtual List<ActivityCategory> CollectionOfActivityCategoryByActivityType { get; set; }

		/// <summary>
		/// Collection of ActivityTypeStatusEntry by column ActivityTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityTypeStatusEntry">See more about the ActivityTypeStatusEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityTypeStatusEntry.ActivityTypeId))]
		public virtual List<ActivityTypeStatusEntry> CollectionOfActivityTypeStatusEntryByActivityType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
