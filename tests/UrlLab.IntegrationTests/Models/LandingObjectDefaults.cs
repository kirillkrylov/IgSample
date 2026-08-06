#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Stores default field values for forms created with legacy landing pages. This object is not used for new landing pages built with the LandingPage framework
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("LandingObjectDefaults")]
	public class LandingObjectDefaults: BaseModel {

		#region Schema Columns

		[SchemaProperty("CreatedOn")]
		public DateTime CreatedOn { get; set; }

		[SchemaProperty("CreatedBy")]
		public Guid CreatedById { get; set; }

		[LookupProperty("CreatedBy")]
		public virtual Contact CreatedBy { get; set; }

		[SchemaProperty("ModifiedOn")]
		public DateTime ModifiedOn { get; set; }

		[SchemaProperty("ModifiedBy")]
		public Guid ModifiedById { get; set; }

		[LookupProperty("ModifiedBy")]
		public virtual Contact ModifiedBy { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("Landing")]
		public Guid LandingId { get; set; }

		[LookupProperty("Landing")]
		public virtual GeneratedWebForm Landing { get; set; }

		[SchemaProperty("DisplayValue")]
		public string DisplayValue { get; set; }

		[SchemaProperty("ColumnUId")]
		public Guid ColumnUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ColumnCaption")]
		public string ColumnCaption { get; set; }

		[SchemaProperty("GuidValue")]
		public Guid GuidValue { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("TextValue")]
		public string TextValue { get; set; }

		[SchemaProperty("IntegerValue")]
		public int IntegerValue { get; set; }

		[SchemaProperty("FloatValue")]
		public decimal FloatValue { get; set; }

		[SchemaProperty("BooleanValue")]
		public bool BooleanValue { get; set; }

		[SchemaProperty("DateTimeValue")]
		public DateTime DateTimeValue { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
