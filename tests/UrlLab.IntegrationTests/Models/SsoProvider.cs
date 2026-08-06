#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SsoProvider")]
	public class SsoProvider: BaseModel {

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

		[SchemaProperty("EnableAutoLogin")]
		public bool EnableAutoLogin { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SsoSettingsTemplate")]
		public Guid SsoSettingsTemplateId { get; set; }

		[LookupProperty("SsoSettingsTemplate")]
		public virtual SsoSettingsTemplate SsoSettingsTemplate { get; set; }

		[SchemaProperty("UserType")]
		public Guid UserTypeId { get; set; }

		[LookupProperty("UserType")]
		public virtual SsoUserType UserType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of OidcUserIdentity by column OidcProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OidcUserIdentity">See more about the OidcUserIdentity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OidcUserIdentity.OidcProviderId))]
		public virtual List<OidcUserIdentity> CollectionOfOidcUserIdentityByOidcProvider { get; set; }

		/// <summary>
		/// Collection of SsoBaseSettings by column SsoProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoBaseSettings">See more about the SsoBaseSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoBaseSettings.SsoProviderId))]
		public virtual List<SsoBaseSettings> CollectionOfSsoBaseSettingsBySsoProvider { get; set; }

		/// <summary>
		/// Collection of SsoOpenIdProvider by column SsoProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoOpenIdProvider">See more about the SsoOpenIdProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoOpenIdProvider.SsoProviderId))]
		public virtual List<SsoOpenIdProvider> CollectionOfSsoOpenIdProviderBySsoProvider { get; set; }

		/// <summary>
		/// Collection of SsoOpenIdSettings by column SsoProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoOpenIdSettings">See more about the SsoOpenIdSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoOpenIdSettings.SsoProviderId))]
		public virtual List<SsoOpenIdSettings> CollectionOfSsoOpenIdSettingsBySsoProvider { get; set; }

		/// <summary>
		/// Collection of SsoSamlProvider by column SsoProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSamlProvider">See more about the SsoSamlProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSamlProvider.SsoProviderId))]
		public virtual List<SsoSamlProvider> CollectionOfSsoSamlProviderBySsoProvider { get; set; }

		/// <summary>
		/// Collection of SsoSamlSettings by column SsoProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoSamlSettings">See more about the SsoSamlSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoSamlSettings.SsoProviderId))]
		public virtual List<SsoSamlSettings> CollectionOfSsoSamlSettingsBySsoProvider { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
