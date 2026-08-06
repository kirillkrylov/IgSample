#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSubProcessInProcess")]
	public class VwSubProcessInProcess: BaseModel {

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

		[SchemaProperty("HostProcess")]
		public Guid HostProcessId { get; set; }

		[LookupProperty("HostProcess")]
		public virtual VwProcessLib HostProcess { get; set; }

		[SchemaProperty("ParentProcess")]
		public Guid ParentProcessId { get; set; }

		[LookupProperty("ParentProcess")]
		public virtual VwProcessLib ParentProcess { get; set; }

		[SchemaProperty("SubProcess")]
		public Guid SubProcessId { get; set; }

		[LookupProperty("SubProcess")]
		public virtual VwProcessLib SubProcess { get; set; }

		[SchemaProperty("ParentSubProcess")]
		public Guid ParentSubProcessId { get; set; }

		[LookupProperty("ParentSubProcess")]
		public virtual VwProcessLib ParentSubProcess { get; set; }

		[SchemaProperty("ActiveSubProcess")]
		public Guid ActiveSubProcessId { get; set; }

		[LookupProperty("ActiveSubProcess")]
		public virtual VwProcessLib ActiveSubProcess { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
