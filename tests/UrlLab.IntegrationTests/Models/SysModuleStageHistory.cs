#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleStageHistory")]
	public class SysModuleStageHistory: BaseModel {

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

		[SchemaProperty("EntitySchemaUId")]
		public Guid EntitySchemaUId { get; set; }

		[SchemaProperty("StageSchemaUId")]
		public Guid StageSchemaUId { get; set; }

		[SchemaProperty("StageHistorySchemaUId")]
		public Guid StageHistorySchemaUId { get; set; }

		[SchemaProperty("StageColUId")]
		public Guid StageColUId { get; set; }

		[SchemaProperty("OwnerColUId")]
		public Guid OwnerColUId { get; set; }

		[SchemaProperty("StageIsFinalColUId")]
		public Guid StageIsFinalColUId { get; set; }

		[SchemaProperty("StageIsSuccessfulColUId")]
		public Guid StageIsSuccessfulColUId { get; set; }

		[SchemaProperty("StageOrderColUId")]
		public Guid StageOrderColUId { get; set; }

		[SchemaProperty("StageHistoryStartDateColUId")]
		public Guid StageHistoryStartDateColUId { get; set; }

		[SchemaProperty("StageHistoryDueDateColUId")]
		public Guid StageHistoryDueDateColUId { get; set; }

		[SchemaProperty("StageHistoryOwnerColUId")]
		public Guid StageHistoryOwnerColUId { get; set; }

		[SchemaProperty("StageHistoryHistoricalColUId")]
		public Guid StageHistoryHistoricalColUId { get; set; }

		[SchemaProperty("StageHistoryMainEntityColUId")]
		public Guid StageHistoryMainEntityColUId { get; set; }

		[SchemaProperty("StageHistoryStageColUId")]
		public Guid StageHistoryStageColUId { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
