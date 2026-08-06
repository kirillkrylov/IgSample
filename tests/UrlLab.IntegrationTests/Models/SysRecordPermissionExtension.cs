#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysRecordPermissionExtension")]
	public class SysRecordPermissionExtension: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SchemaNames")]
		public string SchemaNames { get; set; }

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Position")]
		public int Position { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExtensionName")]
		public string ExtensionName { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ExtensionCombinationMode")]
		public Guid ExtensionCombinationModeId { get; set; }

		[LookupProperty("ExtensionCombinationMode")]
		public virtual SysExtensionCombinationMode ExtensionCombinationMode { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("RecordPermissionOperationType")]
		public Guid RecordPermissionOperationTypeId { get; set; }

		[LookupProperty("RecordPermissionOperationType")]
		public virtual EntitySchemaRecRightOperation RecordPermissionOperationType { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
