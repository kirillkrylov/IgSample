#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleEditDetailParentAssc")]
	public class SysModuleEditDetailParentAssc: BaseModel {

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

		[SchemaProperty("SysModuleEditDetail")]
		public Guid SysModuleEditDetailId { get; set; }

		[LookupProperty("SysModuleEditDetail")]
		public virtual SysModuleEditDetail SysModuleEditDetail { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ColumnMetaPath")]
		public string ColumnMetaPath { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ParentColumnMetaPath")]
		public string ParentColumnMetaPath { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysParentAssociationType")]
		public Guid SysParentAssociationTypeId { get; set; }

		[LookupProperty("SysParentAssociationType")]
		public virtual SysParentAssociationType SysParentAssociationType { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ColumnCaption")]
		public string ColumnCaption { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ParentColumnCaption")]
		public string ParentColumnCaption { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
