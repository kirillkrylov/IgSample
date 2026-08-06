#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwEntityObjects")]
	public class VwEntityObjects: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Title")]
		public string Title { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AIPlatformEntityEvents by column EntitySchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AIPlatformEntityEvents">See more about the AIPlatformEntityEvents model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AIPlatformEntityEvents.EntitySchemaId))]
		public virtual List<AIPlatformEntityEvents> CollectionOfAIPlatformEntityEventsByEntitySchema { get; set; }

		/// <summary>
		/// Collection of SysDataSegment by column EntitySchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDataSegment">See more about the SysDataSegment model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDataSegment.EntitySchemaId))]
		public virtual List<SysDataSegment> CollectionOfSysDataSegmentByEntitySchema { get; set; }

		/// <summary>
		/// Collection of SysEntityDeleteEventLogConfig by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLogConfig">See more about the SysEntityDeleteEventLogConfig model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityDeleteEventLogConfig.SysSchemaId))]
		public virtual List<SysEntityDeleteEventLogConfig> CollectionOfSysEntityDeleteEventLogConfigBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysEntityRightByAdminOperation by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityRightByAdminOperation">See more about the SysEntityRightByAdminOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityRightByAdminOperation.SysSchemaId))]
		public virtual List<SysEntityRightByAdminOperation> CollectionOfSysEntityRightByAdminOperationBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysModuleReport by column SysEntitySchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReport">See more about the SysModuleReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReport.SysEntitySchemaId))]
		public virtual List<SysModuleReport> CollectionOfSysModuleReportBySysEntitySchema { get; set; }

		/// <summary>
		/// Collection of SysQueryHandleRule by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysQueryHandleRule">See more about the SysQueryHandleRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysQueryHandleRule.SysSchemaId))]
		public virtual List<SysQueryHandleRule> CollectionOfSysQueryHandleRuleBySysSchema { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
