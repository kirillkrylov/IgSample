#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysProcessElementData")]
	public class SysProcessElementData: BaseModel {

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

		[SchemaProperty("SchemaElementUId")]
		public Guid SchemaElementUId { get; set; }

		[SchemaProperty("SysProcess")]
		public Guid SysProcessId { get; set; }

		[LookupProperty("SysProcess")]
		public virtual SysProcessData SysProcess { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SchemaUId")]
		public Guid SchemaUId { get; set; }

		[SchemaProperty("Status")]
		public int Status { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of CopilotMessageEnt by column ProcessElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageEnt">See more about the CopilotMessageEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageEnt.ProcessElementId))]
		public virtual List<CopilotMessageEnt> CollectionOfCopilotMessageEntByProcessElement { get; set; }

		/// <summary>
		/// Collection of CopilotSessionEnt by column ProcessElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionEnt">See more about the CopilotSessionEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionEnt.ProcessElementId))]
		public virtual List<CopilotSessionEnt> CollectionOfCopilotSessionEntByProcessElement { get; set; }

		/// <summary>
		/// Collection of EntryPoint by column SysProcessElementDataId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EntryPoint">See more about the EntryPoint model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EntryPoint.SysProcessElementDataId))]
		public virtual List<EntryPoint> CollectionOfEntryPointBySysProcessElementData { get; set; }

		/// <summary>
		/// Collection of SysEntityCommonPrcEl by column ProcessElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityCommonPrcEl">See more about the SysEntityCommonPrcEl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityCommonPrcEl.ProcessElementId))]
		public virtual List<SysEntityCommonPrcEl> CollectionOfSysEntityCommonPrcElByProcessElement { get; set; }

		/// <summary>
		/// Collection of SysProcessIntermediateEvent by column SysProcessElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessIntermediateEvent">See more about the SysProcessIntermediateEvent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessIntermediateEvent.SysProcessElementId))]
		public virtual List<SysProcessIntermediateEvent> CollectionOfSysProcessIntermediateEventBySysProcessElement { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionEx by column ProcessElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx">See more about the VwCopilotSessionEx model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx.ProcessElementId))]
		public virtual List<VwCopilotSessionEx> CollectionOfVwCopilotSessionExByProcessElement { get; set; }

		/// <summary>
		/// Collection of VwEntityInProcess by column ModifiedOnId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEntityInProcess">See more about the VwEntityInProcess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEntityInProcess.ModifiedOnId))]
		public virtual List<VwEntityInProcess> CollectionOfVwEntityInProcessByModifiedOn { get; set; }

		/// <summary>
		/// Collection of VwProcessDashboard by column ProcessElementId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessDashboard">See more about the VwProcessDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessDashboard.ProcessElementId))]
		public virtual List<VwProcessDashboard> CollectionOfVwProcessDashboardByProcessElement { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
