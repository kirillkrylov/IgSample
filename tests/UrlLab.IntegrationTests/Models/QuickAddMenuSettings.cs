#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("QuickAddMenuSettings")]
	public class QuickAddMenuSettings: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysAdminUnit")]
		public Guid SysAdminUnitId { get; set; }

		[LookupProperty("SysAdminUnit")]
		public virtual SysAdminUnit SysAdminUnit { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Position")]
		public int Position { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of QuickAddItem by column QuickAddMenuSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddItem">See more about the QuickAddItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddItem.QuickAddMenuSettingsId))]
		public virtual List<QuickAddItem> CollectionOfQuickAddItemByQuickAddMenuSettings { get; set; }

		/// <summary>
		/// Collection of QuickAddMenuItem by column QuickAddMenuSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddMenuItem">See more about the QuickAddMenuItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddMenuItem.QuickAddMenuSettingsId))]
		public virtual List<QuickAddMenuItem> CollectionOfQuickAddMenuItemByQuickAddMenuSettings { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
