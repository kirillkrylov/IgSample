#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MailingProviderInfo")]
	public class MailingProviderInfo: BaseModel {

		#region Schema Columns

		[SchemaProperty("IsDefault")]
		public bool IsDefault { get; set; }

		[SchemaProperty("ProviderName")]
		public string ProviderName { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("IsConnected")]
		public string IsConnected { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
