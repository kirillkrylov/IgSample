#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysDetail")]
	public class SysDetail: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("DetailSchemaUId")]
		public Guid DetailSchemaUId { get; set; }

		[SchemaProperty("EntitySchemaUId")]
		public Guid EntitySchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ProcessInDetails by column SysDetailId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProcessInDetails">See more about the ProcessInDetails model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProcessInDetails.SysDetailId))]
		public virtual List<ProcessInDetails> CollectionOfProcessInDetailsBySysDetail { get; set; }

		/// <summary>
		/// Collection of SspPageDetail by column SysDetailId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SspPageDetail">See more about the SspPageDetail model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SspPageDetail.SysDetailId))]
		public virtual List<SspPageDetail> CollectionOfSspPageDetailBySysDetail { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
