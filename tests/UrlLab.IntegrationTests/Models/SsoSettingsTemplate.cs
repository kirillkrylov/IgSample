#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SsoSettingsTemplate")]
	public class SsoSettingsTemplate: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ProviderType")]
		public Guid ProviderTypeId { get; set; }

		[LookupProperty("ProviderType")]
		public virtual SsoProviderType ProviderType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SsoOpenIdProvider by column SsoSettingsTemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoOpenIdProvider">See more about the SsoOpenIdProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoOpenIdProvider.SsoSettingsTemplateId))]
		public virtual List<SsoOpenIdProvider> CollectionOfSsoOpenIdProviderBySsoSettingsTemplate { get; set; }

		/// <summary>
		/// Collection of SsoProvider by column SsoSettingsTemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoProvider">See more about the SsoProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoProvider.SsoSettingsTemplateId))]
		public virtual List<SsoProvider> CollectionOfSsoProviderBySsoSettingsTemplate { get; set; }

		/// <summary>
		/// Collection of SsoSamlProvider by column SsoSettingsTemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSamlProvider">See more about the SsoSamlProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSamlProvider.SsoSettingsTemplateId))]
		public virtual List<SsoSamlProvider> CollectionOfSsoSamlProviderBySsoSettingsTemplate { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
