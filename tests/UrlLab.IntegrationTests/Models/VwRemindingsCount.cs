#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwRemindingsCount")]
	public class VwRemindingsCount: BaseModel {

		#region Schema Columns

		[SchemaProperty("RemindingsCount")]
		public int RemindingsCount { get; set; }

		[SchemaProperty("EmailsCount")]
		public int EmailsCount { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("SysAdminUnit")]
		public Guid SysAdminUnitId { get; set; }

		[LookupProperty("SysAdminUnit")]
		public virtual SysAdminUnit SysAdminUnit { get; set; }

		[SchemaProperty("VisaCount")]
		public int VisaCount { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
