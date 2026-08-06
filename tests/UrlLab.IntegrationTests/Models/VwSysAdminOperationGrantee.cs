#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysAdminOperationGrantee")]
	public class VwSysAdminOperationGrantee: BaseModel {

		#region Schema Columns

		[SchemaProperty("CanExecute")]
		public bool CanExecute { get; set; }

		[SchemaProperty("SysAdminOperation")]
		public Guid SysAdminOperationId { get; set; }

		[LookupProperty("SysAdminOperation")]
		public virtual SysAdminOperation SysAdminOperation { get; set; }

		[SchemaProperty("SysAdminUnit")]
		public Guid SysAdminUnitId { get; set; }

		[LookupProperty("SysAdminUnit")]
		public virtual SysAdminUnit SysAdminUnit { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
