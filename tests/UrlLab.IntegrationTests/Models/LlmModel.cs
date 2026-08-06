#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// LLM model configuration.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("LlmModel")]
	public class LlmModel: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("CanUseStructuredOutput")]
		public bool CanUseStructuredOutput { get; set; }

		[SchemaProperty("CanUseFunctionCalling")]
		public bool CanUseFunctionCalling { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("LlmProvider")]
		public Guid LlmProviderId { get; set; }

		[LookupProperty("LlmProvider")]
		public virtual LlmProvider LlmProvider { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("EncryptedConfig")]
		public String EncryptedConfig { get; set; }

		[SchemaProperty("ConfigurationFailureReason")]
		public string ConfigurationFailureReason { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of BaseCopilotIntent by column LlmModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCopilotIntent">See more about the BaseCopilotIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCopilotIntent.LlmModelId))]
		public virtual List<BaseCopilotIntent> CollectionOfBaseCopilotIntentByLlmModel { get; set; }

		/// <summary>
		/// Collection of CopilotAgent by column LlmModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAgent">See more about the CopilotAgent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAgent.LlmModelId))]
		public virtual List<CopilotAgent> CollectionOfCopilotAgentByLlmModel { get; set; }

		/// <summary>
		/// Collection of CopilotAgentSubSkill by column LlmModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAgentSubSkill">See more about the CopilotAgentSubSkill model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAgentSubSkill.LlmModelId))]
		public virtual List<CopilotAgentSubSkill> CollectionOfCopilotAgentSubSkillByLlmModel { get; set; }

		/// <summary>
		/// Collection of CopilotIntCapability by column LlmModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntCapability">See more about the CopilotIntCapability model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntCapability.LlmModelId))]
		public virtual List<CopilotIntCapability> CollectionOfCopilotIntCapabilityByLlmModel { get; set; }

		/// <summary>
		/// Collection of CopilotIntent by column LlmModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntent">See more about the CopilotIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntent.LlmModelId))]
		public virtual List<CopilotIntent> CollectionOfCopilotIntentByLlmModel { get; set; }

		/// <summary>
		/// Collection of CopilotSysCapability by column LlmModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSysCapability">See more about the CopilotSysCapability model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSysCapability.LlmModelId))]
		public virtual List<CopilotSysCapability> CollectionOfCopilotSysCapabilityByLlmModel { get; set; }

		/// <summary>
		/// Collection of LlmModelCategory by column DefaultLlmModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LlmModelCategory">See more about the LlmModelCategory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LlmModelCategory.DefaultLlmModelId))]
		public virtual List<LlmModelCategory> CollectionOfLlmModelCategoryByDefaultLlmModel { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
