#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Like")]
	public class Like: BaseModel {

		#region Schema Columns

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("KnowledgeBase")]
		public Guid KnowledgeBaseId { get; set; }

		[LookupProperty("KnowledgeBase")]
		public virtual KnowledgeBase KnowledgeBase { get; set; }

		[SchemaProperty("LikeIt")]
		public int LikeIt { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
