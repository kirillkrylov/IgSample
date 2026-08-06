#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysModuleEntity")]
	public class VwSysModuleEntity: BaseModel {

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

		[SchemaProperty("Image")]
		public string Image { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Reminding by column LoaderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Reminding">See more about the Reminding model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Reminding.LoaderId))]
		public virtual List<Reminding> CollectionOfRemindingByLoader { get; set; }

		/// <summary>
		/// Collection of Reminding by column SysEntitySchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Reminding">See more about the Reminding model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Reminding.SysEntitySchemaId))]
		public virtual List<Reminding> CollectionOfRemindingBySysEntitySchema { get; set; }

		/// <summary>
		/// Collection of ScoringModel by column ScoringObjectId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ScoringModel">See more about the ScoringModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ScoringModel.ScoringObjectId))]
		public virtual List<ScoringModel> CollectionOfScoringModelByScoringObject { get; set; }

		/// <summary>
		/// Collection of VwAccountModuleHistory by column SysEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountModuleHistory">See more about the VwAccountModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountModuleHistory.SysEntityId))]
		public virtual List<VwAccountModuleHistory> CollectionOfVwAccountModuleHistoryBySysEntity { get; set; }

		/// <summary>
		/// Collection of VwContactModuleHistory by column SysEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactModuleHistory">See more about the VwContactModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactModuleHistory.SysEntityId))]
		public virtual List<VwContactModuleHistory> CollectionOfVwContactModuleHistoryBySysEntity { get; set; }

		/// <summary>
		/// Collection of VwModuleHistory by column SysEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwModuleHistory">See more about the VwModuleHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwModuleHistory.SysEntityId))]
		public virtual List<VwModuleHistory> CollectionOfVwModuleHistoryBySysEntity { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
