#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("RelationshipEntity")]
	public class RelationshipEntity: BaseModel {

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

		[SchemaProperty("RecordId")]
		public Guid RecordId { get; set; }

		[SchemaProperty("SchemaUId")]
		public Guid SchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of RelationEntInDiagram by column RelationshipEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationEntInDiagram">See more about the RelationEntInDiagram model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationEntInDiagram.RelationshipEntityId))]
		public virtual List<RelationEntInDiagram> CollectionOfRelationEntInDiagramByRelationshipEntity { get; set; }

		/// <summary>
		/// Collection of RelationEntityInGroup by column RelationshipEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationEntityInGroup">See more about the RelationEntityInGroup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationEntityInGroup.RelationshipEntityId))]
		public virtual List<RelationEntityInGroup> CollectionOfRelationEntityInGroupByRelationshipEntity { get; set; }

		/// <summary>
		/// Collection of RelationshipConnection by column RelationshipEntityAId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipConnection">See more about the RelationshipConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipConnection.RelationshipEntityAId))]
		public virtual List<RelationshipConnection> CollectionOfRelationshipConnectionByRelationshipEntityA { get; set; }

		/// <summary>
		/// Collection of RelationshipConnection by column RelationshipEntityBId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RelationshipConnection">See more about the RelationshipConnection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RelationshipConnection.RelationshipEntityBId))]
		public virtual List<RelationshipConnection> CollectionOfRelationshipConnectionByRelationshipEntityB { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
