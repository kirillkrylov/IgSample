#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysPluginPackage")]
	public class SysPluginPackage: BaseModel {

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

		[SchemaProperty("SysPackageUId")]
		public Guid SysPackageUId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysPluginPackageStatus")]
		public Guid SysPluginPackageStatusId { get; set; }

		[LookupProperty("SysPluginPackageStatus")]
		public virtual SysPluginPackageStatus SysPluginPackageStatus { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysPluginPackageDeps by column SysPluginPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageDeps">See more about the SysPluginPackageDeps model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageDeps.SysPluginPackageId))]
		public virtual List<SysPluginPackageDeps> CollectionOfSysPluginPackageDepsBySysPluginPackage { get; set; }

		/// <summary>
		/// Collection of SysPluginPackageInApp by column SysPluginPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPluginPackageInApp">See more about the SysPluginPackageInApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPluginPackageInApp.SysPluginPackageId))]
		public virtual List<SysPluginPackageInApp> CollectionOfSysPluginPackageInAppBySysPluginPackage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
