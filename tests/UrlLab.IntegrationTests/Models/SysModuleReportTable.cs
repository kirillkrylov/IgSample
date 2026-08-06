#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleReportTable")]
	public class SysModuleReportTable: BaseModel {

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

		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MacrosList")]
		public string MacrosList { get; set; }

		[SchemaProperty("SysModuleReport")]
		public Guid SysModuleReportId { get; set; }

		[LookupProperty("SysModuleReport")]
		public virtual SysModuleReport SysModuleReport { get; set; }

		[SchemaProperty("ReferenceColumn")]
		public string ReferenceColumn { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("ObjectId")]
		public Guid ObjectId { get; set; }

		[SchemaProperty("ObjectColumnPath")]
		public string ObjectColumnPath { get; set; }

		[SchemaProperty("ObjectColumnCaption")]
		public string ObjectColumnCaption { get; set; }

		[SchemaProperty("ReferenceColumnCaption")]
		public string ReferenceColumnCaption { get; set; }

		[SchemaProperty("IsEmptyTableHide")]
		public bool IsEmptyTableHide { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FilterSettings")]
		public string FilterSettings { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MacrosSettings")]
		public string MacrosSettings { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
