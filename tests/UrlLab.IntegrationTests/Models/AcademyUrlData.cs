#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("AcademyUrlData")]
	public class AcademyUrlData: BaseModel {

		#region Schema Columns

		[SchemaProperty("UseLmsDocumentation")]
		public bool UseLmsDocumentation { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ConfigurationVersion")]
		public string ConfigurationVersion { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ProductEdition")]
		public string ProductEdition { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ContextHelpId")]
		public string ContextHelpId { get; set; }

		[SchemaProperty("EnableContextHelp")]
		public bool EnableContextHelp { get; set; }

		[SchemaProperty("LMSUrl")]
		public string LMSUrl { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
