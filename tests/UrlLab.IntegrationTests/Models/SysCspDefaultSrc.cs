#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysCspDefaultSrc")]
	public class SysCspDefaultSrc: BaseModel {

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
		[SchemaProperty("Source")]
		public string Source { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysCspDefSrcInDirectv by column CspDefaultSourceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCspDefSrcInDirectv">See more about the SysCspDefSrcInDirectv model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCspDefSrcInDirectv.CspDefaultSourceId))]
		public virtual List<SysCspDefSrcInDirectv> CollectionOfSysCspDefSrcInDirectvByCspDefaultSource { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
