#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SyncErrorMessage")]
	public class SyncErrorMessage: BaseModel {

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
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UserMessage")]
		public string UserMessage { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Action")]
		public string Action { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of MailboxSyncSettings by column ErrorCodeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSyncSettings">See more about the MailboxSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSyncSettings.ErrorCodeId))]
		public virtual List<MailboxSyncSettings> CollectionOfMailboxSyncSettingsByErrorCode { get; set; }

		/// <summary>
		/// Collection of MailboxSyncSettings by column WarningCodeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSyncSettings">See more about the MailboxSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSyncSettings.WarningCodeId))]
		public virtual List<MailboxSyncSettings> CollectionOfMailboxSyncSettingsByWarningCode { get; set; }

		/// <summary>
		/// Collection of SyncErrorHandler by column ErrorCodeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SyncErrorHandler">See more about the SyncErrorHandler model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SyncErrorHandler.ErrorCodeId))]
		public virtual List<SyncErrorHandler> CollectionOfSyncErrorHandlerByErrorCode { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
