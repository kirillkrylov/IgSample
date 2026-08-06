#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysPackageInInstalledApp")]
	public class SysPackageInInstalledApp: BaseModel {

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
		[SchemaProperty("SysPackage")]
		public Guid SysPackageId { get; set; }

		[LookupProperty("SysPackage")]
		public virtual SysPackage SysPackage { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysInstalledApp")]
		public Guid SysInstalledAppId { get; set; }

		[LookupProperty("SysInstalledApp")]
		public virtual SysInstalledApp SysInstalledApp { get; set; }

		[SchemaProperty("Primary")]
		public bool Primary { get; set; }

		[SchemaProperty("Current")]
		public bool Current { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
