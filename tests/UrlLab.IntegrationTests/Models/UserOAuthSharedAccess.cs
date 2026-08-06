#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("UserOAuthSharedAccess")]
	public class UserOAuthSharedAccess: BaseModel {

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
		[SchemaProperty("OAuthClientApp")]
		public Guid OAuthClientAppId { get; set; }

		[LookupProperty("OAuthClientApp")]
		public virtual OAuthClientApp OAuthClientApp { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysUser")]
		public Guid SysUserId { get; set; }

		[LookupProperty("SysUser")]
		public virtual SysAdminUnit SysUser { get; set; }

		[SchemaProperty("AccessSharedOn")]
		public DateTime AccessSharedOn { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("ConsentGrantedOn")]
		public DateTime ConsentGrantedOn { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
