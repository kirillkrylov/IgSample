#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ContactCommunication")]
	public class ContactCommunication: BaseModel {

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
		[SchemaProperty("CommunicationType")]
		public Guid CommunicationTypeId { get; set; }

		[LookupProperty("CommunicationType")]
		public virtual CommunicationType CommunicationType { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Number")]
		public string Number { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SocialMediaId")]
		public string SocialMediaId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SearchNumber")]
		public string SearchNumber { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("IsCreatedBySynchronization")]
		public bool IsCreatedBySynchronization { get; set; }

		[SchemaProperty("ExternalCommunicationType")]
		public string ExternalCommunicationType { get; set; }

		[SchemaProperty("Primary")]
		public bool Primary { get; set; }

		[SchemaProperty("NonActual")]
		public bool NonActual { get; set; }

		[SchemaProperty("NonActualReason")]
		public Guid NonActualReasonId { get; set; }

		[LookupProperty("NonActualReason")]
		public virtual NonActualReason NonActualReason { get; set; }

		[SchemaProperty("DateSetNonActual")]
		public DateTime DateSetNonActual { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
