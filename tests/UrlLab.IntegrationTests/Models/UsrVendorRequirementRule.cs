#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("UsrVendorRequirementRule")]
	public class UsrVendorRequirementRule: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UsrName")]
		public string UsrName { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("UsrCountry")]
		public Guid UsrCountryId { get; set; }

		[LookupProperty("UsrCountry")]
		public virtual Country UsrCountry { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("UsrMinimumSpend")]
		public decimal UsrMinimumSpend { get; set; }

		[SchemaProperty("UsrMaximumSpend")]
		public decimal UsrMaximumSpend { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UsrRequiredDocuments")]
		public string UsrRequiredDocuments { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("UsrIsActive")]
		public bool UsrIsActive { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of UsrVendorRequirementDocument by column UsrVendorRequirementRuleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorRequirementDocument">See more about the UsrVendorRequirementDocument model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorRequirementDocument.UsrVendorRequirementRuleId))]
		public virtual List<UsrVendorRequirementDocument> CollectionOfUsrVendorRequirementDocumentByUsrVendorRequirementRule { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
