#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("UsrVendorApplication")]
	public class UsrVendorApplication: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UsrLegalName")]
		public string UsrLegalName { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UsrTaxIdentifier")]
		public string UsrTaxIdentifier { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UsrCountryCode")]
		public string UsrCountryCode { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("UsrExpectedMonthlySpend")]
		public decimal UsrExpectedMonthlySpend { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UsrPrimaryContactName")]
		public string UsrPrimaryContactName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[EmailAddress(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("UsrPrimaryContactEmail")]
		public string UsrPrimaryContactEmail { get; set; }

		[SchemaProperty("UsrSubmittedOn")]
		public DateTime UsrSubmittedOn { get; set; }

		/// <summary>
		/// Application status
		/// </summary>
		[SchemaProperty("UsrStatus")]
		public Guid UsrStatusId { get; set; }

		/// <inheritdoc cref="UsrStatusId"/>
		[LookupProperty("UsrStatus")]
		public virtual UsrVendorApplicationStatus UsrStatus { get; set; }

		/// <summary>
		/// Unique identifier of vendor in oDoo
		/// </summary>
		[SchemaProperty("UsrOdooVendorId")]
		public int UsrOdooVendorId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[Url(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("UsrOdooVendor")]
		public string UsrOdooVendor { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of UsrVendorEvidence by column UsrVendorApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UsrVendorEvidence">See more about the UsrVendorEvidence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UsrVendorEvidence.UsrVendorApplicationId))]
		public virtual List<UsrVendorEvidence> CollectionOfUsrVendorEvidenceByUsrVendorApplication { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
