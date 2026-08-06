#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Playbook")]
	public class Playbook: BaseModel {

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
		[SchemaProperty("Culture")]
		public Guid CultureId { get; set; }

		[LookupProperty("Culture")]
		public virtual SysLanguage Culture { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("KnowledgeBase")]
		public Guid KnowledgeBaseId { get; set; }

		[LookupProperty("KnowledgeBase")]
		public virtual KnowledgeBase KnowledgeBase { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Case")]
		public Guid CaseId { get; set; }

		[LookupProperty("Case")]
		public virtual SysSchema Case { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("StageId")]
		public Guid StageId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
