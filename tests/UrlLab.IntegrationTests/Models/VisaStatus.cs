#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VisaStatus")]
	public class VisaStatus: BaseModel {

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
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("IsFinal")]
		public bool IsFinal { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of BaseVisa by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseVisa">See more about the BaseVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseVisa.StatusId))]
		public virtual List<BaseVisa> CollectionOfBaseVisaByStatus { get; set; }

		/// <summary>
		/// Collection of SysApproval by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysApproval">See more about the SysApproval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysApproval.StatusId))]
		public virtual List<SysApproval> CollectionOfSysApprovalByStatus { get; set; }

		/// <summary>
		/// Collection of VwVisa by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwVisa">See more about the VwVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwVisa.StatusId))]
		public virtual List<VwVisa> CollectionOfVwVisaByStatus { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
