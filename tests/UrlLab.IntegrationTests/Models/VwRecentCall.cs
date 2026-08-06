#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwRecentCall")]
	public class VwRecentCall: BaseModel {

		#region Schema Columns

		[SchemaProperty("Call")]
		public Guid CallId { get; set; }

		[LookupProperty("Call")]
		public virtual Call Call { get; set; }

		[SchemaProperty("CreatedById")]
		public Guid CreatedById { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
