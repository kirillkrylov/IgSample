#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("OAuthDelegationGrant")]
	public class OAuthDelegationGrant: BaseModel {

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
		[SchemaProperty("SysUser")]
		public Guid SysUserId { get; set; }

		[LookupProperty("SysUser")]
		public virtual SysAdminUnit SysUser { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("OAuthClientApp")]
		public Guid OAuthClientAppId { get; set; }

		[LookupProperty("OAuthClientApp")]
		public virtual OAuthClientApp OAuthClientApp { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RunId")]
		public string RunId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("CallerOAuthClientApp")]
		public Guid CallerOAuthClientAppId { get; set; }

		[LookupProperty("CallerOAuthClientApp")]
		public virtual OAuthClientApp CallerOAuthClientApp { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("IssuedAt")]
		public DateTime IssuedAt { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ExpiresAt")]
		public DateTime ExpiresAt { get; set; }

		[SchemaProperty("RevokedAt")]
		public DateTime RevokedAt { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AccessTokenJti")]
		public string AccessTokenJti { get; set; }

		[SchemaProperty("Scope")]
		public string Scope { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
