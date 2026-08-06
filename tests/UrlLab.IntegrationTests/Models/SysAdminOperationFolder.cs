#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysAdminOperationFolder")]
	public class SysAdminOperationFolder: BaseModel {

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

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual SysAdminOperationFolder Parent { get; set; }

		[SchemaProperty("FolderType")]
		public Guid FolderTypeId { get; set; }

		[LookupProperty("FolderType")]
		public virtual FolderType FolderType { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("OptimizationType")]
		public int OptimizationType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysAdminOperation by column SysFolderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperation">See more about the SysAdminOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperation.SysFolderId))]
		public virtual List<SysAdminOperation> CollectionOfSysAdminOperationBySysFolder { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationFolder by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationFolder">See more about the SysAdminOperationFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationFolder.ParentId))]
		public virtual List<SysAdminOperationFolder> CollectionOfSysAdminOperationFolderByParent { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationInFolder by column FolderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationInFolder">See more about the SysAdminOperationInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationInFolder.FolderId))]
		public virtual List<SysAdminOperationInFolder> CollectionOfSysAdminOperationInFolderByFolder { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
