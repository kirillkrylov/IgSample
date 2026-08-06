#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Reminding")]
	public class Reminding: BaseModel {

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

		[SchemaProperty("Author")]
		public Guid AuthorId { get; set; }

		[LookupProperty("Author")]
		public virtual Contact Author { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("Source")]
		public Guid SourceId { get; set; }

		[LookupProperty("Source")]
		public virtual RemindingSource Source { get; set; }

		[SchemaProperty("RemindTime")]
		public DateTime RemindTime { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("SubjectId")]
		public Guid SubjectId { get; set; }

		[SchemaProperty("SysEntitySchema")]
		public Guid SysEntitySchemaId { get; set; }

		[LookupProperty("SysEntitySchema")]
		public virtual VwSysModuleEntity SysEntitySchema { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SubjectCaption")]
		public string SubjectCaption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("TypeCaption")]
		public string TypeCaption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PopupTitle")]
		public string PopupTitle { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Hash")]
		public string Hash { get; set; }

		[SchemaProperty("IsRead")]
		public bool IsRead { get; set; }

		[SchemaProperty("NotificationType")]
		public Guid NotificationTypeId { get; set; }

		[LookupProperty("NotificationType")]
		public virtual NotificationType NotificationType { get; set; }

		[SchemaProperty("Loader")]
		public Guid LoaderId { get; set; }

		[LookupProperty("Loader")]
		public virtual VwSysModuleEntity Loader { get; set; }

		[SchemaProperty("SenderId")]
		public Guid SenderId { get; set; }

		[SchemaProperty("IsNeedToSend")]
		public bool IsNeedToSend { get; set; }

		[SchemaProperty("AnniversaryDate")]
		public DateTime AnniversaryDate { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Config")]
		public string Config { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
