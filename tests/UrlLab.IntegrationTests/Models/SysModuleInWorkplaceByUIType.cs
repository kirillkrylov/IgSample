#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Section in workplace by UI type
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleInWorkplaceByUIType")]
	public class SysModuleInWorkplaceByUIType: BaseModel {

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

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysWorkplace")]
		public Guid SysWorkplaceId { get; set; }

		[LookupProperty("SysWorkplace")]
		public virtual SysWorkplace SysWorkplace { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysModule")]
		public Guid SysModuleId { get; set; }

		[LookupProperty("SysModule")]
		public virtual SysModule SysModule { get; set; }

		/// <summary>
		/// UI type of section
		/// </summary>
		[SchemaProperty("SectionUIType")]
		public Guid SectionUITypeId { get; set; }

		/// <inheritdoc cref="SectionUITypeId"/>
		[LookupProperty("SectionUIType")]
		public virtual SectionUIType SectionUIType { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
