#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModule")]
	public class SysModule: BaseModel {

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
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("SysModuleEntity")]
		public Guid SysModuleEntityId { get; set; }

		[LookupProperty("SysModuleEntity")]
		public virtual SysModuleEntity SysModuleEntity { get; set; }

		[SchemaProperty("Image16")]
		public string Image16 { get; set; }

		[SchemaProperty("Image20")]
		public string Image20 { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("FolderMode")]
		public Guid FolderModeId { get; set; }

		[LookupProperty("FolderMode")]
		public virtual SysModuleFolderMode FolderMode { get; set; }

		[SchemaProperty("GlobalSearchAvailable")]
		public bool GlobalSearchAvailable { get; set; }

		[SchemaProperty("HasAnalytics")]
		public bool HasAnalytics { get; set; }

		[SchemaProperty("HasActions")]
		public bool HasActions { get; set; }

		[SchemaProperty("HasRecent")]
		public bool HasRecent { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HelpContextId")]
		public string HelpContextId { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ModuleHeader")]
		public string ModuleHeader { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Attribute")]
		public string Attribute { get; set; }

		[SchemaProperty("SysPageSchemaUId")]
		public Guid SysPageSchemaUId { get; set; }

		[SchemaProperty("CardSchemaUId")]
		public Guid CardSchemaUId { get; set; }

		[SchemaProperty("SectionModuleSchemaUId")]
		public Guid SectionModuleSchemaUId { get; set; }

		[SchemaProperty("SectionSchemaUId")]
		public Guid SectionSchemaUId { get; set; }

		[SchemaProperty("CardModuleUId")]
		public Guid CardModuleUId { get; set; }

		[SchemaProperty("TypeColumnValue")]
		public Guid TypeColumnValue { get; set; }

		[SchemaProperty("Image32")]
		public string Image32Id { get; set; }

		[LookupProperty("Image32")]
		public virtual SysImage Image32 { get; set; }

		[SchemaProperty("Logo")]
		public string LogoId { get; set; }

		[LookupProperty("Logo")]
		public virtual SysImage Logo { get; set; }

		[SchemaProperty("SysModuleVisa")]
		public Guid SysModuleVisaId { get; set; }

		[LookupProperty("SysModuleVisa")]
		public virtual SysModuleVisa SysModuleVisa { get; set; }

		[SchemaProperty("IsSystem")]
		public bool IsSystem { get; set; }

		[SchemaProperty("Type")]
		public int Type { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		/// <summary>
		/// Icon background
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("IconBackground")]
		public string IconBackground { get; set; }

		[SchemaProperty("MobileSectionSchemaUId")]
		public Guid MobileSectionSchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of MessageNotifierBySection by column SectionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageNotifierBySection">See more about the MessageNotifierBySection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageNotifierBySection.SectionId))]
		public virtual List<MessageNotifierBySection> CollectionOfMessageNotifierBySectionBySection { get; set; }

		/// <summary>
		/// Collection of MessagePublisherBySection by column SectionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessagePublisherBySection">See more about the MessagePublisherBySection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessagePublisherBySection.SectionId))]
		public virtual List<MessagePublisherBySection> CollectionOfMessagePublisherBySectionBySection { get; set; }

		/// <summary>
		/// Collection of ProcessInModules by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessInModules">See more about the ProcessInModules model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessInModules.SysModuleId))]
		public virtual List<ProcessInModules> CollectionOfProcessInModulesBySysModule { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column HomePageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.HomePageId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByHomePage { get; set; }

		/// <summary>
		/// Collection of SysDashboard by column SectionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDashboard">See more about the SysDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDashboard.SectionId))]
		public virtual List<SysDashboard> CollectionOfSysDashboardBySection { get; set; }

		/// <summary>
		/// Collection of SysModuleAction by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAction">See more about the SysModuleAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAction.SysModuleId))]
		public virtual List<SysModuleAction> CollectionOfSysModuleActionBySysModule { get; set; }

		/// <summary>
		/// Collection of SysModuleAnalyticsReport by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReport">See more about the SysModuleAnalyticsReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReport.SysModuleId))]
		public virtual List<SysModuleAnalyticsReport> CollectionOfSysModuleAnalyticsReportBySysModule { get; set; }

		/// <summary>
		/// Collection of SysModuleDetail by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetail">See more about the SysModuleDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetail.SysModuleId))]
		public virtual List<SysModuleDetail> CollectionOfSysModuleDetailBySysModule { get; set; }

		/// <summary>
		/// Collection of SysModuleInSysModuleFolder by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder">See more about the SysModuleInSysModuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder.SysModuleId))]
		public virtual List<SysModuleInSysModuleFolder> CollectionOfSysModuleInSysModuleFolderBySysModule { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplace by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplace">See more about the SysModuleInWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplace.SysModuleId))]
		public virtual List<SysModuleInWorkplace> CollectionOfSysModuleInWorkplaceBySysModule { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplaceByUIType by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType">See more about the SysModuleInWorkplaceByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType.SysModuleId))]
		public virtual List<SysModuleInWorkplaceByUIType> CollectionOfSysModuleInWorkplaceByUITypeBySysModule { get; set; }

		/// <summary>
		/// Collection of SysModuleLczOld by column RecordId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleLczOld">See more about the SysModuleLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleLczOld.RecordId))]
		public virtual List<SysModuleLczOld> CollectionOfSysModuleLczOldByRecord { get; set; }

		/// <summary>
		/// Collection of SysModulePrimaryGrid by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModulePrimaryGrid">See more about the SysModulePrimaryGrid model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModulePrimaryGrid.SysModuleId))]
		public virtual List<SysModulePrimaryGrid> CollectionOfSysModulePrimaryGridBySysModule { get; set; }

		/// <summary>
		/// Collection of SysModuleReport by column SysModuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReport">See more about the SysModuleReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReport.SysModuleId))]
		public virtual List<SysModuleReport> CollectionOfSysModuleReportBySysModule { get; set; }

		/// <summary>
		/// Collection of SysWidgetDashboard by column SectionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysWidgetDashboard">See more about the SysWidgetDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysWidgetDashboard.SectionId))]
		public virtual List<SysWidgetDashboard> CollectionOfSysWidgetDashboardBySection { get; set; }

		/// <summary>
		/// Collection of VwSSPSysAdminUnit by column HomePageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit">See more about the VwSSPSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit.HomePageId))]
		public virtual List<VwSSPSysAdminUnit> CollectionOfVwSSPSysAdminUnitByHomePage { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column HomePageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.HomePageId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByHomePage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
