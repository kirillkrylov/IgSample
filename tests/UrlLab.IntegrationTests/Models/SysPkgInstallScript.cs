#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysPkgInstallScript")]
	public class SysPkgInstallScript: BaseModel {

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

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[SchemaProperty("InstallType")]
		public int InstallType { get; set; }

		[SchemaProperty("SysSchema")]
		public Guid SysSchemaId { get; set; }

		[LookupProperty("SysSchema")]
		public virtual SysSchema SysSchema { get; set; }

		[SchemaProperty("SysPackage")]
		public Guid SysPackageId { get; set; }

		[LookupProperty("SysPackage")]
		public virtual SysPackage SysPackage { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
