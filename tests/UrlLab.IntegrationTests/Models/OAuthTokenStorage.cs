#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("OAuthTokenStorage")]
	public class OAuthTokenStorage: BaseModel {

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

		[SchemaProperty("SysUser")]
		public Guid SysUserId { get; set; }

		[LookupProperty("SysUser")]
		public virtual SysAdminUnit SysUser { get; set; }

		[SchemaProperty("OAuthApp")]
		public Guid OAuthAppId { get; set; }

		[LookupProperty("OAuthApp")]
		public virtual OAuthApplications OAuthApp { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UserAppLogin")]
		public string UserAppLogin { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AccessToken")]
		public string AccessToken { get; set; }

		[SchemaProperty("ExpiresOn")]
		public int ExpiresOn { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RefreshToken")]
		public string RefreshToken { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of MailboxSyncSettings by column OAuthTokenStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSyncSettings">See more about the MailboxSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSyncSettings.OAuthTokenStorageId))]
		public virtual List<MailboxSyncSettings> CollectionOfMailboxSyncSettingsByOAuthTokenStorage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
