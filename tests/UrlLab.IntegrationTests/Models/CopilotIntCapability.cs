#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("CopilotIntCapability")]
	public class CopilotIntCapability: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual CopilotIntentType Type { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		[LookupProperty("Status")]
		public virtual CopilotIntentStatus Status { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Prompt")]
		public string Prompt { get; set; }

		[SchemaProperty("PackageUId")]
		public Guid PackageUId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Mode")]
		public Guid ModeId { get; set; }

		[LookupProperty("Mode")]
		public virtual CopilotIntentMode Mode { get; set; }

		[SchemaProperty("ParentIntentId")]
		public Guid ParentIntentId { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ResponseFormatJsonSchema")]
		public string ResponseFormatJsonSchema { get; set; }

		[SchemaProperty("LlmModel")]
		public Guid LlmModelId { get; set; }

		[LookupProperty("LlmModel")]
		public virtual LlmModel LlmModel { get; set; }

		[SchemaProperty("UsePageContext")]
		public bool UsePageContext { get; set; }

		[SchemaProperty("WorkflowOnly")]
		public bool WorkflowOnly { get; set; }

		/// <summary>
		/// Uses chat history when the skill is executed as part of a Workflow agent.
		/// </summary>
		[SchemaProperty("UseChatHistory")]
		public bool UseChatHistory { get; set; }

		[SchemaProperty("UseDefaultSystemPrompt")]
		public bool UseDefaultSystemPrompt { get; set; }

		[SchemaProperty("Intent")]
		public Guid IntentId { get; set; }

		[LookupProperty("Intent")]
		public virtual CopilotIntent Intent { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
