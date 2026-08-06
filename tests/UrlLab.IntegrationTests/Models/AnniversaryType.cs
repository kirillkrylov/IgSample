#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("AnniversaryType")]
	public class AnniversaryType: BaseModel {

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
		/// Collection of AccountAnniversary by column AnniversaryTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAnniversary">See more about the AccountAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAnniversary.AnniversaryTypeId))]
		public virtual List<AccountAnniversary> CollectionOfAccountAnniversaryByAnniversaryType { get; set; }

		/// <summary>
		/// Collection of BaseAnniversary by column AnniversaryTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseAnniversary">See more about the BaseAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseAnniversary.AnniversaryTypeId))]
		public virtual List<BaseAnniversary> CollectionOfBaseAnniversaryByAnniversaryType { get; set; }

		/// <summary>
		/// Collection of ContactAnniversary by column AnniversaryTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAnniversary">See more about the ContactAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAnniversary.AnniversaryTypeId))]
		public virtual List<ContactAnniversary> CollectionOfContactAnniversaryByAnniversaryType { get; set; }

		/// <summary>
		/// Collection of VwAnniversary by column AnniversaryTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwAnniversary">See more about the VwAnniversary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwAnniversary.AnniversaryTypeId))]
		public virtual List<VwAnniversary> CollectionOfVwAnniversaryByAnniversaryType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
