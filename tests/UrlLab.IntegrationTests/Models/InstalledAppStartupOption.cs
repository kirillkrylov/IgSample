#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("InstalledAppStartupOption")]
	public class InstalledAppStartupOption: BaseModel {

		#region Schema Columns

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		[SchemaProperty("RunType")]
		public Guid RunTypeId { get; set; }

		[LookupProperty("RunType")]
		public virtual SysInstalledAppRunType RunType { get; set; }

		[SchemaProperty("InstalledApp")]
		public Guid InstalledAppId { get; set; }

		[LookupProperty("InstalledApp")]
		public virtual SysInstalledApp InstalledApp { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
