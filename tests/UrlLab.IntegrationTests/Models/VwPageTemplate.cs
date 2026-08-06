#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwPageTemplate")]
	public class VwPageTemplate: BaseModel {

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
		[SchemaProperty("PageSchemaUId")]
		public Guid PageSchemaUId { get; set; }

		[SchemaProperty("PreviewImage")]
		public string PreviewImageId { get; set; }

		[LookupProperty("PreviewImage")]
		public virtual SysImage PreviewImage { get; set; }

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[SchemaProperty("PageSchemaName")]
		public string PageSchemaName { get; set; }

		[SchemaProperty("SchemaCaption")]
		public string SchemaCaption { get; set; }

		[SchemaProperty("SchemaDescription")]
		public string SchemaDescription { get; set; }

		[SchemaProperty("SysSchemaId")]
		public Guid SysSchemaId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
