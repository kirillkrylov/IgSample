#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// SSO SAML provider (virtual)
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("SsoSamlProvider")]
	public class SsoSamlProvider: BaseModel {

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
		[SchemaProperty("SsoSettingsTemplate")]
		public Guid SsoSettingsTemplateId { get; set; }

		[LookupProperty("SsoSettingsTemplate")]
		public virtual SsoSettingsTemplate SsoSettingsTemplate { get; set; }

		/// <summary>
		/// Display name
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityID")]
		public string EntityID { get; set; }

		[SchemaProperty("IsDefault")]
		public bool IsDefault { get; set; }

		[SchemaProperty("UserType")]
		public Guid UserTypeId { get; set; }

		[LookupProperty("UserType")]
		public virtual SsoUserType UserType { get; set; }

		[SchemaProperty("SsoSecureOnly")]
		public bool SsoSecureOnly { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
