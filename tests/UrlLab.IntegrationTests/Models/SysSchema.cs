#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysSchema")]
	public class SysSchema: BaseModel {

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
		[SchemaProperty("ManagerName")]
		public string ManagerName { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("LockedBy")]
		public Guid LockedById { get; set; }

		[LookupProperty("LockedBy")]
		public virtual SysAdminUnit LockedBy { get; set; }

		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual SysSchema Parent { get; set; }

		[SchemaProperty("SysPackage")]
		public Guid SysPackageId { get; set; }

		[LookupProperty("SysPackage")]
		public virtual SysPackage SysPackage { get; set; }

		[SchemaProperty("MetaDataModifiedOn")]
		public DateTime MetaDataModifiedOn { get; set; }

		[SchemaProperty("ExtendParent")]
		public bool ExtendParent { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("IsChanged")]
		public bool IsChanged { get; set; }

		[SchemaProperty("IsLocked")]
		public bool IsLocked { get; set; }

		[SchemaProperty("ClientContentModifiedOn")]
		public DateTime ClientContentModifiedOn { get; set; }

		[SchemaProperty("LastError")]
		public string LastError { get; set; }

		[SchemaProperty("DenyExtending")]
		public bool DenyExtending { get; set; }

		[SchemaProperty("IncludeDependenciesSource")]
		public bool IncludeDependenciesSource { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Checksum")]
		public string Checksum { get; set; }

		[SchemaProperty("StructureModifiedOn")]
		public DateTime StructureModifiedOn { get; set; }

		[SchemaProperty("IsNetStandard")]
		public bool IsNetStandard { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Attribute by column OwnerSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Attribute">See more about the Attribute model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Attribute.OwnerSchemaId))]
		public virtual List<Attribute> CollectionOfAttributeByOwnerSchema { get; set; }

		/// <summary>
		/// Collection of Attribute by column ReferenceSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Attribute">See more about the Attribute model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Attribute.ReferenceSchemaId))]
		public virtual List<Attribute> CollectionOfAttributeByReferenceSchema { get; set; }

		/// <summary>
		/// Collection of AttributeReferenceSchema by column ReferenceSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AttributeReferenceSchema">See more about the AttributeReferenceSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AttributeReferenceSchema.ReferenceSchemaId))]
		public virtual List<AttributeReferenceSchema> CollectionOfAttributeReferenceSchemaByReferenceSchema { get; set; }

		/// <summary>
		/// Collection of McpTool by column ProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.McpTool">See more about the McpTool model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.McpTool.ProcessId))]
		public virtual List<McpTool> CollectionOfMcpToolByProcess { get; set; }

		/// <summary>
		/// Collection of Playbook by column CaseId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Playbook">See more about the Playbook model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Playbook.CaseId))]
		public virtual List<Playbook> CollectionOfPlaybookByCase { get; set; }

		/// <summary>
		/// Collection of StageLogBase by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StageLogBase">See more about the StageLogBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StageLogBase.SysSchemaId))]
		public virtual List<StageLogBase> CollectionOfStageLogBaseBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column MobileHomePageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.MobileHomePageId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByMobileHomePage { get; set; }

		/// <summary>
		/// Collection of SysClientUnitSchemaDependency by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaDependency">See more about the SysClientUnitSchemaDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaDependency.SysSchemaId))]
		public virtual List<SysClientUnitSchemaDependency> CollectionOfSysClientUnitSchemaDependencyBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysClientUnitSchemaSource by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaSource">See more about the SysClientUnitSchemaSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaSource.SysSchemaId))]
		public virtual List<SysClientUnitSchemaSource> CollectionOfSysClientUnitSchemaSourceBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysEditPage by column SysEntitySchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEditPage">See more about the SysEditPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEditPage.SysEntitySchemaId))]
		public virtual List<SysEditPage> CollectionOfSysEditPageBySysEntitySchema { get; set; }

		/// <summary>
		/// Collection of SysEditPage by column SysPageSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEditPage">See more about the SysEditPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEditPage.SysPageSchemaId))]
		public virtual List<SysEditPage> CollectionOfSysEditPageBySysPageSchema { get; set; }

		/// <summary>
		/// Collection of SysEntityPrcStartEvent by column ProcessSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityPrcStartEvent">See more about the SysEntityPrcStartEvent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityPrcStartEvent.ProcessSchemaId))]
		public virtual List<SysEntityPrcStartEvent> CollectionOfSysEntityPrcStartEventByProcessSchema { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaReference by column ReferenceSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaReference">See more about the SysEntitySchemaReference model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaReference.ReferenceSchemaId))]
		public virtual List<SysEntitySchemaReference> CollectionOfSysEntitySchemaReferenceByReferenceSchema { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaReference by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaReference">See more about the SysEntitySchemaReference model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaReference.SysSchemaId))]
		public virtual List<SysEntitySchemaReference> CollectionOfSysEntitySchemaReferenceBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysGridPage by column SysEntitySchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysGridPage">See more about the SysGridPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysGridPage.SysEntitySchemaId))]
		public virtual List<SysGridPage> CollectionOfSysGridPageBySysEntitySchema { get; set; }

		/// <summary>
		/// Collection of SysGridPage by column SysPageSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysGridPage">See more about the SysGridPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysGridPage.SysPageSchemaId))]
		public virtual List<SysGridPage> CollectionOfSysGridPageBySysPageSchema { get; set; }

		/// <summary>
		/// Collection of SysInstalledPackageData by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInstalledPackageData">See more about the SysInstalledPackageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInstalledPackageData.SysSchemaId))]
		public virtual List<SysInstalledPackageData> CollectionOfSysInstalledPackageDataBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysLocalizableValue by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLocalizableValue">See more about the SysLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLocalizableValue.SysSchemaId))]
		public virtual List<SysLocalizableValue> CollectionOfSysLocalizableValueBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysModuleGridEditPage by column SysEditPageSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGridEditPage">See more about the SysModuleGridEditPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGridEditPage.SysEditPageSchemaId))]
		public virtual List<SysModuleGridEditPage> CollectionOfSysModuleGridEditPageBySysEditPageSchema { get; set; }

		/// <summary>
		/// Collection of SysModuleGridEditPage by column SysModuleGridPageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleGridEditPage">See more about the SysModuleGridEditPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleGridEditPage.SysModuleGridPageId))]
		public virtual List<SysModuleGridEditPage> CollectionOfSysModuleGridEditPageBySysModuleGridPage { get; set; }

		/// <summary>
		/// Collection of SysPackageResourceChecksum by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum">See more about the SysPackageResourceChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum.SysSchemaId))]
		public virtual List<SysPackageResourceChecksum> CollectionOfSysPackageResourceChecksumBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysPackageSchemaData by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageSchemaData">See more about the SysPackageSchemaData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageSchemaData.SysSchemaId))]
		public virtual List<SysPackageSchemaData> CollectionOfSysPackageSchemaDataBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysPkgInstallScript by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPkgInstallScript">See more about the SysPkgInstallScript model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPkgInstallScript.SysSchemaId))]
		public virtual List<SysPkgInstallScript> CollectionOfSysPkgInstallScriptBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysPrcHistoryLog by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog">See more about the SysPrcHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog.SysSchemaId))]
		public virtual List<SysPrcHistoryLog> CollectionOfSysPrcHistoryLogBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysProcessData by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessData">See more about the SysProcessData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessData.SysSchemaId))]
		public virtual List<SysProcessData> CollectionOfSysProcessDataBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysProcessDisabled by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessDisabled">See more about the SysProcessDisabled model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessDisabled.SysSchemaId))]
		public virtual List<SysProcessDisabled> CollectionOfSysProcessDisabledBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysProcessLog by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLog">See more about the SysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLog.SysSchemaId))]
		public virtual List<SysProcessLog> CollectionOfSysProcessLogBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysSchema by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchema">See more about the SysSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchema.ParentId))]
		public virtual List<SysSchema> CollectionOfSysSchemaByParent { get; set; }

		/// <summary>
		/// Collection of SysSchemaContent by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaContent">See more about the SysSchemaContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaContent.SysSchemaId))]
		public virtual List<SysSchemaContent> CollectionOfSysSchemaContentBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysSchemaProperty by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaProperty">See more about the SysSchemaProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaProperty.SysSchemaId))]
		public virtual List<SysSchemaProperty> CollectionOfSysSchemaPropertyBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysSSPCustomerSchema by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSSPCustomerSchema">See more about the SysSSPCustomerSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSSPCustomerSchema.SysSchemaId))]
		public virtual List<SysSSPCustomerSchema> CollectionOfSysSSPCustomerSchemaBySysSchema { get; set; }

		/// <summary>
		/// Collection of VwProcessLib by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLib">See more about the VwProcessLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLib.ParentId))]
		public virtual List<VwProcessLib> CollectionOfVwProcessLibByParent { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column MobileHomePageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.MobileHomePageId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByMobileHomePage { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLib by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLib">See more about the VwSysDcmLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLib.ParentId))]
		public virtual List<VwSysDcmLib> CollectionOfVwSysDcmLibByParent { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInWorkspace by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace">See more about the VwSysEntitySchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInWorkspace.ParentId))]
		public virtual List<VwSysEntitySchemaInWorkspace> CollectionOfVwSysEntitySchemaInWorkspaceByParent { get; set; }

		/// <summary>
		/// Collection of VwSysPageSchemaInWorkspace by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace">See more about the VwSysPageSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysPageSchemaInWorkspace.ParentId))]
		public virtual List<VwSysPageSchemaInWorkspace> CollectionOfVwSysPageSchemaInWorkspaceByParent { get; set; }

		/// <summary>
		/// Collection of VwSysProcess by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcess">See more about the VwSysProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcess.ParentId))]
		public virtual List<VwSysProcess> CollectionOfVwSysProcessByParent { get; set; }

		/// <summary>
		/// Collection of VwSysProcessLog by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessLog">See more about the VwSysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessLog.SysSchemaId))]
		public virtual List<VwSysProcessLog> CollectionOfVwSysProcessLogBySysSchema { get; set; }

		/// <summary>
		/// Collection of VwSysProcessMILog by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessMILog">See more about the VwSysProcessMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessMILog.SysSchemaId))]
		public virtual List<VwSysProcessMILog> CollectionOfVwSysProcessMILogBySysSchema { get; set; }

		/// <summary>
		/// Collection of VwSysProcessSchemaUserRight by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessSchemaUserRight">See more about the VwSysProcessSchemaUserRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessSchemaUserRight.SysSchemaId))]
		public virtual List<VwSysProcessSchemaUserRight> CollectionOfVwSysProcessSchemaUserRightBySysSchema { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaDataInPackage by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaDataInPackage">See more about the VwSysSchemaDataInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaDataInPackage.SysSchemaId))]
		public virtual List<VwSysSchemaDataInPackage> CollectionOfVwSysSchemaDataInPackageBySysSchema { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInfo by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo">See more about the VwSysSchemaInfo model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInfo.ParentId))]
		public virtual List<VwSysSchemaInfo> CollectionOfVwSysSchemaInfoByParent { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInWorkspace by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace">See more about the VwSysSchemaInWorkspace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInWorkspace.ParentId))]
		public virtual List<VwSysSchemaInWorkspace> CollectionOfVwSysSchemaInWorkspaceByParent { get; set; }

		/// <summary>
		/// Collection of VwSysSetting by column ReferenceSchemaUIdId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSetting">See more about the VwSysSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSetting.ReferenceSchemaUIdId))]
		public virtual List<VwSysSetting> CollectionOfVwSysSettingByReferenceSchemaUId { get; set; }

		/// <summary>
		/// Collection of VwSysSSPEntitySchemaAccessList by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSSPEntitySchemaAccessList">See more about the VwSysSSPEntitySchemaAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSSPEntitySchemaAccessList.SysSchemaId))]
		public virtual List<VwSysSSPEntitySchemaAccessList> CollectionOfVwSysSSPEntitySchemaAccessListBySysSchema { get; set; }

		/// <summary>
		/// Collection of VwWebServiceV2 by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwWebServiceV2">See more about the VwWebServiceV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwWebServiceV2.ParentId))]
		public virtual List<VwWebServiceV2> CollectionOfVwWebServiceV2ByParent { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
