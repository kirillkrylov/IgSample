#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("CopilotRequestEnt")]
	public class CopilotRequestEnt: BaseModel {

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

		/// <summary>
		/// Total number of tokens used in the request (prompt + completion).
		/// </summary>
		[SchemaProperty("TotalTokens")]
		public int TotalTokens { get; set; }

		/// <summary>
		/// Number of tokens in the generated completion.
		/// </summary>
		[SchemaProperty("CompletionTokens")]
		public int CompletionTokens { get; set; }

		/// <summary>
		/// Number of tokens in the prompt.
		/// </summary>
		[SchemaProperty("PromptTokens")]
		public int PromptTokens { get; set; }

		/// <summary>
		/// Duration of request in milliseconds
		/// </summary>
		[SchemaProperty("Duration")]
		public int Duration { get; set; }

		/// <summary>
		/// Error message
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Error")]
		public string Error { get; set; }

		/// <summary>
		/// Request success indicator
		/// </summary>
		[SchemaProperty("IsFailed")]
		public bool IsFailed { get; set; }

		/// <summary>
		/// Total number of actions used in the request.
		/// </summary>
		[SchemaProperty("TotalActions")]
		public int TotalActions { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of CopilotMessageEnt by column CopilotRequestId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageEnt">See more about the CopilotMessageEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageEnt.CopilotRequestId))]
		public virtual List<CopilotMessageEnt> CollectionOfCopilotMessageEntByCopilotRequest { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
