#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwRecepientEmail")]
	public class VwRecepientEmail: BaseModel {

		#region Schema Columns

		[SchemaProperty("Email")]
		public string Email { get; set; }

		[SchemaProperty("UseEmail")]
		public bool UseEmail { get; set; }

		[SchemaProperty("ContactId")]
		public Guid ContactId { get; set; }

		[SchemaProperty("Number")]
		public string Number { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ContactName")]
		public string ContactName { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
