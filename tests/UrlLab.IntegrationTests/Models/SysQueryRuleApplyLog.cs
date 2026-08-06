#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysQueryRuleApplyLog")]
	public class SysQueryRuleApplyLog: BaseModel {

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

		[SchemaProperty("SysQueryStackTrace")]
		public Guid SysQueryStackTraceId { get; set; }

		[LookupProperty("SysQueryStackTrace")]
		public virtual SysQueryStackTrace SysQueryStackTrace { get; set; }

		[SchemaProperty("SysQuerySqlText")]
		public Guid SysQuerySqlTextId { get; set; }

		[LookupProperty("SysQuerySqlText")]
		public virtual SysQuerySqlText SysQuerySqlText { get; set; }

		[SchemaProperty("SysQueryDetector")]
		public Guid SysQueryDetectorId { get; set; }

		[LookupProperty("SysQueryDetector")]
		public virtual SysQueryDetector SysQueryDetector { get; set; }

		[SchemaProperty("SysQueryAction")]
		public Guid SysQueryActionId { get; set; }

		[LookupProperty("SysQueryAction")]
		public virtual SysQueryAction SysQueryAction { get; set; }

		[SchemaProperty("Message")]
		public string Message { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RootSchemaName")]
		public string RootSchemaName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UserName")]
		public string UserName { get; set; }

		[SchemaProperty("QueryExecutionTime")]
		public decimal QueryExecutionTime { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
