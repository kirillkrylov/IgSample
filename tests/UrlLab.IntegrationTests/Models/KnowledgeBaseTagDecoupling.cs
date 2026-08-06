#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("KnowledgeBaseTagDecoupling")]
	public class KnowledgeBaseTagDecoupling: BaseModel {

		#region Schema Columns

		[SchemaProperty("Tag")]
		public Guid TagId { get; set; }

		[LookupProperty("Tag")]
		public virtual KnowledgeBaseTag Tag { get; set; }

		[SchemaProperty("KnowledgeBase")]
		public Guid KnowledgeBaseId { get; set; }

		[LookupProperty("KnowledgeBase")]
		public virtual KnowledgeBase KnowledgeBase { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
