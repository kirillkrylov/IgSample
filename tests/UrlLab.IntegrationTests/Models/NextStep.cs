#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("NextStep")]
	public class NextStep: BaseModel {

		#region Schema Columns

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("MasterEntityId")]
		public Guid MasterEntityId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityName")]
		public string EntityName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MasterEntityName")]
		public string MasterEntityName { get; set; }

		[SchemaProperty("IsRequired")]
		public bool IsRequired { get; set; }

		[SchemaProperty("ProcessElementId")]
		public Guid ProcessElementId { get; set; }

		[SchemaProperty("Date")]
		public DateTime Date { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AdditionalInfo")]
		public string AdditionalInfo { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[SchemaProperty("IsOwnerRole")]
		public bool IsOwnerRole { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
