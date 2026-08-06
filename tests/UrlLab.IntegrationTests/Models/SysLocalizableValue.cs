#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysLocalizableValue")]
	public class SysLocalizableValue: BaseModel {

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

		[SchemaProperty("SysPackage")]
		public Guid SysPackageId { get; set; }

		[LookupProperty("SysPackage")]
		public virtual SysPackage SysPackage { get; set; }

		[SchemaProperty("SysSchema")]
		public Guid SysSchemaId { get; set; }

		[LookupProperty("SysSchema")]
		public virtual SysSchema SysSchema { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ResourceManager")]
		public string ResourceManager { get; set; }

		[SchemaProperty("SysCulture")]
		public Guid SysCultureId { get; set; }

		[LookupProperty("SysCulture")]
		public virtual SysCulture SysCulture { get; set; }

		[SchemaProperty("ResourceType")]
		public int ResourceType { get; set; }

		[SchemaProperty("IsChanged")]
		public bool IsChanged { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Key")]
		public string Key { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Value")]
		public string Value { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
