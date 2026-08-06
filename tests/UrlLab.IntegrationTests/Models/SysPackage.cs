#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysPackage")]
	public class SysPackage: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Position")]
		public int Position { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Version")]
		public string Version { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Maintainer")]
		public string Maintainer { get; set; }

		[SchemaProperty("Essential")]
		public bool Essential { get; set; }

		[SchemaProperty("Annotation")]
		public string Annotation { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("IsChanged")]
		public bool IsChanged { get; set; }

		[SchemaProperty("IsLocked")]
		public bool IsLocked { get; set; }

		[SchemaProperty("InstallType")]
		public string InstallType { get; set; }

		[SchemaProperty("RepositoryRevisionNumber")]
		public int RepositoryRevisionNumber { get; set; }

		[SchemaProperty("SysRepository")]
		public Guid SysRepositoryId { get; set; }

		[LookupProperty("SysRepository")]
		public virtual SysRepository SysRepository { get; set; }

		/// <summary>
		/// 0 - General, 1 - Assembly
		/// </summary>
		[SchemaProperty("Type")]
		public int Type { get; set; }

		/// <summary>
		/// Path relative to location of package descriptor
		/// </summary>
		[SchemaProperty("ProjectPath")]
		public string ProjectPath { get; set; }

		/// <summary>
		/// Install behavior
		/// </summary>
		[SchemaProperty("InstallBehavior")]
		public int InstallBehavior { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LicOperations")]
		public string LicOperations { get; set; }

		[SchemaProperty("HierarchyLevel")]
		public int HierarchyLevel { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ApplicationCreatioAi by column PackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationCreatioAi">See more about the ApplicationCreatioAi model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationCreatioAi.PackageId))]
		public virtual List<ApplicationCreatioAi> CollectionOfApplicationCreatioAiByPackage { get; set; }

		/// <summary>
		/// Collection of ApplicationEntity by column PackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationEntity">See more about the ApplicationEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationEntity.PackageId))]
		public virtual List<ApplicationEntity> CollectionOfApplicationEntityByPackage { get; set; }

		/// <summary>
		/// Collection of ApplicationPage by column PackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationPage">See more about the ApplicationPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationPage.PackageId))]
		public virtual List<ApplicationPage> CollectionOfApplicationPageByPackage { get; set; }

		/// <summary>
		/// Collection of ApplicationProcess by column PackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationProcess">See more about the ApplicationProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationProcess.PackageId))]
		public virtual List<ApplicationProcess> CollectionOfApplicationProcessByPackage { get; set; }

		/// <summary>
		/// Collection of ApplicationSchema by column PackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationSchema">See more about the ApplicationSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationSchema.PackageId))]
		public virtual List<ApplicationSchema> CollectionOfApplicationSchemaByPackage { get; set; }

		/// <summary>
		/// Collection of ApplicationService by column PackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationService">See more about the ApplicationService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationService.PackageId))]
		public virtual List<ApplicationService> CollectionOfApplicationServiceByPackage { get; set; }

		/// <summary>
		/// Collection of SysAppDependency by column DependOnPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppDependency">See more about the SysAppDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppDependency.DependOnPackageId))]
		public virtual List<SysAppDependency> CollectionOfSysAppDependencyByDependOnPackage { get; set; }

		/// <summary>
		/// Collection of SysDataLocalizableValue by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataLocalizableValue">See more about the SysDataLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataLocalizableValue.SysPackageId))]
		public virtual List<SysDataLocalizableValue> CollectionOfSysDataLocalizableValueBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysDataLocalizableValueChecksum by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataLocalizableValueChecksum">See more about the SysDataLocalizableValueChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataLocalizableValueChecksum.SysPackageId))]
		public virtual List<SysDataLocalizableValueChecksum> CollectionOfSysDataLocalizableValueChecksumBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysInstalledPackageData by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledPackageData">See more about the SysInstalledPackageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledPackageData.SysPackageId))]
		public virtual List<SysInstalledPackageData> CollectionOfSysInstalledPackageDataBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysLocalizableValue by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLocalizableValue">See more about the SysLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLocalizableValue.SysPackageId))]
		public virtual List<SysLocalizableValue> CollectionOfSysLocalizableValueBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageDependency by column DependOnPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageDependency">See more about the SysPackageDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageDependency.DependOnPackageId))]
		public virtual List<SysPackageDependency> CollectionOfSysPackageDependencyByDependOnPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageDependency by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageDependency">See more about the SysPackageDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageDependency.SysPackageId))]
		public virtual List<SysPackageDependency> CollectionOfSysPackageDependencyBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageHierarchy by column BaseSysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHierarchy">See more about the SysPackageHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHierarchy.BaseSysPackageId))]
		public virtual List<SysPackageHierarchy> CollectionOfSysPackageHierarchyByBaseSysPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageHierarchy by column DependOnPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHierarchy">See more about the SysPackageHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHierarchy.DependOnPackageId))]
		public virtual List<SysPackageHierarchy> CollectionOfSysPackageHierarchyByDependOnPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageHierarchy by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHierarchy">See more about the SysPackageHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHierarchy.SysPackageId))]
		public virtual List<SysPackageHierarchy> CollectionOfSysPackageHierarchyBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageHotfixInfo by column PackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageHotfixInfo">See more about the SysPackageHotfixInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageHotfixInfo.PackageId))]
		public virtual List<SysPackageHotfixInfo> CollectionOfSysPackageHotfixInfoByPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageInInstalledApp by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageInInstalledApp">See more about the SysPackageInInstalledApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageInInstalledApp.SysPackageId))]
		public virtual List<SysPackageInInstalledApp> CollectionOfSysPackageInInstalledAppBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageReferenceAssembly by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageReferenceAssembly">See more about the SysPackageReferenceAssembly model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageReferenceAssembly.SysPackageId))]
		public virtual List<SysPackageReferenceAssembly> CollectionOfSysPackageReferenceAssemblyBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageResourceChecksum by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum">See more about the SysPackageResourceChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum.SysPackageId))]
		public virtual List<SysPackageResourceChecksum> CollectionOfSysPackageResourceChecksumBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageSchemaData by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSchemaData">See more about the SysPackageSchemaData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSchemaData.SysPackageId))]
		public virtual List<SysPackageSchemaData> CollectionOfSysPackageSchemaDataBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysPackageSqlScript by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSqlScript">See more about the SysPackageSqlScript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSqlScript.SysPackageId))]
		public virtual List<SysPackageSqlScript> CollectionOfSysPackageSqlScriptBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysPkgInstallScript by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPkgInstallScript">See more about the SysPkgInstallScript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPkgInstallScript.SysPackageId))]
		public virtual List<SysPkgInstallScript> CollectionOfSysPkgInstallScriptBySysPackage { get; set; }

		/// <summary>
		/// Collection of SysSchema by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchema">See more about the SysSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchema.SysPackageId))]
		public virtual List<SysSchema> CollectionOfSysSchemaBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwProcessLib by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLib">See more about the VwProcessLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLib.SysPackageId))]
		public virtual List<VwProcessLib> CollectionOfVwProcessLibBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysClientUnitSchema by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchema">See more about the VwSysClientUnitSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchema.SysPackageId))]
		public virtual List<VwSysClientUnitSchema> CollectionOfVwSysClientUnitSchemaBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysClientUnitSchemaInPackage by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage">See more about the VwSysClientUnitSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage.SysPackageId))]
		public virtual List<VwSysClientUnitSchemaInPackage> CollectionOfVwSysClientUnitSchemaInPackageBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLib by column PackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLib">See more about the VwSysDcmLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLib.PackageId))]
		public virtual List<VwSysDcmLib> CollectionOfVwSysDcmLibByPackage { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInPackage by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage">See more about the VwSysEntitySchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage.SysPackageId))]
		public virtual List<VwSysEntitySchemaInPackage> CollectionOfVwSysEntitySchemaInPackageBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInWorkspace by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace">See more about the VwSysEntitySchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace.SysPackageId))]
		public virtual List<VwSysEntitySchemaInWorkspace> CollectionOfVwSysEntitySchemaInWorkspaceBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysPageSchemaInWorkspace by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace">See more about the VwSysPageSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace.SysPackageId))]
		public virtual List<VwSysPageSchemaInWorkspace> CollectionOfVwSysPageSchemaInWorkspaceBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysProcess by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcess">See more about the VwSysProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcess.SysPackageId))]
		public virtual List<VwSysProcess> CollectionOfVwSysProcessBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInfo by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo">See more about the VwSysSchemaInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo.SysPackageId))]
		public virtual List<VwSysSchemaInfo> CollectionOfVwSysSchemaInfoBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInPackage by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage">See more about the VwSysSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage.SysPackageId))]
		public virtual List<VwSysSchemaInPackage> CollectionOfVwSysSchemaInPackageBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInWorkspace by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace">See more about the VwSysSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace.SysPackageId))]
		public virtual List<VwSysSchemaInWorkspace> CollectionOfVwSysSchemaInWorkspaceBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwSysSqlScriptInPackage by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSqlScriptInPackage">See more about the VwSysSqlScriptInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSqlScriptInPackage.SysPackageId))]
		public virtual List<VwSysSqlScriptInPackage> CollectionOfVwSysSqlScriptInPackageBySysPackage { get; set; }

		/// <summary>
		/// Collection of VwWebServiceV2 by column SysPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwWebServiceV2">See more about the VwWebServiceV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwWebServiceV2.SysPackageId))]
		public virtual List<VwWebServiceV2> CollectionOfVwWebServiceV2BySysPackage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
