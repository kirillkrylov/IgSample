#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SsoIdentityProvider")]
	public class SsoIdentityProvider: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("DisplayName")]
		public string DisplayName { get; set; }

		[SchemaProperty("SingleLogoutServiceUrl")]
		public string SingleLogoutServiceUrl { get; set; }

		[SchemaProperty("SingleSignOnServiceUrl")]
		public string SingleSignOnServiceUrl { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AdditionalParams")]
		public string AdditionalParams { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PartnerCertificateThumbprint")]
		public string PartnerCertificateThumbprint { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual SsoIdentityType Type { get; set; }

		[SchemaProperty("UserType")]
		public Guid UserTypeId { get; set; }

		[LookupProperty("UserType")]
		public virtual SsoUserType UserType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SsoServiceProvider by column SsoIdentityProviderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SsoServiceProvider">See more about the SsoServiceProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SsoServiceProvider.SsoIdentityProviderId))]
		public virtual List<SsoServiceProvider> CollectionOfSsoServiceProviderBySsoIdentityProvider { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
