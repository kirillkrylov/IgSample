#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("KnowledgeBaseTagV2")]
	public class KnowledgeBaseTagV2: BaseModel {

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
		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual TagType Type { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Color")]
		public string Color { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of KnowledgeBaseInTagV2 by column TagId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseInTagV2">See more about the KnowledgeBaseInTagV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseInTagV2.TagId))]
		public virtual List<KnowledgeBaseInTagV2> CollectionOfKnowledgeBaseInTagV2ByTag { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
