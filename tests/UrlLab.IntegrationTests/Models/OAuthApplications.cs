#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("OAuthApplications")]
	public class OAuthApplications: BaseModel {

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

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AppClassName")]
		public string AppClassName { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ClientId")]
		public string ClientId { get; set; }

		[SchemaProperty("SecretKey")]
		public String SecretKey { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ClientClassName")]
		public string ClientClassName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("AuthorizeUrl")]
		public string AuthorizeUrl { get; set; }

		[SchemaProperty("TokenUrl")]
		public string TokenUrl { get; set; }

		[SchemaProperty("RevokeTokenUrl")]
		public string RevokeTokenUrl { get; set; }

		[SchemaProperty("UseSharedUser")]
		public bool UseSharedUser { get; set; }

		[SchemaProperty("SharedUser")]
		public Guid SharedUserId { get; set; }

		[LookupProperty("SharedUser")]
		public virtual SysAdminUnit SharedUser { get; set; }

		/// <summary>
		/// Image
		/// </summary>
		[SchemaProperty("Image")]
		public string ImageId { get; set; }

		/// <inheritdoc cref="ImageId"/>
		[LookupProperty("Image")]
		public virtual SysImage Image { get; set; }

		[SchemaProperty("CredentialsLocationInRequest")]
		public int CredentialsLocationInRequest { get; set; }

		[SchemaProperty("AccessType")]
		public int AccessType { get; set; }

		[SchemaProperty("TenantId")]
		public string TenantId { get; set; }

		[SchemaProperty("AuthFlow")]
		public int AuthFlow { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of MailServer by column OAuthApplicationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServer">See more about the MailServer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServer.OAuthApplicationId))]
		public virtual List<MailServer> CollectionOfMailServerByOAuthApplication { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFile by column OAuth20AppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFile">See more about the OAuth20AppFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFile.OAuth20AppId))]
		public virtual List<OAuth20AppFile> CollectionOfOAuth20AppFileByOAuth20App { get; set; }

		/// <summary>
		/// Collection of OAuth20AppInFolder by column OAuth20AppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppInFolder">See more about the OAuth20AppInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppInFolder.OAuth20AppId))]
		public virtual List<OAuth20AppInFolder> CollectionOfOAuth20AppInFolderByOAuth20App { get; set; }

		/// <summary>
		/// Collection of OAuth20AppInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppInTag">See more about the OAuth20AppInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppInTag.EntityId))]
		public virtual List<OAuth20AppInTag> CollectionOfOAuth20AppInTagByEntity { get; set; }

		/// <summary>
		/// Collection of OAuthAppExtraParams by column OAuth20AppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppExtraParams">See more about the OAuthAppExtraParams model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppExtraParams.OAuth20AppId))]
		public virtual List<OAuthAppExtraParams> CollectionOfOAuthAppExtraParamsByOAuth20App { get; set; }

		/// <summary>
		/// Collection of OAuthAppScope by column OAuth20AppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppScope">See more about the OAuthAppScope model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppScope.OAuth20AppId))]
		public virtual List<OAuthAppScope> CollectionOfOAuthAppScopeByOAuth20App { get; set; }

		/// <summary>
		/// Collection of OAuthTokenStorage by column OAuthAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthTokenStorage">See more about the OAuthTokenStorage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthTokenStorage.OAuthAppId))]
		public virtual List<OAuthTokenStorage> CollectionOfOAuthTokenStorageByOAuthApp { get; set; }

		/// <summary>
		/// Collection of VwOAuthAppUser by column OAuthAppId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwOAuthAppUser">See more about the VwOAuthAppUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwOAuthAppUser.OAuthAppId))]
		public virtual List<VwOAuthAppUser> CollectionOfVwOAuthAppUserByOAuthApp { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
