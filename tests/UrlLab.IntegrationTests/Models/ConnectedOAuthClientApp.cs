#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ConnectedOAuthClientApp")]
	public class ConnectedOAuthClientApp: BaseModel {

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

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("AccessSharedOn")]
		public DateTime AccessSharedOn { get; set; }

		[SchemaProperty("Logo")]
		public string LogoId { get; set; }

		[LookupProperty("Logo")]
		public virtual SysImage Logo { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[Url(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("ApplicationUrl")]
		public string ApplicationUrl { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ClientId")]
		public string ClientId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("SysUser")]
		public Guid SysUserId { get; set; }

		[LookupProperty("SysUser")]
		public virtual SysAdminUnit SysUser { get; set; }

		[SchemaProperty("AccessShared")]
		public bool AccessShared { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
