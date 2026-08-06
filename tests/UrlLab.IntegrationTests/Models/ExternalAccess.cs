#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ExternalAccess")]
	public class ExternalAccess: BaseModel {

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("AccessReason")]
		public string AccessReason { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("DueDate")]
		public DateTime DueDate { get; set; }

		[SchemaProperty("Grantor")]
		public Guid GrantorId { get; set; }

		[LookupProperty("Grantor")]
		public virtual Contact Grantor { get; set; }

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		[SchemaProperty("IsDataIsolationEnabled")]
		public bool IsDataIsolationEnabled { get; set; }

		[SchemaProperty("IsSystemOperationsRestricted")]
		public bool IsSystemOperationsRestricted { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ExternalAccessClient")]
		public Guid ExternalAccessClientId { get; set; }

		[LookupProperty("ExternalAccessClient")]
		public virtual ExternalAccessClient ExternalAccessClient { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ExternalAccessFile by column ExternalAccessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFile">See more about the ExternalAccessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFile.ExternalAccessId))]
		public virtual List<ExternalAccessFile> CollectionOfExternalAccessFileByExternalAccess { get; set; }

		/// <summary>
		/// Collection of ExternalAccessInFolder by column ExternalAccessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessInFolder">See more about the ExternalAccessInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessInFolder.ExternalAccessId))]
		public virtual List<ExternalAccessInFolder> CollectionOfExternalAccessInFolderByExternalAccess { get; set; }

		/// <summary>
		/// Collection of ExternalAccessInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessInTag">See more about the ExternalAccessInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessInTag.EntityId))]
		public virtual List<ExternalAccessInTag> CollectionOfExternalAccessInTagByEntity { get; set; }

		/// <summary>
		/// Collection of SysIsolatedRecord by column ExternalAccessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysIsolatedRecord">See more about the SysIsolatedRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysIsolatedRecord.ExternalAccessId))]
		public virtual List<SysIsolatedRecord> CollectionOfSysIsolatedRecordByExternalAccess { get; set; }

		/// <summary>
		/// Collection of SysUserSession by column ExternalAccessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserSession">See more about the SysUserSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserSession.ExternalAccessId))]
		public virtual List<SysUserSession> CollectionOfSysUserSessionByExternalAccess { get; set; }

		/// <summary>
		/// Collection of VwIsolatedRecord by column ExternalAccessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwIsolatedRecord">See more about the VwIsolatedRecord model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwIsolatedRecord.ExternalAccessId))]
		public virtual List<VwIsolatedRecord> CollectionOfVwIsolatedRecordByExternalAccess { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
