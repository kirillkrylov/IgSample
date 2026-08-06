#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("PackageCompilationState")]
	public class PackageCompilationState: BaseModel {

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

		[SchemaProperty("PackageUId")]
		public Guid PackageUId { get; set; }

		[SchemaProperty("RequiresRestore")]
		public bool RequiresRestore { get; set; }

		[SchemaProperty("NeedCompile")]
		public bool NeedCompile { get; set; }

		[SchemaProperty("NeedCompileDependentPackages")]
		public bool NeedCompileDependentPackages { get; set; }

		[SchemaProperty("NeedDownloadPackageSourceCode")]
		public bool NeedDownloadPackageSourceCode { get; set; }

		[SchemaProperty("NeedRegeneratePackagesCsproj")]
		public bool NeedRegeneratePackagesCsproj { get; set; }

		[SchemaProperty("NeedCompileOData")]
		public bool NeedCompileOData { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
