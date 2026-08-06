#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ApplicationSection")]
	public class ApplicationSection: BaseModel {

		#region Schema Columns

		[SchemaProperty("ApplicationId")]
		public Guid ApplicationId { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SchemaType")]
		public string SchemaType { get; set; }

		[SchemaProperty("SectionSchemaUId")]
		public Guid SectionSchemaUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("LogoId")]
		public Guid LogoId { get; set; }

		[SchemaProperty("Type")]
		public int Type { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ModifiedOn")]
		public DateTime ModifiedOn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntitySchemaName")]
		public string EntitySchemaName { get; set; }

		/// <summary>
		/// Icon background
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("IconBackground")]
		public string IconBackground { get; set; }

		[SchemaProperty("PackageId")]
		public Guid PackageId { get; set; }

		[SchemaProperty("ClientTypeId")]
		public Guid ClientTypeId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
