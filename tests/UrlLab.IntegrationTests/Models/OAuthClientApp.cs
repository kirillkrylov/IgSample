#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("OAuthClientApp")]
	public class OAuthClientApp: BaseModel {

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

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ClientId")]
		public string ClientId { get; set; }

		[SchemaProperty("ClientSecret")]
		public String ClientSecret { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RedirectUrl")]
		public string RedirectUrl { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[Url(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("ApplicationUrl")]
		public string ApplicationUrl { get; set; }

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		[SchemaProperty("SystemUser")]
		public Guid SystemUserId { get; set; }

		[LookupProperty("SystemUser")]
		public virtual SysAdminUnit SystemUser { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("GrantType")]
		public Guid GrantTypeId { get; set; }

		[LookupProperty("GrantType")]
		public virtual OAuthGrantType GrantType { get; set; }

		[SchemaProperty("Logo")]
		public string LogoId { get; set; }

		[LookupProperty("Logo")]
		public virtual SysImage Logo { get; set; }

		/// <summary>
		/// Specifies whether a proof key can be sent using plain method
		/// </summary>
		[SchemaProperty("AllowPlainTextPkce")]
		public bool AllowPlainTextPkce { get; set; }

		/// <summary>
		/// Specifies whether a proof key is required for authorization code based token requests
		/// </summary>
		[SchemaProperty("RequirePKCE")]
		public bool RequirePKCE { get; set; }

		/// <summary>
		/// If set to false, no client secret is needed to request tokens at the token endpoint
		/// </summary>
		[SchemaProperty("IsPublic")]
		public bool IsPublic { get; set; }

		/// <summary>
		/// Controls the consent screen during the Authorization Code flow: ask consent on every connection, remember consent until access is revoked, or bypass consent for trusted applications.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ConsentMode")]
		public Guid ConsentModeId { get; set; }

		/// <inheritdoc cref="ConsentModeId"/>
		[LookupProperty("ConsentMode")]
		public virtual OAuthConsentMode ConsentMode { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		[LookupProperty("Status")]
		public virtual OAuthClientAppStatus Status { get; set; }

		[SchemaProperty("GenerateClientId")]
		public bool GenerateClientId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of OAuthAppAllowedUser by column OAuthClientAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppAllowedUser">See more about the OAuthAppAllowedUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppAllowedUser.OAuthClientAppId))]
		public virtual List<OAuthAppAllowedUser> CollectionOfOAuthAppAllowedUserByOAuthClientApp { get; set; }

		/// <summary>
		/// Collection of OAuthDelegationGrant by column CallerOAuthClientAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant">See more about the OAuthDelegationGrant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant.CallerOAuthClientAppId))]
		public virtual List<OAuthDelegationGrant> CollectionOfOAuthDelegationGrantByCallerOAuthClientApp { get; set; }

		/// <summary>
		/// Collection of OAuthDelegationGrant by column OAuthClientAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant">See more about the OAuthDelegationGrant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant.OAuthClientAppId))]
		public virtual List<OAuthDelegationGrant> CollectionOfOAuthDelegationGrantByOAuthClientApp { get; set; }

		/// <summary>
		/// Collection of OAuthGrantTypeInClient by column OAuthClientAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthGrantTypeInClient">See more about the OAuthGrantTypeInClient model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthGrantTypeInClient.OAuthClientAppId))]
		public virtual List<OAuthGrantTypeInClient> CollectionOfOAuthGrantTypeInClientByOAuthClientApp { get; set; }

		/// <summary>
		/// Collection of OAuthResourceInClient by column OAuthClientId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthResourceInClient">See more about the OAuthResourceInClient model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthResourceInClient.OAuthClientId))]
		public virtual List<OAuthResourceInClient> CollectionOfOAuthResourceInClientByOAuthClient { get; set; }

		/// <summary>
		/// Collection of OAuthTokenExchangeTrustedClientApp by column OAuthClientAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthTokenExchangeTrustedClientApp">See more about the OAuthTokenExchangeTrustedClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthTokenExchangeTrustedClientApp.OAuthClientAppId))]
		public virtual List<OAuthTokenExchangeTrustedClientApp> CollectionOfOAuthTokenExchangeTrustedClientAppByOAuthClientApp { get; set; }

		/// <summary>
		/// Collection of RedirectUrlInOAuthClientApp by column OAuthClientAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RedirectUrlInOAuthClientApp">See more about the RedirectUrlInOAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RedirectUrlInOAuthClientApp.OAuthClientAppId))]
		public virtual List<RedirectUrlInOAuthClientApp> CollectionOfRedirectUrlInOAuthClientAppByOAuthClientApp { get; set; }

		/// <summary>
		/// Collection of SysUserSession by column OAuthClientAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserSession">See more about the SysUserSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserSession.OAuthClientAppId))]
		public virtual List<SysUserSession> CollectionOfSysUserSessionByOAuthClientApp { get; set; }

		/// <summary>
		/// Collection of UserOAuthSharedAccess by column OAuthClientAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UserOAuthSharedAccess">See more about the UserOAuthSharedAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UserOAuthSharedAccess.OAuthClientAppId))]
		public virtual List<UserOAuthSharedAccess> CollectionOfUserOAuthSharedAccessByOAuthClientApp { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
