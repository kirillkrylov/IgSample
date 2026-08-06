#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysDcmLib")]
	public class VwSysDcmLib: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("PackageUId")]
		public Guid PackageUId { get; set; }

		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		[SchemaProperty("StageColumnUId")]
		public Guid StageColumnUId { get; set; }

		[SchemaProperty("EntitySchemaUId")]
		public Guid EntitySchemaUId { get; set; }

		/// <summary>
		/// Is Case Active
		/// </summary>
		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Filters")]
		public string Filters { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual SysSchema Parent { get; set; }

		[SchemaProperty("IsLocked")]
		public bool IsLocked { get; set; }

		[SchemaProperty("ExtendParent")]
		public bool ExtendParent { get; set; }

		[SchemaProperty("Package")]
		public Guid PackageId { get; set; }

		[LookupProperty("Package")]
		public virtual SysPackage Package { get; set; }

		[SchemaProperty("Version")]
		public int Version { get; set; }

		[SchemaProperty("VersionParentId")]
		public Guid VersionParentId { get; set; }

		[SchemaProperty("VersionParentUId")]
		public Guid VersionParentUId { get; set; }

		[SchemaProperty("IsActiveVersion")]
		public bool IsActiveVersion { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
