#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleEntity")]
	public class SysModuleEntity: BaseModel {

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

		[SchemaProperty("TypeColumnUId")]
		public Guid TypeColumnUId { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysEntitySchemaUId")]
		public Guid SysEntitySchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Portal_SysModule by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Portal_SysModule">See more about the Portal_SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Portal_SysModule.SysModuleEntityId))]
		public virtual List<Portal_SysModule> CollectionOfPortal_SysModuleBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of SysDcmSettings by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDcmSettings">See more about the SysDcmSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDcmSettings.SysModuleEntityId))]
		public virtual List<SysDcmSettings> CollectionOfSysDcmSettingsBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of SysModule by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModule">See more about the SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModule.SysModuleEntityId))]
		public virtual List<SysModule> CollectionOfSysModuleBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of SysModuleByUIType by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleByUIType">See more about the SysModuleByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleByUIType.SysModuleEntityId))]
		public virtual List<SysModuleByUIType> CollectionOfSysModuleByUITypeBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of SysModuleDcmSettings by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDcmSettings">See more about the SysModuleDcmSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDcmSettings.SysModuleEntityId))]
		public virtual List<SysModuleDcmSettings> CollectionOfSysModuleDcmSettingsBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of SysModuleEdit by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEdit">See more about the SysModuleEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEdit.SysModuleEntityId))]
		public virtual List<SysModuleEdit> CollectionOfSysModuleEditBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of SysModuleEntityInPortal by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEntityInPortal">See more about the SysModuleEntityInPortal model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEntityInPortal.SysModuleEntityId))]
		public virtual List<SysModuleEntityInPortal> CollectionOfSysModuleEntityInPortalBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of SysModuleGrid by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGrid">See more about the SysModuleGrid model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGrid.SysModuleEntityId))]
		public virtual List<SysModuleGrid> CollectionOfSysModuleGridBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEdit by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEdit">See more about the VwSysModuleEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEdit.SysModuleEntityId))]
		public virtual List<VwSysModuleEdit> CollectionOfVwSysModuleEditBySysModuleEntity { get; set; }

		/// <summary>
		/// Collection of VwSysModuleSchemaEdit by column SysModuleEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleSchemaEdit">See more about the VwSysModuleSchemaEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleSchemaEdit.SysModuleEntityId))]
		public virtual List<VwSysModuleSchemaEdit> CollectionOfVwSysModuleSchemaEditBySysModuleEntity { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
