#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ApplicationPage")]
	public class ApplicationPage: BaseModel {

		#region Schema Columns

		[SchemaProperty("PackageUId")]
		public Guid PackageUId { get; set; }

		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[SchemaProperty("ModifiedOn")]
		public DateTime ModifiedOn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Application")]
		public Guid ApplicationId { get; set; }

		[LookupProperty("Application")]
		public virtual SysInstalledApp Application { get; set; }

		[SchemaProperty("PreviewImage")]
		public Guid PreviewImageId { get; set; }

		[LookupProperty("PreviewImage")]
		public virtual SysImage PreviewImage { get; set; }

		[SchemaProperty("SchemaType")]
		public int SchemaType { get; set; }

		[SchemaProperty("Package")]
		public Guid PackageId { get; set; }

		[LookupProperty("Package")]
		public virtual SysPackage Package { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
