#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Tracks agent sessions by recording availability and activity status for chat processing to monitor performance.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("OperatorSession")]
	public class OperatorSession: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysUser")]
		public Guid SysUserId { get; set; }

		[LookupProperty("SysUser")]
		public virtual SysAdminUnit SysUser { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SessionStartDate")]
		public DateTime SessionStartDate { get; set; }

		[SchemaProperty("SessionEndDate")]
		public DateTime SessionEndDate { get; set; }

		[SchemaProperty("OperatorState")]
		public Guid OperatorStateId { get; set; }

		[LookupProperty("OperatorState")]
		public virtual OperatorState OperatorState { get; set; }

		[SchemaProperty("Duration")]
		public int Duration { get; set; }

		[SchemaProperty("LastActivityDate")]
		public DateTime LastActivityDate { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
