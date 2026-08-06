#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Vendor Application Status
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("UsrVendorApplicationStatus")]
	public class UsrVendorApplicationStatus: BaseModel {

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

		/// <summary>
		/// Status
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UsrName")]
		public string UsrName { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of UsrVendorApplication by column UsrStatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorApplication">See more about the UsrVendorApplication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorApplication.UsrStatusId))]
		public virtual List<UsrVendorApplication> CollectionOfUsrVendorApplicationByUsrStatus { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
