#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysProcessElementLog")]
	public class SysProcessElementLog: BaseModel {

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

		[SchemaProperty("SchemaElementUId")]
		public Guid SchemaElementUId { get; set; }

		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[SchemaProperty("CompleteDate")]
		public DateTime CompleteDate { get; set; }

		[SchemaProperty("SysProcess")]
		public Guid SysProcessId { get; set; }

		[LookupProperty("SysProcess")]
		public virtual SysProcessLog SysProcess { get; set; }

		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		[LookupProperty("Status")]
		public virtual SysProcessStatus Status { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Type")]
		public string Type { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ErrorDescription")]
		public string ErrorDescription { get; set; }

		[SchemaProperty("DurationInMinutes")]
		public decimal DurationInMinutes { get; set; }

		[SchemaProperty("DurationInDays")]
		public decimal DurationInDays { get; set; }

		[SchemaProperty("DurationInHours")]
		public decimal DurationInHours { get; set; }

		[SchemaProperty("DurationInMilliseconds")]
		public decimal DurationInMilliseconds { get; set; }

		/// <summary>
		/// Identifies current execution node
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("NodeId")]
		public string NodeId { get; set; }

		[SchemaProperty("PartitionKey")]
		public DateTime PartitionKey { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysPrcElementTraceLog by column SysProcessElementLogId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElementTraceLog">See more about the SysPrcElementTraceLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElementTraceLog.SysProcessElementLogId))]
		public virtual List<SysPrcElementTraceLog> CollectionOfSysPrcElementTraceLogBySysProcessElementLog { get; set; }

		/// <summary>
		/// Collection of SysPrcElMIHistoryLog by column IteratorElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElMIHistoryLog">See more about the SysPrcElMIHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElMIHistoryLog.IteratorElementId))]
		public virtual List<SysPrcElMIHistoryLog> CollectionOfSysPrcElMIHistoryLogByIteratorElement { get; set; }

		/// <summary>
		/// Collection of SysPrcElMILog by column IteratorElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElMILog">See more about the SysPrcElMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElMILog.IteratorElementId))]
		public virtual List<SysPrcElMILog> CollectionOfSysPrcElMILogByIteratorElement { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
