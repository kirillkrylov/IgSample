#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Stores template usage statistics per operator for personalized "Most Used" template suggestions
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("OperatorTemplateUsage")]
	public class OperatorTemplateUsage: BaseModel {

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

		[SchemaProperty("Template")]
		public Guid TemplateId { get; set; }

		[LookupProperty("Template")]
		public virtual EmailTemplate Template { get; set; }

		/// <summary>
		/// Number of times the template was used by the operator
		/// </summary>
		[SchemaProperty("UsageCount")]
		public int UsageCount { get; set; }

		/// <summary>
		/// Id of Operator
		/// </summary>
		[SchemaProperty("Operator")]
		public Guid OperatorId { get; set; }

		/// <inheritdoc cref="OperatorId"/>
		[LookupProperty("Operator")]
		public virtual SysAdminUnit Operator { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
