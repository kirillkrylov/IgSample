#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("RelationshipConnection")]
	public class RelationshipConnection: BaseModel {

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

		[SchemaProperty("RelationshipEntityA")]
		public Guid RelationshipEntityAId { get; set; }

		[LookupProperty("RelationshipEntityA")]
		public virtual RelationshipEntity RelationshipEntityA { get; set; }

		[SchemaProperty("RelationshipEntityB")]
		public Guid RelationshipEntityBId { get; set; }

		[LookupProperty("RelationshipEntityB")]
		public virtual RelationshipEntity RelationshipEntityB { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("RelationType")]
		public Guid RelationTypeId { get; set; }

		[LookupProperty("RelationType")]
		public virtual RelationType RelationType { get; set; }

		[SchemaProperty("Comment")]
		public string Comment { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
