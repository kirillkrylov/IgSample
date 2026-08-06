#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysSchemaExtending")]
	public class VwSysSchemaExtending: BaseModel {

		#region Schema Columns

		[SchemaProperty("TopExtendingSchemaId")]
		public Guid TopExtendingSchemaId { get; set; }

		[SchemaProperty("BaseSchemaId")]
		public Guid BaseSchemaId { get; set; }

		[SchemaProperty("TopExtendingCaption")]
		public string TopExtendingCaption { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
