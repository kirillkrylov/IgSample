#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("EnrchEmailData")]
	public class EnrchEmailData: BaseModel {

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

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("JsonData")]
		public string JsonData { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Hash")]
		public string Hash { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Status")]
		public string Status { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Activity by column EnrchEmailDataId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.EnrchEmailDataId))]
		public virtual List<Activity> CollectionOfActivityByEnrchEmailData { get; set; }

		/// <summary>
		/// Collection of EnrchTextEntity by column EnrchEmailDataId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchTextEntity">See more about the EnrchTextEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchTextEntity.EnrchEmailDataId))]
		public virtual List<EnrchTextEntity> CollectionOfEnrchTextEntityByEnrchEmailData { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
