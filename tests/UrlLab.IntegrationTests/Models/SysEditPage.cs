#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysEditPage")]
	public class SysEditPage: BaseModel {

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

		[SchemaProperty("SysPageSchema")]
		public Guid SysPageSchemaId { get; set; }

		[LookupProperty("SysPageSchema")]
		public virtual SysSchema SysPageSchema { get; set; }

		[SchemaProperty("SysGridPage")]
		public Guid SysGridPageId { get; set; }

		[LookupProperty("SysGridPage")]
		public virtual SysGridPage SysGridPage { get; set; }

		[SchemaProperty("SysEntitySchema")]
		public Guid SysEntitySchemaId { get; set; }

		[LookupProperty("SysEntitySchema")]
		public virtual SysSchema SysEntitySchema { get; set; }

		[SchemaProperty("TypeColumnValue")]
		public Guid TypeColumnValue { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
