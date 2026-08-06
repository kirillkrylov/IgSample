#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("CopilotSessionEnt")]
	public class CopilotSessionEnt: BaseModel {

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

		[SchemaProperty("EndDate")]
		public DateTime EndDate { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Title")]
		public string Title { get; set; }

		[SchemaProperty("User")]
		public Guid UserId { get; set; }

		[LookupProperty("User")]
		public virtual SysAdminUnit User { get; set; }

		[SchemaProperty("State")]
		public Guid StateId { get; set; }

		[LookupProperty("State")]
		public virtual CopilotSessionStateEnt State { get; set; }

		[SchemaProperty("CurrentIntent")]
		public Guid CurrentIntentId { get; set; }

		[LookupProperty("CurrentIntent")]
		public virtual VwSysSchemaInfo CurrentIntent { get; set; }

		[SchemaProperty("RootIntent")]
		public Guid RootIntentId { get; set; }

		[LookupProperty("RootIntent")]
		public virtual VwSysSchemaInfo RootIntent { get; set; }

		[SchemaProperty("BoundedIntent")]
		public Guid BoundedIntentId { get; set; }

		[LookupProperty("BoundedIntent")]
		public virtual VwSysSchemaInfo BoundedIntent { get; set; }

		[SchemaProperty("RootSession")]
		public Guid RootSessionId { get; set; }

		[LookupProperty("RootSession")]
		public virtual CopilotSessionEnt RootSession { get; set; }

		[SchemaProperty("ProcessElement")]
		public Guid ProcessElementId { get; set; }

		[LookupProperty("ProcessElement")]
		public virtual SysProcessElementData ProcessElement { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FilterDescriptors")]
		public string FilterDescriptors { get; set; }

		[SchemaProperty("MaxOutputTokens")]
		public int MaxOutputTokens { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of CopilotMessageEnt by column CopilotSessionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotMessageEnt">See more about the CopilotMessageEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotMessageEnt.CopilotSessionId))]
		public virtual List<CopilotMessageEnt> CollectionOfCopilotMessageEntByCopilotSession { get; set; }

		/// <summary>
		/// Collection of CopilotSessionEnt by column RootSessionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionEnt">See more about the CopilotSessionEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionEnt.RootSessionId))]
		public virtual List<CopilotSessionEnt> CollectionOfCopilotSessionEntByRootSession { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionEx by column RootSessionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx">See more about the VwCopilotSessionEx model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx.RootSessionId))]
		public virtual List<VwCopilotSessionEx> CollectionOfVwCopilotSessionExByRootSession { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionIntent by column CopilotSessionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionIntent">See more about the VwCopilotSessionIntent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionIntent.CopilotSessionId))]
		public virtual List<VwCopilotSessionIntent> CollectionOfVwCopilotSessionIntentByCopilotSession { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
