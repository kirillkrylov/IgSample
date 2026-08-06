#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleGridEditPage")]
	public class SysModuleGridEditPage: BaseModel {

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

		[SchemaProperty("TypeColumnValue")]
		public Guid TypeColumnValue { get; set; }

		[SchemaProperty("SysModuleGridPage")]
		public Guid SysModuleGridPageId { get; set; }

		[LookupProperty("SysModuleGridPage")]
		public virtual SysSchema SysModuleGridPage { get; set; }

		[SchemaProperty("SysEditPageSchema")]
		public Guid SysEditPageSchemaId { get; set; }

		[LookupProperty("SysEditPageSchema")]
		public virtual SysSchema SysEditPageSchema { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysModuleGridPageUId")]
		public Guid SysModuleGridPageUId { get; set; }

		[SchemaProperty("SysEditPageSchemaUId")]
		public Guid SysEditPageSchemaUId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
