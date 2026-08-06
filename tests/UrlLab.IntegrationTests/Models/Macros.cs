#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Macros")]
	public class Macros: BaseModel {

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
		[SchemaProperty("Command")]
		public Guid CommandId { get; set; }

		[LookupProperty("Command")]
		public virtual Command Command { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("MainParam")]
		public Guid MainParamId { get; set; }

		[LookupProperty("MainParam")]
		public virtual MainParam MainParam { get; set; }

		[SchemaProperty("AdditionalParam")]
		public Guid AdditionalParamId { get; set; }

		[LookupProperty("AdditionalParam")]
		public virtual AdditionalParam AdditionalParam { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AdditionalParamValue")]
		public string AdditionalParamValue { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MainParamType")]
		public string MainParamType { get; set; }

		[SchemaProperty("IsShared")]
		public bool IsShared { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
