#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysInstalledApp")]
	public class SysInstalledApp: BaseModel {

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

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Maintainer")]
		public string Maintainer { get; set; }

		[SchemaProperty("InstallDate")]
		public DateTime InstallDate { get; set; }

		[SchemaProperty("LastUpdate")]
		public DateTime LastUpdate { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MarketplaceLink")]
		public string MarketplaceLink { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HelpLink")]
		public string HelpLink { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FileLink")]
		public string FileLink { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SupportEmail")]
		public string SupportEmail { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("OrderLink")]
		public string OrderLink { get; set; }

		[SchemaProperty("SysInstalledAppStatus")]
		public Guid SysInstalledAppStatusId { get; set; }

		[LookupProperty("SysInstalledAppStatus")]
		public virtual SysInstalledAppStatus SysInstalledAppStatus { get; set; }

		/// <summary>
		/// Code of the application icon background color
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("IconBackground")]
		public string IconBackground { get; set; }

		[SchemaProperty("SysAppIcon")]
		public Guid SysAppIconId { get; set; }

		[LookupProperty("SysAppIcon")]
		public virtual SysAppIcons SysAppIcon { get; set; }

		[SchemaProperty("IsDeleteDeny")]
		public bool IsDeleteDeny { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Checksum")]
		public string Checksum { get; set; }

		[SchemaProperty("NeedUpdate")]
		public bool NeedUpdate { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("VersionForUpdate")]
		public string VersionForUpdate { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Version")]
		public string Version { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MarketplaceAppId")]
		public string MarketplaceAppId { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RunParams")]
		public string RunParams { get; set; }

		[SchemaProperty("RunType")]
		public Guid RunTypeId { get; set; }

		[LookupProperty("RunType")]
		public virtual SysInstalledAppRunType RunType { get; set; }

		[SchemaProperty("IsHidden")]
		public bool IsHidden { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RequiredPlatformVersion")]
		public string RequiredPlatformVersion { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ApplicationCreatioAi by column ApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationCreatioAi">See more about the ApplicationCreatioAi model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationCreatioAi.ApplicationId))]
		public virtual List<ApplicationCreatioAi> CollectionOfApplicationCreatioAiByApplication { get; set; }

		/// <summary>
		/// Collection of ApplicationEntity by column ApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationEntity">See more about the ApplicationEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationEntity.ApplicationId))]
		public virtual List<ApplicationEntity> CollectionOfApplicationEntityByApplication { get; set; }

		/// <summary>
		/// Collection of ApplicationPage by column ApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationPage">See more about the ApplicationPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationPage.ApplicationId))]
		public virtual List<ApplicationPage> CollectionOfApplicationPageByApplication { get; set; }

		/// <summary>
		/// Collection of ApplicationProcess by column ApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationProcess">See more about the ApplicationProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationProcess.ApplicationId))]
		public virtual List<ApplicationProcess> CollectionOfApplicationProcessByApplication { get; set; }

		/// <summary>
		/// Collection of ApplicationSchema by column ApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationSchema">See more about the ApplicationSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationSchema.ApplicationId))]
		public virtual List<ApplicationSchema> CollectionOfApplicationSchemaByApplication { get; set; }

		/// <summary>
		/// Collection of ApplicationService by column ApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationService">See more about the ApplicationService model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationService.ApplicationId))]
		public virtual List<ApplicationService> CollectionOfApplicationServiceByApplication { get; set; }

		/// <summary>
		/// Collection of InstalledAppStartupOption by column InstalledAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.InstalledAppStartupOption">See more about the InstalledAppStartupOption model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.InstalledAppStartupOption.InstalledAppId))]
		public virtual List<InstalledAppStartupOption> CollectionOfInstalledAppStartupOptionByInstalledApp { get; set; }

		/// <summary>
		/// Collection of SysAppDependency by column DependOnApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppDependency">See more about the SysAppDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppDependency.DependOnApplicationId))]
		public virtual List<SysAppDependency> CollectionOfSysAppDependencyByDependOnApplication { get; set; }

		/// <summary>
		/// Collection of SysAppDependency by column SysInstalledAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppDependency">See more about the SysAppDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppDependency.SysInstalledAppId))]
		public virtual List<SysAppDependency> CollectionOfSysAppDependencyBySysInstalledApp { get; set; }

		/// <summary>
		/// Collection of SysInactivePackageInApp by column SysInstalledAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInactivePackageInApp">See more about the SysInactivePackageInApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInactivePackageInApp.SysInstalledAppId))]
		public virtual List<SysInactivePackageInApp> CollectionOfSysInactivePackageInAppBySysInstalledApp { get; set; }

		/// <summary>
		/// Collection of SysPackageInInstalledApp by column SysInstalledAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackageInInstalledApp">See more about the SysPackageInInstalledApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackageInInstalledApp.SysInstalledAppId))]
		public virtual List<SysPackageInInstalledApp> CollectionOfSysPackageInInstalledAppBySysInstalledApp { get; set; }

		/// <summary>
		/// Collection of SysPluginPackageInApp by column SysInstalledAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageInApp">See more about the SysPluginPackageInApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageInApp.SysInstalledAppId))]
		public virtual List<SysPluginPackageInApp> CollectionOfSysPluginPackageInAppBySysInstalledApp { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
