#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysLic")]
	public class SysLic: BaseModel {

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

		[SchemaProperty("SysLicPackage")]
		public Guid SysLicPackageId { get; set; }

		[LookupProperty("SysLicPackage")]
		public virtual SysLicPackage SysLicPackage { get; set; }

		[SchemaProperty("Count")]
		public int Count { get; set; }

		[SchemaProperty("DueDate")]
		public DateTime DueDate { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Key")]
		public string Key { get; set; }

		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[SchemaProperty("LicType")]
		public string LicType { get; set; }

		[SchemaProperty("SSPSchemaCount")]
		public int SSPSchemaCount { get; set; }

		[SchemaProperty("SSPAdministratedSchemaCount")]
		public int SSPAdministratedSchemaCount { get; set; }

		[SchemaProperty("SSPCustomEntityCount")]
		public int SSPCustomEntityCount { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LicVersion")]
		public string LicVersion { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
