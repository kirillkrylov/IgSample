#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("RuleRelation")]
	public class RuleRelation: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EntitySchemaUId")]
		public Guid EntitySchemaUId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EntitySchemaColumnUId")]
		public Guid EntitySchemaColumnUId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EntitySchemaSearchUId")]
		public Guid EntitySchemaSearchUId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EntitySchemaSearchColumnUId")]
		public Guid EntitySchemaSearchColumnUId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Rule")]
		public string Rule { get; set; }

		[SchemaProperty("Position")]
		public int Position { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
