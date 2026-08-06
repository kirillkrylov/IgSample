#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysAdminOperation")]
	public class SysAdminOperation: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("SysFolder")]
		public Guid SysFolderId { get; set; }

		[LookupProperty("SysFolder")]
		public virtual SysAdminOperationFolder SysFolder { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("UseSystemOperationRestrictions")]
		public bool UseSystemOperationRestrictions { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysAdminOperationGrantee by column SysAdminOperationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationGrantee">See more about the SysAdminOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationGrantee.SysAdminOperationId))]
		public virtual List<SysAdminOperationGrantee> CollectionOfSysAdminOperationGranteeBySysAdminOperation { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationInFolder by column SysAdminOperationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationInFolder">See more about the SysAdminOperationInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationInFolder.SysAdminOperationId))]
		public virtual List<SysAdminOperationInFolder> CollectionOfSysAdminOperationInFolderBySysAdminOperation { get; set; }

		/// <summary>
		/// Collection of SysEntityRightByAdminOperation by column SysAdminOperationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityRightByAdminOperation">See more about the SysEntityRightByAdminOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityRightByAdminOperation.SysAdminOperationId))]
		public virtual List<SysEntityRightByAdminOperation> CollectionOfSysEntityRightByAdminOperationBySysAdminOperation { get; set; }

		/// <summary>
		/// Collection of VwSysAdminOperationGrantee by column SysAdminOperationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminOperationGrantee">See more about the VwSysAdminOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminOperationGrantee.SysAdminOperationId))]
		public virtual List<VwSysAdminOperationGrantee> CollectionOfVwSysAdminOperationGranteeBySysAdminOperation { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
