#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysPackageSchemaDataColumn")]
	public class SysPackageSchemaDataColumn: BaseModel {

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

		[SchemaProperty("SysPackageSchemaData")]
		public Guid SysPackageSchemaDataId { get; set; }

		[LookupProperty("SysPackageSchemaData")]
		public virtual SysPackageSchemaData SysPackageSchemaData { get; set; }

		[SchemaProperty("PackageSchemaColumnUId")]
		public Guid PackageSchemaColumnUId { get; set; }

		[SchemaProperty("IsForceUpdate")]
		public bool IsForceUpdate { get; set; }

		[SchemaProperty("IsKey")]
		public bool IsKey { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ColumnName")]
		public string ColumnName { get; set; }

		[SchemaProperty("DataValueTypeUId")]
		public Guid DataValueTypeUId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
