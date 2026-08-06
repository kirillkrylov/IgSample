#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwProcessDashboard")]
	public class VwProcessDashboard: BaseModel {

		#region Schema Columns

		[SchemaProperty("ProcessElement")]
		public Guid ProcessElementId { get; set; }

		[LookupProperty("ProcessElement")]
		public virtual SysProcessElementData ProcessElement { get; set; }

		[SchemaProperty("ProcessData")]
		public Guid ProcessDataId { get; set; }

		[LookupProperty("ProcessData")]
		public virtual SysProcessData ProcessData { get; set; }

		[SchemaProperty("ModifiedOn")]
		public DateTime ModifiedOn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ProcessName")]
		public string ProcessName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ElementCaption")]
		public string ElementCaption { get; set; }

		[SchemaProperty("EntitySchemaUId")]
		public Guid EntitySchemaUId { get; set; }

		[SchemaProperty("EntityId")]
		public Guid EntityId { get; set; }

		[SchemaProperty("ProcessElementEntitySchemaUId")]
		public Guid ProcessElementEntitySchemaUId { get; set; }

		[SchemaProperty("ProcessElementEntityId")]
		public Guid ProcessElementEntityId { get; set; }

		[SchemaProperty("ProcessElementSchemaUId")]
		public Guid ProcessElementSchemaUId { get; set; }

		[SchemaProperty("CreatedOn")]
		public DateTime CreatedOn { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[SchemaProperty("ElementOwner")]
		public Guid ElementOwnerId { get; set; }

		[LookupProperty("ElementOwner")]
		public virtual Contact ElementOwner { get; set; }

		[SchemaProperty("ProcessOwner")]
		public Guid ProcessOwnerId { get; set; }

		[LookupProperty("ProcessOwner")]
		public virtual Contact ProcessOwner { get; set; }

		[SchemaProperty("ProcessSchemaElementUId")]
		public Guid ProcessSchemaElementUId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
