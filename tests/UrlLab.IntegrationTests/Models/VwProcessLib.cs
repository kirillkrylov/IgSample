#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwProcessLib")]
	public class VwProcessLib: BaseModel {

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
		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ManagerName")]
		public string ManagerName { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual SysSchema Parent { get; set; }

		[SchemaProperty("ExtendParent")]
		public bool ExtendParent { get; set; }

		[SchemaProperty("IsChanged")]
		public bool IsChanged { get; set; }

		[SchemaProperty("IsLocked")]
		public bool IsLocked { get; set; }

		[SchemaProperty("MetaDataModifiedOn")]
		public DateTime MetaDataModifiedOn { get; set; }

		[SchemaProperty("SysPackage")]
		public Guid SysPackageId { get; set; }

		[LookupProperty("SysPackage")]
		public virtual SysPackage SysPackage { get; set; }

		[SchemaProperty("PackageUId")]
		public Guid PackageUId { get; set; }

		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("NeedUpdateSourceCode")]
		public bool NeedUpdateSourceCode { get; set; }

		[SchemaProperty("NeedUpdateStructure")]
		public bool NeedUpdateStructure { get; set; }

		[SchemaProperty("NeedInstall")]
		public bool NeedInstall { get; set; }

		[SchemaProperty("IsMaxVersion")]
		public bool IsMaxVersion { get; set; }

		[SchemaProperty("TagProperty")]
		public string TagProperty { get; set; }

		[SchemaProperty("Enabled")]
		public bool Enabled { get; set; }

		[SchemaProperty("Version")]
		public int Version { get; set; }

		[SchemaProperty("ProcessSchemaType")]
		public Guid ProcessSchemaTypeId { get; set; }

		[LookupProperty("ProcessSchemaType")]
		public virtual ProcessSchemaType ProcessSchemaType { get; set; }

		[SchemaProperty("SysSchemaId")]
		public Guid SysSchemaId { get; set; }

		[SchemaProperty("AddToRunButton")]
		public bool AddToRunButton { get; set; }

		[SchemaProperty("IsActiveVersion")]
		public bool IsActiveVersion { get; set; }

		[SchemaProperty("VersionParentId")]
		public Guid VersionParentId { get; set; }

		[SchemaProperty("HasStartEvent")]
		public bool HasStartEvent { get; set; }

		[SchemaProperty("VersionParentUId")]
		public Guid VersionParentUId { get; set; }

		[SchemaProperty("StartOptionsImage")]
		public string StartOptionsImageId { get; set; }

		[LookupProperty("StartOptionsImage")]
		public virtual SysImage StartOptionsImage { get; set; }

		[SchemaProperty("IsProcessTracing")]
		public bool IsProcessTracing { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of OmniChatAction by column BusinessProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatAction">See more about the OmniChatAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatAction.BusinessProcessId))]
		public virtual List<OmniChatAction> CollectionOfOmniChatActionByBusinessProcess { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFile by column VwProcessLibId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFile">See more about the VwProcessLibFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFile.VwProcessLibId))]
		public virtual List<VwProcessLibFile> CollectionOfVwProcessLibFileByVwProcessLib { get; set; }

		/// <summary>
		/// Collection of VwProcessLibInFolder by column VwProcessLibId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibInFolder">See more about the VwProcessLibInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibInFolder.VwProcessLibId))]
		public virtual List<VwProcessLibInFolder> CollectionOfVwProcessLibInFolderByVwProcessLib { get; set; }

		/// <summary>
		/// Collection of VwSubProcessInProcess by column ActiveSubProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess">See more about the VwSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess.ActiveSubProcessId))]
		public virtual List<VwSubProcessInProcess> CollectionOfVwSubProcessInProcessByActiveSubProcess { get; set; }

		/// <summary>
		/// Collection of VwSubProcessInProcess by column HostProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess">See more about the VwSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess.HostProcessId))]
		public virtual List<VwSubProcessInProcess> CollectionOfVwSubProcessInProcessByHostProcess { get; set; }

		/// <summary>
		/// Collection of VwSubProcessInProcess by column ParentProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess">See more about the VwSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess.ParentProcessId))]
		public virtual List<VwSubProcessInProcess> CollectionOfVwSubProcessInProcessByParentProcess { get; set; }

		/// <summary>
		/// Collection of VwSubProcessInProcess by column ParentSubProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess">See more about the VwSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess.ParentSubProcessId))]
		public virtual List<VwSubProcessInProcess> CollectionOfVwSubProcessInProcessByParentSubProcess { get; set; }

		/// <summary>
		/// Collection of VwSubProcessInProcess by column SubProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess">See more about the VwSubProcessInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSubProcessInProcess.SubProcessId))]
		public virtual List<VwSubProcessInProcess> CollectionOfVwSubProcessInProcessBySubProcess { get; set; }

		/// <summary>
		/// Collection of WebFormContactIdentifier by column SysProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormContactIdentifier">See more about the WebFormContactIdentifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormContactIdentifier.SysProcessId))]
		public virtual List<WebFormContactIdentifier> CollectionOfWebFormContactIdentifierBySysProcess { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
