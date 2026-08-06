#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwModuleEditInfo")]
	public class VwModuleEditInfo: BaseModel {

		#region Schema Columns

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ModuleCode")]
		public string ModuleCode { get; set; }

		[SchemaProperty("TypeColumnValue")]
		public Guid TypeColumnValue { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[SchemaProperty("WorkspaceId")]
		public Guid WorkspaceId { get; set; }

		[SchemaProperty("RecordId")]
		public Guid RecordId { get; set; }

		[SchemaProperty("ActionKindCaptionLczId")]
		public Guid ActionKindCaptionLczId { get; set; }

		[SchemaProperty("PageCaptionLczId")]
		public Guid PageCaptionLczId { get; set; }

		[SchemaProperty("CultureId")]
		public Guid CultureId { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PageCaptionLcz")]
		public string PageCaptionLcz { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PageCaptionLczOld")]
		public string PageCaptionLczOld { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("DefaultPageCaption")]
		public string DefaultPageCaption { get; set; }

		[SchemaProperty("ModifiedOn")]
		public DateTime ModifiedOn { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
