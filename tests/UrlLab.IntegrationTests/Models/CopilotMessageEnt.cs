#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("CopilotMessageEnt")]
	public class CopilotMessageEnt: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ToolCallId")]
		public string ToolCallId { get; set; }

		[SchemaProperty("Role")]
		public Guid RoleId { get; set; }

		[LookupProperty("Role")]
		public virtual CopilotMessageRoleEnt Role { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Content")]
		public string Content { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("CopilotSession")]
		public Guid CopilotSessionId { get; set; }

		[LookupProperty("CopilotSession")]
		public virtual CopilotSessionEnt CopilotSession { get; set; }

		[SchemaProperty("Intent")]
		public Guid IntentId { get; set; }

		[LookupProperty("Intent")]
		public virtual VwSysSchemaInfo Intent { get; set; }

		/// <summary>
		/// Creatio.ai Request
		/// </summary>
		[SchemaProperty("CopilotRequest")]
		public Guid CopilotRequestId { get; set; }

		/// <inheritdoc cref="CopilotRequestId"/>
		[LookupProperty("CopilotRequest")]
		public virtual CopilotRequestEnt CopilotRequest { get; set; }

		[SchemaProperty("RootIntent")]
		public Guid RootIntentId { get; set; }

		[LookupProperty("RootIntent")]
		public virtual VwSysSchemaInfo RootIntent { get; set; }

		/// <summary>
		/// Summarized By
		/// </summary>
		[SchemaProperty("SummarizedBy")]
		public Guid SummarizedById { get; set; }

		/// <inheritdoc cref="SummarizedById"/>
		[LookupProperty("SummarizedBy")]
		public virtual CopilotMessageEnt SummarizedBy { get; set; }

		[SchemaProperty("IsSummary")]
		public bool IsSummary { get; set; }

		[SchemaProperty("IsFromSystemIntent")]
		public bool IsFromSystemIntent { get; set; }

		[SchemaProperty("IsFromSystemPrompt")]
		public bool IsFromSystemPrompt { get; set; }

		[SchemaProperty("ForwardToClient")]
		public bool ForwardToClient { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ContentType")]
		public string ContentType { get; set; }

		[SchemaProperty("OmitAssistantResponse")]
		public bool OmitAssistantResponse { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ConfirmationResult")]
		public string ConfirmationResult { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ToolCallIdsRequireConfirmation")]
		public string ToolCallIdsRequireConfirmation { get; set; }

		[SchemaProperty("ProcessElement")]
		public Guid ProcessElementId { get; set; }

		[LookupProperty("ProcessElement")]
		public virtual SysProcessElementData ProcessElement { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of CopilotMessageEnt by column SummarizedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageEnt">See more about the CopilotMessageEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageEnt.SummarizedById))]
		public virtual List<CopilotMessageEnt> CollectionOfCopilotMessageEntBySummarizedBy { get; set; }

		/// <summary>
		/// Collection of CopilotToolCallEnt by column CopilotMessageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotToolCallEnt">See more about the CopilotToolCallEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotToolCallEnt.CopilotMessageId))]
		public virtual List<CopilotToolCallEnt> CollectionOfCopilotToolCallEntByCopilotMessage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
