#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("LocationHistory")]
	public class LocationHistory: BaseModel {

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

		[SchemaProperty("Date")]
		public DateTime Date { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Longitude")]
		public string Longitude { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Latitude")]
		public string Latitude { get; set; }

		[SchemaProperty("IsApproximate")]
		public bool IsApproximate { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
