#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysEntitySchemaRecordDefRight")]
	public class SysEntitySchemaRecordDefRight: BaseModel {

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
		[SchemaProperty("Author")]
		public Guid AuthorId { get; set; }

		[LookupProperty("Author")]
		public virtual VwSysAdminUnit Author { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Grantee")]
		public Guid GranteeId { get; set; }

		[LookupProperty("Grantee")]
		public virtual VwSysAdminUnit Grantee { get; set; }

		[SchemaProperty("Operation")]
		public Guid OperationId { get; set; }

		[LookupProperty("Operation")]
		public virtual EntitySchemaRecRightOperation Operation { get; set; }

		[SchemaProperty("RightLevel")]
		public Guid RightLevelId { get; set; }

		[LookupProperty("RightLevel")]
		public virtual SysEntitySchemaRecOprRightLvl RightLevel { get; set; }

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SubjectSchemaUId")]
		public Guid SubjectSchemaUId { get; set; }

		[SchemaProperty("DoNotApplyForManager")]
		public bool DoNotApplyForManager { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
