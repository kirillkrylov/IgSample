#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysQueryHandleRule")]
	public class SysQueryHandleRule: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysQueryAction")]
		public Guid SysQueryActionId { get; set; }

		[LookupProperty("SysQueryAction")]
		public virtual SysQueryAction SysQueryAction { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysQueryDetector")]
		public Guid SysQueryDetectorId { get; set; }

		[LookupProperty("SysQueryDetector")]
		public virtual SysQueryDetector SysQueryDetector { get; set; }

		[SchemaProperty("SysSchema")]
		public Guid SysSchemaId { get; set; }

		[LookupProperty("SysSchema")]
		public virtual VwEntityObjects SysSchema { get; set; }

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		[SchemaProperty("MinRowCount")]
		public int MinRowCount { get; set; }

		[SchemaProperty("IsSystem")]
		public bool IsSystem { get; set; }

		[SchemaProperty("LogStackTrace")]
		public bool LogStackTrace { get; set; }

		[SchemaProperty("LogQueryExecutionTime")]
		public bool LogQueryExecutionTime { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
