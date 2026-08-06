#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("NonActualReason")]
	public class NonActualReason: BaseModel {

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

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountCommunication by column NonActualReasonId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountCommunication">See more about the AccountCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountCommunication.NonActualReasonId))]
		public virtual List<AccountCommunication> CollectionOfAccountCommunicationByNonActualReason { get; set; }

		/// <summary>
		/// Collection of BaseCommunication by column NonActualReasonId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCommunication">See more about the BaseCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCommunication.NonActualReasonId))]
		public virtual List<BaseCommunication> CollectionOfBaseCommunicationByNonActualReason { get; set; }

		/// <summary>
		/// Collection of ContactCommunication by column NonActualReasonId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCommunication">See more about the ContactCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCommunication.NonActualReasonId))]
		public virtual List<ContactCommunication> CollectionOfContactCommunicationByNonActualReason { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
