#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SsoUserType")]
	public class SsoUserType: BaseModel {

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

		[SchemaProperty("Value")]
		public int Value { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SsoIdentityProvider by column UserTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoIdentityProvider">See more about the SsoIdentityProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoIdentityProvider.UserTypeId))]
		public virtual List<SsoIdentityProvider> CollectionOfSsoIdentityProviderByUserType { get; set; }

		/// <summary>
		/// Collection of SsoProvider by column UserTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoProvider">See more about the SsoProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoProvider.UserTypeId))]
		public virtual List<SsoProvider> CollectionOfSsoProviderByUserType { get; set; }

		/// <summary>
		/// Collection of SsoSamlProvider by column UserTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSamlProvider">See more about the SsoSamlProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSamlProvider.UserTypeId))]
		public virtual List<SsoSamlProvider> CollectionOfSsoSamlProviderByUserType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
