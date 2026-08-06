#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwRelationship")]
	public class VwRelationship: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Our")]
		public string Our { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Related")]
		public string Related { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("OutputRelationType")]
		public string OutputRelationType { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("OutputReverseRelationType")]
		public string OutputReverseRelationType { get; set; }

		[SchemaProperty("ContactA")]
		public Guid ContactAId { get; set; }

		[LookupProperty("ContactA")]
		public virtual Contact ContactA { get; set; }

		[SchemaProperty("AccountA")]
		public Guid AccountAId { get; set; }

		[LookupProperty("AccountA")]
		public virtual Account AccountA { get; set; }

		[SchemaProperty("ContactB")]
		public Guid ContactBId { get; set; }

		[LookupProperty("ContactB")]
		public virtual Contact ContactB { get; set; }

		[SchemaProperty("AccountB")]
		public Guid AccountBId { get; set; }

		[LookupProperty("AccountB")]
		public virtual Account AccountB { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
