#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysSchemaInfo")]
	public class VwSysSchemaInfo: BaseModel {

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

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccessControlWhitelist by column PageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccessControlWhitelist">See more about the AccessControlWhitelist model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccessControlWhitelist.PageId))]
		public virtual List<AccessControlWhitelist> CollectionOfAccessControlWhitelistByPage { get; set; }

		/// <summary>
		/// Collection of CopilotMessageEnt by column IntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageEnt">See more about the CopilotMessageEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageEnt.IntentId))]
		public virtual List<CopilotMessageEnt> CollectionOfCopilotMessageEntByIntent { get; set; }

		/// <summary>
		/// Collection of CopilotMessageEnt by column RootIntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageEnt">See more about the CopilotMessageEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageEnt.RootIntentId))]
		public virtual List<CopilotMessageEnt> CollectionOfCopilotMessageEntByRootIntent { get; set; }

		/// <summary>
		/// Collection of CopilotSessionEnt by column BoundedIntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionEnt">See more about the CopilotSessionEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionEnt.BoundedIntentId))]
		public virtual List<CopilotSessionEnt> CollectionOfCopilotSessionEntByBoundedIntent { get; set; }

		/// <summary>
		/// Collection of CopilotSessionEnt by column CurrentIntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionEnt">See more about the CopilotSessionEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionEnt.CurrentIntentId))]
		public virtual List<CopilotSessionEnt> CollectionOfCopilotSessionEntByCurrentIntent { get; set; }

		/// <summary>
		/// Collection of CopilotSessionEnt by column RootIntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionEnt">See more about the CopilotSessionEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionEnt.RootIntentId))]
		public virtual List<CopilotSessionEnt> CollectionOfCopilotSessionEntByRootIntent { get; set; }

		/// <summary>
		/// Collection of EmailTemplate by column ObjectId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplate">See more about the EmailTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplate.ObjectId))]
		public virtual List<EmailTemplate> CollectionOfEmailTemplateByObject { get; set; }

		/// <summary>
		/// Collection of LandingType by column SchemaUidId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LandingType">See more about the LandingType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LandingType.SchemaUidId))]
		public virtual List<LandingType> CollectionOfLandingTypeBySchemaUid { get; set; }

		/// <summary>
		/// Collection of SearchSetting by column SearchEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SearchSetting">See more about the SearchSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SearchSetting.SearchEntityId))]
		public virtual List<SearchSetting> CollectionOfSearchSettingBySearchEntity { get; set; }

		/// <summary>
		/// Collection of VwCopilotRequest by column IntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotRequest">See more about the VwCopilotRequest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotRequest.IntentId))]
		public virtual List<VwCopilotRequest> CollectionOfVwCopilotRequestByIntent { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionEx by column BoundedIntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx">See more about the VwCopilotSessionEx model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx.BoundedIntentId))]
		public virtual List<VwCopilotSessionEx> CollectionOfVwCopilotSessionExByBoundedIntent { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionEx by column CurrentIntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx">See more about the VwCopilotSessionEx model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx.CurrentIntentId))]
		public virtual List<VwCopilotSessionEx> CollectionOfVwCopilotSessionExByCurrentIntent { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionEx by column RootIntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx">See more about the VwCopilotSessionEx model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx.RootIntentId))]
		public virtual List<VwCopilotSessionEx> CollectionOfVwCopilotSessionExByRootIntent { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionIntent by column IntentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionIntent">See more about the VwCopilotSessionIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionIntent.IntentId))]
		public virtual List<VwCopilotSessionIntent> CollectionOfVwCopilotSessionIntentByIntent { get; set; }

		/// <summary>
		/// Collection of VwIsolatedRecord by column EntitySchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwIsolatedRecord">See more about the VwIsolatedRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwIsolatedRecord.EntitySchemaId))]
		public virtual List<VwIsolatedRecord> CollectionOfVwIsolatedRecordByEntitySchema { get; set; }

		/// <summary>
		/// Collection of VwSysLookup by column SysEntitySchemaUId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysLookup">See more about the VwSysLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysLookup.SysEntitySchemaUId))]
		public virtual List<VwSysLookup> CollectionOfVwSysLookupBySysEntitySchemaU { get; set; }

		/// <summary>
		/// Collection of VwSysLookup by column SysGridPageSchemaUId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysLookup">See more about the VwSysLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysLookup.SysGridPageSchemaUId))]
		public virtual List<VwSysLookup> CollectionOfVwSysLookupBySysGridPageSchemaU { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
