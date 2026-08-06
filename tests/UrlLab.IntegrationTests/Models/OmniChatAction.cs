#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Defines the list of available chat actions that automate message processing to streamline agent workflows. Each chat action triggers a corresponding business process.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("OmniChatAction")]
	public class OmniChatAction: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("ProcessSchemaId")]
		public Guid ProcessSchemaId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ChatQueue")]
		public Guid ChatQueueId { get; set; }

		[LookupProperty("ChatQueue")]
		public virtual ChatQueue ChatQueue { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("BusinessProcess")]
		public Guid BusinessProcessId { get; set; }

		[LookupProperty("BusinessProcess")]
		public virtual VwProcessLib BusinessProcess { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
