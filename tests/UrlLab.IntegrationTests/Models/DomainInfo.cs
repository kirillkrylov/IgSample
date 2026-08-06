#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("DomainInfo")]
	public class DomainInfo: BaseModel {

		#region Schema Columns

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Domain")]
		public string Domain { get; set; }

		[SchemaProperty("DKIMVerified")]
		public bool DKIMVerified { get; set; }

		[SchemaProperty("IsNew")]
		public new bool IsNew { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
