#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Tag")]
	public class Tag: BaseModel {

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

		[SchemaProperty("Color")]
		public string Color { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("TagAccess")]
		public Guid TagAccessId { get; set; }

		[LookupProperty("TagAccess")]
		public virtual TagAccess TagAccess { get; set; }

		[SchemaProperty("EntitySchemaName")]
		public string EntitySchemaName { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of TagInRecord by column TagId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagInRecord">See more about the TagInRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagInRecord.TagId))]
		public virtual List<TagInRecord> CollectionOfTagInRecordByTag { get; set; }

		/// <summary>
		/// Collection of TagInSchema by column TagId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagInSchema">See more about the TagInSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagInSchema.TagId))]
		public virtual List<TagInSchema> CollectionOfTagInSchemaByTag { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
