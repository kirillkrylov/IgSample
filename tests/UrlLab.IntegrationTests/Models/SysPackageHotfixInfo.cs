#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysPackageHotfixInfo")]
	public class SysPackageHotfixInfo: BaseModel {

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
		[SchemaProperty("Package")]
		public Guid PackageId { get; set; }

		[LookupProperty("Package")]
		public virtual SysPackage Package { get; set; }

		[SchemaProperty("IsUnderHotfix")]
		public bool IsUnderHotfix { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EndDate")]
		public DateTime EndDate { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("OriginalInstallType")]
		public int OriginalInstallType { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("OriginalMaintainer")]
		public string OriginalMaintainer { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
