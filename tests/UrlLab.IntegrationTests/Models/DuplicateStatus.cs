#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("DuplicateStatus")]
	public class DuplicateStatus: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountDuplicate by column StatusOfDuplicateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountDuplicate">See more about the AccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountDuplicate.StatusOfDuplicateId))]
		public virtual List<AccountDuplicate> CollectionOfAccountDuplicateByStatusOfDuplicate { get; set; }

		/// <summary>
		/// Collection of ContactDuplicate by column StatusOfDuplicateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactDuplicate">See more about the ContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactDuplicate.StatusOfDuplicateId))]
		public virtual List<ContactDuplicate> CollectionOfContactDuplicateByStatusOfDuplicate { get; set; }

		/// <summary>
		/// Collection of VwAccountDuplicate by column StatusOfDuplicateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAccountDuplicate">See more about the VwAccountDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAccountDuplicate.StatusOfDuplicateId))]
		public virtual List<VwAccountDuplicate> CollectionOfVwAccountDuplicateByStatusOfDuplicate { get; set; }

		/// <summary>
		/// Collection of VwContactDuplicate by column StatusOfDuplicateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwContactDuplicate">See more about the VwContactDuplicate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwContactDuplicate.StatusOfDuplicateId))]
		public virtual List<VwContactDuplicate> CollectionOfVwContactDuplicateByStatusOfDuplicate { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
