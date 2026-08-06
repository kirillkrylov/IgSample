#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysWorkspace")]
	public class SysWorkspace: BaseModel {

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

		[SchemaProperty("IsDefault")]
		public bool IsDefault { get; set; }

		[SchemaProperty("Number")]
		public int Number { get; set; }

		[SchemaProperty("Version")]
		public int Version { get; set; }

		[SchemaProperty("RepositoryUri")]
		public string RepositoryUri { get; set; }

		[SchemaProperty("WorkingCopyPath")]
		public string WorkingCopyPath { get; set; }

		[SchemaProperty("RepositoryRevisionNumber")]
		public int RepositoryRevisionNumber { get; set; }

		[SchemaProperty("BuildODataStartedBy")]
		public Guid BuildODataStartedById { get; set; }

		[LookupProperty("BuildODataStartedBy")]
		public virtual Contact BuildODataStartedBy { get; set; }

		[SchemaProperty("NeedRestartNodes")]
		public bool NeedRestartNodes { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysInactivePackage by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInactivePackage">See more about the SysInactivePackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInactivePackage.SysWorkspaceId))]
		public virtual List<SysInactivePackage> CollectionOfSysInactivePackageBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of SysPackage by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackage">See more about the SysPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackage.SysWorkspaceId))]
		public virtual List<SysPackage> CollectionOfSysPackageBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of SysPackageHierarchy by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHierarchy">See more about the SysPackageHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHierarchy.SysWorkspaceId))]
		public virtual List<SysPackageHierarchy> CollectionOfSysPackageHierarchyBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of SysPrcHistoryLog by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog">See more about the SysPrcHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog.SysWorkspaceId))]
		public virtual List<SysPrcHistoryLog> CollectionOfSysPrcHistoryLogBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of SysProcessLog by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLog">See more about the SysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLog.SysWorkspaceId))]
		public virtual List<SysProcessLog> CollectionOfSysProcessLogBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwAdministrativeObjects by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAdministrativeObjects">See more about the VwAdministrativeObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAdministrativeObjects.SysWorkspaceId))]
		public virtual List<VwAdministrativeObjects> CollectionOfVwAdministrativeObjectsBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwLogObjects by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwLogObjects">See more about the VwLogObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwLogObjects.SysWorkspaceId))]
		public virtual List<VwLogObjects> CollectionOfVwLogObjectsBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwProcessLib by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLib">See more about the VwProcessLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLib.SysWorkspaceId))]
		public virtual List<VwProcessLib> CollectionOfVwProcessLibBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysClientUnitSchema by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchema">See more about the VwSysClientUnitSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchema.SysWorkspaceId))]
		public virtual List<VwSysClientUnitSchema> CollectionOfVwSysClientUnitSchemaBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysClientUnitSchemaInPackage by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage">See more about the VwSysClientUnitSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage.SysWorkspaceId))]
		public virtual List<VwSysClientUnitSchemaInPackage> CollectionOfVwSysClientUnitSchemaInPackageBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLib by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLib">See more about the VwSysDcmLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLib.SysWorkspaceId))]
		public virtual List<VwSysDcmLib> CollectionOfVwSysDcmLibBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInPackage by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage">See more about the VwSysEntitySchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage.SysWorkspaceId))]
		public virtual List<VwSysEntitySchemaInPackage> CollectionOfVwSysEntitySchemaInPackageBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInWorkspace by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace">See more about the VwSysEntitySchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace.SysWorkspaceId))]
		public virtual List<VwSysEntitySchemaInWorkspace> CollectionOfVwSysEntitySchemaInWorkspaceBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysLookup by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysLookup">See more about the VwSysLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysLookup.SysWorkspaceId))]
		public virtual List<VwSysLookup> CollectionOfVwSysLookupBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEdit by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEdit">See more about the VwSysModuleEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEdit.SysWorkspaceId))]
		public virtual List<VwSysModuleEdit> CollectionOfVwSysModuleEditBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEntity by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEntity">See more about the VwSysModuleEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEntity.SysWorkspaceId))]
		public virtual List<VwSysModuleEntity> CollectionOfVwSysModuleEntityBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysModuleEntityForEdit by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysModuleEntityForEdit">See more about the VwSysModuleEntityForEdit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysModuleEntityForEdit.SysWorkspaceId))]
		public virtual List<VwSysModuleEntityForEdit> CollectionOfVwSysModuleEntityForEditBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysPageSchemaInWorkspace by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace">See more about the VwSysPageSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace.SysWorkspaceId))]
		public virtual List<VwSysPageSchemaInWorkspace> CollectionOfVwSysPageSchemaInWorkspaceBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysProcess by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcess">See more about the VwSysProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcess.SysWorkspaceId))]
		public virtual List<VwSysProcess> CollectionOfVwSysProcessBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysProcessEntity by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessEntity">See more about the VwSysProcessEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessEntity.SysWorkspaceId))]
		public virtual List<VwSysProcessEntity> CollectionOfVwSysProcessEntityBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysProcessLog by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessLog">See more about the VwSysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessLog.SysWorkspaceId))]
		public virtual List<VwSysProcessLog> CollectionOfVwSysProcessLogBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysProcessMILog by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessMILog">See more about the VwSysProcessMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessMILog.SysWorkspaceId))]
		public virtual List<VwSysProcessMILog> CollectionOfVwSysProcessMILogBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInfo by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo">See more about the VwSysSchemaInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo.SysWorkspaceId))]
		public virtual List<VwSysSchemaInfo> CollectionOfVwSysSchemaInfoBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInPackage by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage">See more about the VwSysSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage.SysWorkspaceId))]
		public virtual List<VwSysSchemaInPackage> CollectionOfVwSysSchemaInPackageBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInWorkspace by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace">See more about the VwSysSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace.SysWorkspaceId))]
		public virtual List<VwSysSchemaInWorkspace> CollectionOfVwSysSchemaInWorkspaceBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwSysSqlScriptInPackage by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSqlScriptInPackage">See more about the VwSysSqlScriptInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSqlScriptInPackage.SysWorkspaceId))]
		public virtual List<VwSysSqlScriptInPackage> CollectionOfVwSysSqlScriptInPackageBySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwWebServiceV2 by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwWebServiceV2">See more about the VwWebServiceV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwWebServiceV2.SysWorkspaceId))]
		public virtual List<VwWebServiceV2> CollectionOfVwWebServiceV2BySysWorkspace { get; set; }

		/// <summary>
		/// Collection of VwWorkspaceObjects by column SysWorkspaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwWorkspaceObjects">See more about the VwWorkspaceObjects model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwWorkspaceObjects.SysWorkspaceId))]
		public virtual List<VwWorkspaceObjects> CollectionOfVwWorkspaceObjectsBySysWorkspace { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
