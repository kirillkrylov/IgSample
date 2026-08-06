#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwCopilotSessionEx")]
	public class VwCopilotSessionEx: BaseModel {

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

		[SchemaProperty("LastMessageDate")]
		public DateTime LastMessageDate { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LastMessageContent")]
		public string LastMessageContent { get; set; }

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

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
