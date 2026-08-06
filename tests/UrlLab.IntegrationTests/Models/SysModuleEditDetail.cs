#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleEditDetail")]
	public class SysModuleEditDetail: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysModuleEdit")]
		public Guid SysModuleEditId { get; set; }

		[LookupProperty("SysModuleEdit")]
		public virtual SysModuleEdit SysModuleEdit { get; set; }

		[SchemaProperty("SysModuleGrid")]
		public Guid SysModuleGridId { get; set; }

		[LookupProperty("SysModuleGrid")]
		public virtual SysModuleGrid SysModuleGrid { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Position")]
		public int Position { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HelpContextId")]
		public string HelpContextId { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysModuleEditDetailParentAssc by column SysModuleEditDetailId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleEditDetailParentAssc">See more about the SysModuleEditDetailParentAssc model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleEditDetailParentAssc.SysModuleEditDetailId))]
		public virtual List<SysModuleEditDetailParentAssc> CollectionOfSysModuleEditDetailParentAsscBySysModuleEditDetail { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
