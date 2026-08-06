#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleInSysModuleFolder")]
	public class SysModuleInSysModuleFolder: BaseModel {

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

		[SchemaProperty("SysModule")]
		public Guid SysModuleId { get; set; }

		[LookupProperty("SysModule")]
		public virtual SysModule SysModule { get; set; }

		[SchemaProperty("SubSysModuleFolder")]
		public Guid SubSysModuleFolderId { get; set; }

		[LookupProperty("SubSysModuleFolder")]
		public virtual SysModuleFolder SubSysModuleFolder { get; set; }

		[SchemaProperty("SysModuleFolder")]
		public Guid SysModuleFolderId { get; set; }

		[LookupProperty("SysModuleFolder")]
		public virtual SysModuleFolder SysModuleFolder { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Position")]
		public int Position { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
