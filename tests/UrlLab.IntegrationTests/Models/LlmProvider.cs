#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Provider of LLM model
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("LlmProvider")]
	public class LlmProvider: BaseModel {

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

		[SchemaProperty("IsServiceHosted")]
		public bool IsServiceHosted { get; set; }

		/// <summary>
		/// Provider code
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AzureOpenAIModel by column LlmProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AzureOpenAIModel">See more about the AzureOpenAIModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AzureOpenAIModel.LlmProviderId))]
		public virtual List<AzureOpenAIModel> CollectionOfAzureOpenAIModelByLlmProvider { get; set; }

		/// <summary>
		/// Collection of CustomLlmModel by column LlmProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CustomLlmModel">See more about the CustomLlmModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CustomLlmModel.LlmProviderId))]
		public virtual List<CustomLlmModel> CollectionOfCustomLlmModelByLlmProvider { get; set; }

		/// <summary>
		/// Collection of LlmModel by column LlmProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LlmModel">See more about the LlmModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LlmModel.LlmProviderId))]
		public virtual List<LlmModel> CollectionOfLlmModelByLlmProvider { get; set; }

		/// <summary>
		/// Collection of OpenAIModel by column LlmProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OpenAIModel">See more about the OpenAIModel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OpenAIModel.LlmProviderId))]
		public virtual List<OpenAIModel> CollectionOfOpenAIModelByLlmProvider { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
