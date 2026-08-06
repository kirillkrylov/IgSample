#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("TechnicalUsersObjectPermissions")]
	public class TechnicalUsersObjectPermissions: BaseModel {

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

		[SchemaProperty("TechnicalUserId")]
		public Guid TechnicalUserId { get; set; }

		[SchemaProperty("ObjectPermissionsUrl")]
		public string ObjectPermissionsUrl { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Object")]
		public string Object { get; set; }

		[SchemaProperty("CanRead")]
		public bool CanRead { get; set; }

		[SchemaProperty("CanEdit")]
		public bool CanEdit { get; set; }

		[SchemaProperty("CanDelete")]
		public bool CanDelete { get; set; }

		[SchemaProperty("CanAppend")]
		public bool CanAppend { get; set; }

		[SchemaProperty("AdministratedByRecords")]
		public bool AdministratedByRecords { get; set; }

		[SchemaProperty("AdministratedByColumns")]
		public bool AdministratedByColumns { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
