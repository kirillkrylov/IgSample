#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwDuplicatesRuleType")]
	public class VwDuplicatesRuleType: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of DuplicatesRule by column ObjectId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRule">See more about the DuplicatesRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRule.ObjectId))]
		public virtual List<DuplicatesRule> CollectionOfDuplicatesRuleByObject { get; set; }

		/// <summary>
		/// Collection of DuplicatesRule by column SearchObjectId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRule">See more about the DuplicatesRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRule.SearchObjectId))]
		public virtual List<DuplicatesRule> CollectionOfDuplicatesRuleBySearchObject { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
