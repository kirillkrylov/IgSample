#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Lists the agents (users or roles) assigned to chat queues to manage incoming conversations, ensuring balanced workload distribution.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("ChatQueueOperator")]
	public class ChatQueueOperator: BaseModel {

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

		[SchemaProperty("Operator")]
		public Guid OperatorId { get; set; }

		[LookupProperty("Operator")]
		public virtual SysAdminUnit Operator { get; set; }

		[SchemaProperty("ChatQueue")]
		public Guid ChatQueueId { get; set; }

		[LookupProperty("ChatQueue")]
		public virtual ChatQueue ChatQueue { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
