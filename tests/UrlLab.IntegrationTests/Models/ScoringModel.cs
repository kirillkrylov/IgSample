#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ScoringModel")]
	public class ScoringModel: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		[SchemaProperty("SourceModel")]
		public Guid SourceModelId { get; set; }

		[LookupProperty("SourceModel")]
		public virtual ScoringModel SourceModel { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ScoringObject")]
		public Guid ScoringObjectId { get; set; }

		[LookupProperty("ScoringObject")]
		public virtual VwSysModuleEntity ScoringObject { get; set; }

		[SchemaProperty("ColumnUId")]
		public Guid ColumnUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ColumnCaption")]
		public string ColumnCaption { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ScoringModel by column SourceModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ScoringModel">See more about the ScoringModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ScoringModel.SourceModelId))]
		public virtual List<ScoringModel> CollectionOfScoringModelBySourceModel { get; set; }

		/// <summary>
		/// Collection of ScoringRule by column ScoringModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ScoringRule">See more about the ScoringRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ScoringRule.ScoringModelId))]
		public virtual List<ScoringRule> CollectionOfScoringRuleByScoringModel { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
