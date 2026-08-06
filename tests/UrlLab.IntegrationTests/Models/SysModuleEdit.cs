#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleEdit")]
	public class SysModuleEdit: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysModuleEntity")]
		public Guid SysModuleEntityId { get; set; }

		[LookupProperty("SysModuleEntity")]
		public virtual SysModuleEntity SysModuleEntity { get; set; }

		[SchemaProperty("TypeColumnValue")]
		public Guid TypeColumnValue { get; set; }

		[SchemaProperty("UseModuleDetails")]
		public bool UseModuleDetails { get; set; }

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HelpContextId")]
		public string HelpContextId { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysPageSchemaUId")]
		public Guid SysPageSchemaUId { get; set; }

		[SchemaProperty("CardSchemaUId")]
		public Guid CardSchemaUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ActionKindCaption")]
		public string ActionKindCaption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ActionKindName")]
		public string ActionKindName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PageCaption")]
		public string PageCaption { get; set; }

		[SchemaProperty("MiniPageSchemaUId")]
		public Guid MiniPageSchemaUId { get; set; }

		[SchemaProperty("SearchRowSchemaUId")]
		public Guid SearchRowSchemaUId { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MiniPageModes")]
		public string MiniPageModes { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of QuickAddMenuItem by column SysModuleEditId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddMenuItem">See more about the QuickAddMenuItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddMenuItem.SysModuleEditId))]
		public virtual List<QuickAddMenuItem> CollectionOfQuickAddMenuItemBySysModuleEdit { get; set; }

		/// <summary>
		/// Collection of SysModuleEditDetail by column SysModuleEditId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditDetail">See more about the SysModuleEditDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditDetail.SysModuleEditId))]
		public virtual List<SysModuleEditDetail> CollectionOfSysModuleEditDetailBySysModuleEdit { get; set; }

		/// <summary>
		/// Collection of SysModuleEditLczOld by column RecordId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditLczOld">See more about the SysModuleEditLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditLczOld.RecordId))]
		public virtual List<SysModuleEditLczOld> CollectionOfSysModuleEditLczOldByRecord { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
