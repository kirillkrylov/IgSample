#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("CopilotIntentStatus")]
	public class CopilotIntentStatus: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of BaseCopilotIntent by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCopilotIntent">See more about the BaseCopilotIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCopilotIntent.StatusId))]
		public virtual List<BaseCopilotIntent> CollectionOfBaseCopilotIntentByStatus { get; set; }

		/// <summary>
		/// Collection of CopilotAgent by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAgent">See more about the CopilotAgent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAgent.StatusId))]
		public virtual List<CopilotAgent> CollectionOfCopilotAgentByStatus { get; set; }

		/// <summary>
		/// Collection of CopilotAgentSubSkill by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotAgentSubSkill">See more about the CopilotAgentSubSkill model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotAgentSubSkill.StatusId))]
		public virtual List<CopilotAgentSubSkill> CollectionOfCopilotAgentSubSkillByStatus { get; set; }

		/// <summary>
		/// Collection of CopilotIntCapability by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntCapability">See more about the CopilotIntCapability model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntCapability.StatusId))]
		public virtual List<CopilotIntCapability> CollectionOfCopilotIntCapabilityByStatus { get; set; }

		/// <summary>
		/// Collection of CopilotIntent by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotIntent">See more about the CopilotIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotIntent.StatusId))]
		public virtual List<CopilotIntent> CollectionOfCopilotIntentByStatus { get; set; }

		/// <summary>
		/// Collection of CopilotSysCapability by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSysCapability">See more about the CopilotSysCapability model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSysCapability.StatusId))]
		public virtual List<CopilotSysCapability> CollectionOfCopilotSysCapabilityByStatus { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
