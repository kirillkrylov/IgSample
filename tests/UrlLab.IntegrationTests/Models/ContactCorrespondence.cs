#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ContactCorrespondence")]
	public class ContactCorrespondence: BaseModel {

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
		[SchemaProperty("SourceContactId")]
		public string SourceContactId { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("SourceAccount")]
		public Guid SourceAccountId { get; set; }

		[LookupProperty("SourceAccount")]
		public virtual SocialAccount SourceAccount { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Source")]
		public Guid SourceId { get; set; }

		[LookupProperty("Source")]
		public virtual CommunicationType Source { get; set; }

		[SchemaProperty("IsDeleted")]
		public bool IsDeleted { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SocialAccountName")]
		public string SocialAccountName { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
