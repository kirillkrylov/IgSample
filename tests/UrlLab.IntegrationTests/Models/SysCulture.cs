#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysCulture")]
	public class SysCulture: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("Image")]
		public string ImageId { get; set; }

		[LookupProperty("Image")]
		public virtual SysImage Image { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("Index")]
		public int Index { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Language")]
		public Guid LanguageId { get; set; }

		[LookupProperty("Language")]
		public virtual SysLanguage Language { get; set; }

		[SchemaProperty("Default")]
		public bool Default { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of BaseLczEntity by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseLczEntity">See more about the BaseLczEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseLczEntity.SysCultureId))]
		public virtual List<BaseLczEntity> CollectionOfBaseLczEntityBySysCulture { get; set; }

		/// <summary>
		/// Collection of MainParamLczOld by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MainParamLczOld">See more about the MainParamLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MainParamLczOld.SysCultureId))]
		public virtual List<MainParamLczOld> CollectionOfMainParamLczOldBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.SysCultureId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysClientUnitSchemaSource by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaSource">See more about the SysClientUnitSchemaSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysClientUnitSchemaSource.SysCultureId))]
		public virtual List<SysClientUnitSchemaSource> CollectionOfSysClientUnitSchemaSourceBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysDataLocalizableValue by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataLocalizableValue">See more about the SysDataLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataLocalizableValue.SysCultureId))]
		public virtual List<SysDataLocalizableValue> CollectionOfSysDataLocalizableValueBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysDataLocalizableValueChecksum by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataLocalizableValueChecksum">See more about the SysDataLocalizableValueChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataLocalizableValueChecksum.SysCultureId))]
		public virtual List<SysDataLocalizableValueChecksum> CollectionOfSysDataLocalizableValueChecksumBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysLocalizableValue by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLocalizableValue">See more about the SysLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLocalizableValue.SysCultureId))]
		public virtual List<SysLocalizableValue> CollectionOfSysLocalizableValueBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysModuleActionLczOld by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleActionLczOld">See more about the SysModuleActionLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleActionLczOld.SysCultureId))]
		public virtual List<SysModuleActionLczOld> CollectionOfSysModuleActionLczOldBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysModuleAnalyticsReportLczOld by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReportLczOld">See more about the SysModuleAnalyticsReportLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReportLczOld.SysCultureId))]
		public virtual List<SysModuleAnalyticsReportLczOld> CollectionOfSysModuleAnalyticsReportLczOldBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysModuleDetailLczOld by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleDetailLczOld">See more about the SysModuleDetailLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleDetailLczOld.SysCultureId))]
		public virtual List<SysModuleDetailLczOld> CollectionOfSysModuleDetailLczOldBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysModuleEditLczOld by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditLczOld">See more about the SysModuleEditLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditLczOld.SysCultureId))]
		public virtual List<SysModuleEditLczOld> CollectionOfSysModuleEditLczOldBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysModuleFolderLczOld by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleFolderLczOld">See more about the SysModuleFolderLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleFolderLczOld.SysCultureId))]
		public virtual List<SysModuleFolderLczOld> CollectionOfSysModuleFolderLczOldBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysModuleLczOld by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleLczOld">See more about the SysModuleLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleLczOld.SysCultureId))]
		public virtual List<SysModuleLczOld> CollectionOfSysModuleLczOldBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysModuleReportLczOld by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportLczOld">See more about the SysModuleReportLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportLczOld.SysCultureId))]
		public virtual List<SysModuleReportLczOld> CollectionOfSysModuleReportLczOldBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysPackageDataLcz by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageDataLcz">See more about the SysPackageDataLcz model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageDataLcz.SysCultureId))]
		public virtual List<SysPackageDataLcz> CollectionOfSysPackageDataLczBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysPackageResourceChecksum by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum">See more about the SysPackageResourceChecksum model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageResourceChecksum.SysCultureId))]
		public virtual List<SysPackageResourceChecksum> CollectionOfSysPackageResourceChecksumBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysProfileData by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProfileData">See more about the SysProfileData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProfileData.SysCultureId))]
		public virtual List<SysProfileData> CollectionOfSysProfileDataBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysUserLevelLocalizableValue by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelLocalizableValue">See more about the SysUserLevelLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelLocalizableValue.SysCultureId))]
		public virtual List<SysUserLevelLocalizableValue> CollectionOfSysUserLevelLocalizableValueBySysCulture { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaClientSource by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaClientSource">See more about the SysUserLevelSchemaClientSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaClientSource.SysCultureId))]
		public virtual List<SysUserLevelSchemaClientSource> CollectionOfSysUserLevelSchemaClientSourceBySysCulture { get; set; }

		/// <summary>
		/// Collection of TranslationStatus by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TranslationStatus">See more about the TranslationStatus model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TranslationStatus.SysCultureId))]
		public virtual List<TranslationStatus> CollectionOfTranslationStatusBySysCulture { get; set; }

		/// <summary>
		/// Collection of VwSspAdminUnit by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSspAdminUnit">See more about the VwSspAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSspAdminUnit.SysCultureId))]
		public virtual List<VwSspAdminUnit> CollectionOfVwSspAdminUnitBySysCulture { get; set; }

		/// <summary>
		/// Collection of VwSSPSysAdminUnit by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit">See more about the VwSSPSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSSPSysAdminUnit.SysCultureId))]
		public virtual List<VwSSPSysAdminUnit> CollectionOfVwSSPSysAdminUnitBySysCulture { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.SysCultureId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitBySysCulture { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
