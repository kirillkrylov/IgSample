#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MobileSyncSett")]
	public class MobileSyncSett: BaseModel {

		#region Schema Columns

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("WorkplaceCode")]
		public string WorkplaceCode { get; set; }

		[SchemaProperty("IsEnabled")]
		public bool IsEnabled { get; set; }

		[SchemaProperty("Count")]
		public int Count { get; set; }

		[SchemaProperty("TotalCount")]
		public int TotalCount { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityName")]
		public string EntityName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityCaption")]
		public string EntityCaption { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FilterData")]
		public string FilterData { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("WorkplaceName")]
		public string WorkplaceName { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
