#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("RelationType")]
	public class RelationType: BaseModel {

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

		[SchemaProperty("ForContactContact")]
		public bool ForContactContact { get; set; }

		[SchemaProperty("ForAccountContact")]
		public bool ForAccountContact { get; set; }

		[SchemaProperty("ForContactAccount")]
		public bool ForContactAccount { get; set; }

		[SchemaProperty("ForAccountAccount")]
		public bool ForAccountAccount { get; set; }

		[SchemaProperty("ReverseRelationType")]
		public Guid ReverseRelationTypeId { get; set; }

		[LookupProperty("ReverseRelationType")]
		public virtual RelationType ReverseRelationType { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("IncludeIntoContainer")]
		public bool IncludeIntoContainer { get; set; }

		[SchemaProperty("Position")]
		public Guid PositionId { get; set; }

		[LookupProperty("Position")]
		public virtual RelationTypePosition Position { get; set; }

		[SchemaProperty("RelationConnectionType")]
		public Guid RelationConnectionTypeId { get; set; }

		[LookupProperty("RelationConnectionType")]
		public virtual RelationConnectionType RelationConnectionType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Relationship by column RelationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Relationship">See more about the Relationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Relationship.RelationTypeId))]
		public virtual List<Relationship> CollectionOfRelationshipByRelationType { get; set; }

		/// <summary>
		/// Collection of Relationship by column ReverseRelationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Relationship">See more about the Relationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Relationship.ReverseRelationTypeId))]
		public virtual List<Relationship> CollectionOfRelationshipByReverseRelationType { get; set; }

		/// <summary>
		/// Collection of RelationshipConnection by column RelationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipConnection">See more about the RelationshipConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipConnection.RelationTypeId))]
		public virtual List<RelationshipConnection> CollectionOfRelationshipConnectionByRelationType { get; set; }

		/// <summary>
		/// Collection of RelationType by column ReverseRelationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationType">See more about the RelationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationType.ReverseRelationTypeId))]
		public virtual List<RelationType> CollectionOfRelationTypeByReverseRelationType { get; set; }

		/// <summary>
		/// Collection of VwAccountRelationship by column RelationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountRelationship">See more about the VwAccountRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountRelationship.RelationTypeId))]
		public virtual List<VwAccountRelationship> CollectionOfVwAccountRelationshipByRelationType { get; set; }

		/// <summary>
		/// Collection of VwAccountRelationship by column ReverseRelationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountRelationship">See more about the VwAccountRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountRelationship.ReverseRelationTypeId))]
		public virtual List<VwAccountRelationship> CollectionOfVwAccountRelationshipByReverseRelationType { get; set; }

		/// <summary>
		/// Collection of VwContactRelationship by column RelationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactRelationship">See more about the VwContactRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactRelationship.RelationTypeId))]
		public virtual List<VwContactRelationship> CollectionOfVwContactRelationshipByRelationType { get; set; }

		/// <summary>
		/// Collection of VwContactRelationship by column ReverseRelationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactRelationship">See more about the VwContactRelationship model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactRelationship.ReverseRelationTypeId))]
		public virtual List<VwContactRelationship> CollectionOfVwContactRelationshipByReverseRelationType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
