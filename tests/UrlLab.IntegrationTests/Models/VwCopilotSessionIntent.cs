#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwCopilotSessionIntent")]
	public class VwCopilotSessionIntent: BaseModel {

		#region Schema Columns

		[SchemaProperty("TotalTokens")]
		public int TotalTokens { get; set; }

		[SchemaProperty("Intent")]
		public Guid IntentId { get; set; }

		[LookupProperty("Intent")]
		public virtual VwSysSchemaInfo Intent { get; set; }

		[SchemaProperty("CopilotSession")]
		public Guid CopilotSessionId { get; set; }

		[LookupProperty("CopilotSession")]
		public virtual CopilotSessionEnt CopilotSession { get; set; }

		[SchemaProperty("TotalActions")]
		public int TotalActions { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
