#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("UsrVendorEvidence")]
	public class UsrVendorEvidence: BaseModel {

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
		[SchemaProperty("UsrVendorApplication")]
		public Guid UsrVendorApplicationId { get; set; }

		[LookupProperty("UsrVendorApplication")]
		public virtual UsrVendorApplication UsrVendorApplication { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UsrFileName")]
		public string UsrFileName { get; set; }

		[SchemaProperty("UsrUploadedOn")]
		public DateTime UsrUploadedOn { get; set; }

		/// <summary>
		/// Evidence Status
		/// </summary>
		[SchemaProperty("UsrStatus")]
		public Guid UsrStatusId { get; set; }

		/// <inheritdoc cref="UsrStatusId"/>
		[LookupProperty("UsrStatus")]
		public virtual UsrVendorEvidenceStatus UsrStatus { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("UsrEvidenceDocumentType")]
		public Guid UsrEvidenceDocumentTypeId { get; set; }

		[LookupProperty("UsrEvidenceDocumentType")]
		public virtual UsrVendorDocumentType UsrEvidenceDocumentType { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
