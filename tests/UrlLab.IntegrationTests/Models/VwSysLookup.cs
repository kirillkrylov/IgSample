#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysLookup")]
	public class VwSysLookup: BaseModel {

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

		[SchemaProperty("SysFolder")]
		public Guid SysFolderId { get; set; }

		[LookupProperty("SysFolder")]
		public virtual SysLookupFolder SysFolder { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("IsSimple")]
		public bool IsSimple { get; set; }

		[SchemaProperty("IsSystem")]
		public bool IsSystem { get; set; }

		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		[SchemaProperty("SysEditPageSchemaUId")]
		public Guid SysEditPageSchemaUId { get; set; }

		[SchemaProperty("SysGridPageSchemaU")]
		public Guid SysGridPageSchemaUId { get; set; }

		[LookupProperty("SysGridPageSchemaU")]
		public virtual VwSysSchemaInfo SysGridPageSchemaU { get; set; }

		[SchemaProperty("SysEntitySchemaU")]
		public Guid SysEntitySchemaUId { get; set; }

		[LookupProperty("SysEntitySchemaU")]
		public virtual VwSysSchemaInfo SysEntitySchemaU { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
