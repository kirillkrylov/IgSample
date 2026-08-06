#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysQueryDetector")]
	public class SysQueryDetector: BaseModel {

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

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("Recommendation")]
		public string Recommendation { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysQueryHandleRule by column SysQueryDetectorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryHandleRule">See more about the SysQueryHandleRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryHandleRule.SysQueryDetectorId))]
		public virtual List<SysQueryHandleRule> CollectionOfSysQueryHandleRuleBySysQueryDetector { get; set; }

		/// <summary>
		/// Collection of SysQueryRuleApplyLog by column SysQueryDetectorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryRuleApplyLog">See more about the SysQueryRuleApplyLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryRuleApplyLog.SysQueryDetectorId))]
		public virtual List<SysQueryRuleApplyLog> CollectionOfSysQueryRuleApplyLogBySysQueryDetector { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
