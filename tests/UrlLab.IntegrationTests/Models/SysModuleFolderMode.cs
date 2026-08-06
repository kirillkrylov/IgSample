#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleFolderMode")]
	public class SysModuleFolderMode: BaseModel {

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

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Portal_SysModule by column FolderModeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Portal_SysModule">See more about the Portal_SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Portal_SysModule.FolderModeId))]
		public virtual List<Portal_SysModule> CollectionOfPortal_SysModuleByFolderMode { get; set; }

		/// <summary>
		/// Collection of SysModule by column FolderModeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModule">See more about the SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModule.FolderModeId))]
		public virtual List<SysModule> CollectionOfSysModuleByFolderMode { get; set; }

		/// <summary>
		/// Collection of SysModuleByUIType by column FolderModeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleByUIType">See more about the SysModuleByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleByUIType.FolderModeId))]
		public virtual List<SysModuleByUIType> CollectionOfSysModuleByUITypeByFolderMode { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
