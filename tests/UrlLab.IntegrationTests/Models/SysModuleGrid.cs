#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleGrid")]
	public class SysModuleGrid: BaseModel {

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

		[SchemaProperty("SysModuleEntity")]
		public Guid SysModuleEntityId { get; set; }

		[LookupProperty("SysModuleEntity")]
		public virtual SysModuleEntity SysModuleEntity { get; set; }

		[SchemaProperty("HasAllItemsView")]
		public bool HasAllItemsView { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysPageSchemaUId")]
		public Guid SysPageSchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysModuleDetail by column SysModuleGridId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetail">See more about the SysModuleDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetail.SysModuleGridId))]
		public virtual List<SysModuleDetail> CollectionOfSysModuleDetailBySysModuleGrid { get; set; }

		/// <summary>
		/// Collection of SysModuleEditDetail by column SysModuleGridId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditDetail">See more about the SysModuleEditDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditDetail.SysModuleGridId))]
		public virtual List<SysModuleEditDetail> CollectionOfSysModuleEditDetailBySysModuleGrid { get; set; }

		/// <summary>
		/// Collection of SysModuleGridView by column SysModuleGridId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGridView">See more about the SysModuleGridView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGridView.SysModuleGridId))]
		public virtual List<SysModuleGridView> CollectionOfSysModuleGridViewBySysModuleGrid { get; set; }

		/// <summary>
		/// Collection of SysModulePrimaryGrid by column SysModuleGridId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModulePrimaryGrid">See more about the SysModulePrimaryGrid model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModulePrimaryGrid.SysModuleGridId))]
		public virtual List<SysModulePrimaryGrid> CollectionOfSysModulePrimaryGridBySysModuleGrid { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
