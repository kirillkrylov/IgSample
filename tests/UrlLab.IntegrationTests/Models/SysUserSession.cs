#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysUserSession")]
	public class SysUserSession: BaseModel {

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

		[SchemaProperty("SysUser")]
		public Guid SysUserId { get; set; }

		[LookupProperty("SysUser")]
		public virtual SysAdminUnit SysUser { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SessionId")]
		public string SessionId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SessionStartDate")]
		public DateTime SessionStartDate { get; set; }

		[SchemaProperty("SessionEndDate")]
		public DateTime SessionEndDate { get; set; }

		[SchemaProperty("SessionEndMethod")]
		public int SessionEndMethod { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ClientIP")]
		public string ClientIP { get; set; }

		[SchemaProperty("Agent")]
		public string Agent { get; set; }

		[SchemaProperty("OAuthClientApp")]
		public Guid OAuthClientAppId { get; set; }

		[LookupProperty("OAuthClientApp")]
		public virtual OAuthClientApp OAuthClientApp { get; set; }

		[SchemaProperty("ExternalAccess")]
		public Guid ExternalAccessId { get; set; }

		[LookupProperty("ExternalAccess")]
		public virtual ExternalAccess ExternalAccess { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
