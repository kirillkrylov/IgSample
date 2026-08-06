#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Settings for SAML
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("SsoSamlSettings")]
	public class SsoSamlSettings: BaseModel {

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

		[SchemaProperty("SsoProvider")]
		public Guid SsoProviderId { get; set; }

		[LookupProperty("SsoProvider")]
		public virtual SsoProvider SsoProvider { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AdditionalParams")]
		public string AdditionalParams { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PartnerCertificateThumbprint")]
		public string PartnerCertificateThumbprint { get; set; }

		[SchemaProperty("SingleSignOnServiceUrl")]
		public string SingleSignOnServiceUrl { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SingleLogoutServiceUrl")]
		public string SingleLogoutServiceUrl { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityID")]
		public string EntityID { get; set; }

		[SchemaProperty("SsoSecureOnly")]
		public bool SsoSecureOnly { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SamlIdpCertificate by column SsoSamlSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlIdpCertificate">See more about the SamlIdpCertificate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlIdpCertificate.SsoSamlSettingsId))]
		public virtual List<SamlIdpCertificate> CollectionOfSamlIdpCertificateBySsoSamlSettings { get; set; }

		/// <summary>
		/// Collection of SamlIdpCertificateView by column SsoSamlSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlIdpCertificateView">See more about the SamlIdpCertificateView model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlIdpCertificateView.SsoSamlSettingsId))]
		public virtual List<SamlIdpCertificateView> CollectionOfSamlIdpCertificateViewBySsoSamlSettings { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
