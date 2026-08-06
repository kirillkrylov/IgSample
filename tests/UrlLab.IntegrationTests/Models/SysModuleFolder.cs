#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleFolder")]
	public class SysModuleFolder: BaseModel {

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

		[SchemaProperty("Image")]
		public string Image { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Position")]
		public int Position { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual City Parent { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Location")]
		public string Location { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysModuleFolderLczOld by column RecordId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleFolderLczOld">See more about the SysModuleFolderLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleFolderLczOld.RecordId))]
		public virtual List<SysModuleFolderLczOld> CollectionOfSysModuleFolderLczOldByRecord { get; set; }

		/// <summary>
		/// Collection of SysModuleInSysModuleFolder by column SubSysModuleFolderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder">See more about the SysModuleInSysModuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder.SubSysModuleFolderId))]
		public virtual List<SysModuleInSysModuleFolder> CollectionOfSysModuleInSysModuleFolderBySubSysModuleFolder { get; set; }

		/// <summary>
		/// Collection of SysModuleInSysModuleFolder by column SysModuleFolderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder">See more about the SysModuleInSysModuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInSysModuleFolder.SysModuleFolderId))]
		public virtual List<SysModuleInSysModuleFolder> CollectionOfSysModuleInSysModuleFolderBySysModuleFolder { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
