#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwContactRelationship")]
	public class VwContactRelationship: BaseModel {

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

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("RelatedAccount")]
		public Guid RelatedAccountId { get; set; }

		[LookupProperty("RelatedAccount")]
		public virtual Account RelatedAccount { get; set; }

		[SchemaProperty("RelatedContact")]
		public Guid RelatedContactId { get; set; }

		[LookupProperty("RelatedContact")]
		public virtual Contact RelatedContact { get; set; }

		[SchemaProperty("RelationType")]
		public Guid RelationTypeId { get; set; }

		[LookupProperty("RelationType")]
		public virtual RelationType RelationType { get; set; }

		[SchemaProperty("ReverseRelationType")]
		public Guid ReverseRelationTypeId { get; set; }

		[LookupProperty("ReverseRelationType")]
		public virtual RelationType ReverseRelationType { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RelatedObjectName")]
		public string RelatedObjectName { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
