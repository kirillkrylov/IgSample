#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysAdminUnit")]
	public class SysAdminUnit: BaseModel {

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

		[SchemaProperty("SysAdminUnitTypeValue")]
		public int SysAdminUnitTypeValue { get; set; }

		[SchemaProperty("ParentRole")]
		public Guid ParentRoleId { get; set; }

		[LookupProperty("ParentRole")]
		public virtual SysAdminUnit ParentRole { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		[SchemaProperty("IsDirectoryEntry")]
		public bool IsDirectoryEntry { get; set; }

		[SchemaProperty("TimeZoneId")]
		public string TimeZoneId { get; set; }

		[SchemaProperty("UserPassword")]
		public String UserPassword { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("SynchronizeWithLDAP")]
		public bool SynchronizeWithLDAP { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LDAPEntry")]
		public string LDAPEntry { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LDAPEntryId")]
		public string LDAPEntryId { get; set; }

		[SchemaProperty("LDAPEntryDN")]
		public string LDAPEntryDN { get; set; }

		[SchemaProperty("LoggedIn")]
		public bool LoggedIn { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysCulture")]
		public Guid SysCultureId { get; set; }

		[LookupProperty("SysCulture")]
		public virtual SysCulture SysCulture { get; set; }

		[SchemaProperty("LoginAttemptCount")]
		public int LoginAttemptCount { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SourceControlLogin")]
		public string SourceControlLogin { get; set; }

		[SchemaProperty("SourceControlPassword")]
		public String SourceControlPassword { get; set; }

		[SchemaProperty("PasswordExpireDate")]
		public DateTime PasswordExpireDate { get; set; }

		[SchemaProperty("HomePage")]
		public Guid HomePageId { get; set; }

		[LookupProperty("HomePage")]
		public virtual SysModule HomePage { get; set; }

		[SchemaProperty("ConnectionType")]
		public int ConnectionType { get; set; }

		[SchemaProperty("UnblockTime")]
		public DateTime UnblockTime { get; set; }

		[SchemaProperty("ForceChangePassword")]
		public bool ForceChangePassword { get; set; }

		[SchemaProperty("LDAPElement")]
		public Guid LDAPElementId { get; set; }

		[LookupProperty("LDAPElement")]
		public virtual LDAPElement LDAPElement { get; set; }

		[SchemaProperty("DateTimeFormat")]
		public Guid DateTimeFormatId { get; set; }

		[LookupProperty("DateTimeFormat")]
		public virtual SysLanguage DateTimeFormat { get; set; }

		[SchemaProperty("SessionTimeout")]
		public int SessionTimeout { get; set; }

		[SchemaProperty("PortalAccount")]
		public Guid PortalAccountId { get; set; }

		[LookupProperty("PortalAccount")]
		public virtual Account PortalAccount { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Email")]
		public string Email { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("OpenIDSub")]
		public string OpenIDSub { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[Phone(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("Phone")]
		public string Phone { get; set; }

		[SchemaProperty("WeekFirstDay")]
		public Guid WeekFirstDayId { get; set; }

		[LookupProperty("WeekFirstDay")]
		public virtual WeekFirstDay WeekFirstDay { get; set; }

		[SchemaProperty("NumberFormat")]
		public Guid NumberFormatId { get; set; }

		[LookupProperty("NumberFormat")]
		public virtual SysNumberFormat NumberFormat { get; set; }

		[SchemaProperty("MobileHomePage")]
		public Guid MobileHomePageId { get; set; }

		[LookupProperty("MobileHomePage")]
		public virtual SysSchema MobileHomePage { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AdminUnitFeatureState by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AdminUnitFeatureState">See more about the AdminUnitFeatureState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AdminUnitFeatureState.SysAdminUnitId))]
		public virtual List<AdminUnitFeatureState> CollectionOfAdminUnitFeatureStateBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of AIManagement by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AIManagement">See more about the AIManagement model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AIManagement.SysAdminUnitId))]
		public virtual List<AIManagement> CollectionOfAIManagementBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of AppFeatureState by column AdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AppFeatureState">See more about the AppFeatureState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AppFeatureState.AdminUnitId))]
		public virtual List<AppFeatureState> CollectionOfAppFeatureStateByAdminUnit { get; set; }

		/// <summary>
		/// Collection of BaseVisa by column DelegatedFromId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseVisa">See more about the BaseVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseVisa.DelegatedFromId))]
		public virtual List<BaseVisa> CollectionOfBaseVisaByDelegatedFrom { get; set; }

		/// <summary>
		/// Collection of BaseVisa by column VisaOwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseVisa">See more about the BaseVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseVisa.VisaOwnerId))]
		public virtual List<BaseVisa> CollectionOfBaseVisaByVisaOwner { get; set; }

		/// <summary>
		/// Collection of Calendar by column UserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Calendar">See more about the Calendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Calendar.UserId))]
		public virtual List<Calendar> CollectionOfCalendarByUser { get; set; }

		/// <summary>
		/// Collection of ChatQueueOperator by column OperatorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatQueueOperator">See more about the ChatQueueOperator model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatQueueOperator.OperatorId))]
		public virtual List<ChatQueueOperator> CollectionOfChatQueueOperatorByOperator { get; set; }

		/// <summary>
		/// Collection of CompilationHistory by column StartedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CompilationHistory">See more about the CompilationHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CompilationHistory.StartedById))]
		public virtual List<CompilationHistory> CollectionOfCompilationHistoryByStartedBy { get; set; }

		/// <summary>
		/// Collection of ConnectedOAuthClientApp by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConnectedOAuthClientApp">See more about the ConnectedOAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConnectedOAuthClientApp.SysUserId))]
		public virtual List<ConnectedOAuthClientApp> CollectionOfConnectedOAuthClientAppBySysUser { get; set; }

		/// <summary>
		/// Collection of CopilotSessionEnt by column UserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CopilotSessionEnt">See more about the CopilotSessionEnt model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CopilotSessionEnt.UserId))]
		public virtual List<CopilotSessionEnt> CollectionOfCopilotSessionEntByUser { get; set; }

		/// <summary>
		/// Collection of EmailDefRights by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailDefRights">See more about the EmailDefRights model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailDefRights.SysAdminUnitId))]
		public virtual List<EmailDefRights> CollectionOfEmailDefRightsBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of FolderFavorite by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderFavorite">See more about the FolderFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderFavorite.SysAdminUnitId))]
		public virtual List<FolderFavorite> CollectionOfFolderFavoriteBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of FolderTreeFavorite by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTreeFavorite">See more about the FolderTreeFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTreeFavorite.SysAdminUnitId))]
		public virtual List<FolderTreeFavorite> CollectionOfFolderTreeFavoriteBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of MailboxSyncSettings by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSyncSettings">See more about the MailboxSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSyncSettings.SysAdminUnitId))]
		public virtual List<MailboxSyncSettings> CollectionOfMailboxSyncSettingsBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of MultiDeleteQueue by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MultiDeleteQueue">See more about the MultiDeleteQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MultiDeleteQueue.SysAdminUnitId))]
		public virtual List<MultiDeleteQueue> CollectionOfMultiDeleteQueueBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of OAuthAppAllowedUser by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthAppAllowedUser">See more about the OAuthAppAllowedUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthAppAllowedUser.SysUserId))]
		public virtual List<OAuthAppAllowedUser> CollectionOfOAuthAppAllowedUserBySysUser { get; set; }

		/// <summary>
		/// Collection of OAuthApplications by column SharedUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthApplications">See more about the OAuthApplications model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthApplications.SharedUserId))]
		public virtual List<OAuthApplications> CollectionOfOAuthApplicationsBySharedUser { get; set; }

		/// <summary>
		/// Collection of OAuthClientApp by column SystemUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthClientApp">See more about the OAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthClientApp.SystemUserId))]
		public virtual List<OAuthClientApp> CollectionOfOAuthClientAppBySystemUser { get; set; }

		/// <summary>
		/// Collection of OAuthDelegationGrant by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant">See more about the OAuthDelegationGrant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthDelegationGrant.SysUserId))]
		public virtual List<OAuthDelegationGrant> CollectionOfOAuthDelegationGrantBySysUser { get; set; }

		/// <summary>
		/// Collection of OAuthTokenExchangeTrustedClientApp by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthTokenExchangeTrustedClientApp">See more about the OAuthTokenExchangeTrustedClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthTokenExchangeTrustedClientApp.SysUserId))]
		public virtual List<OAuthTokenExchangeTrustedClientApp> CollectionOfOAuthTokenExchangeTrustedClientAppBySysUser { get; set; }

		/// <summary>
		/// Collection of OAuthTokenStorage by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthTokenStorage">See more about the OAuthTokenStorage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthTokenStorage.SysUserId))]
		public virtual List<OAuthTokenStorage> CollectionOfOAuthTokenStorageBySysUser { get; set; }

		/// <summary>
		/// Collection of OidcUserIdentity by column UserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OidcUserIdentity">See more about the OidcUserIdentity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OidcUserIdentity.UserId))]
		public virtual List<OidcUserIdentity> CollectionOfOidcUserIdentityByUser { get; set; }

		/// <summary>
		/// Collection of OmniChat by column DirectedOperatorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.DirectedOperatorId))]
		public virtual List<OmniChat> CollectionOfOmniChatByDirectedOperator { get; set; }

		/// <summary>
		/// Collection of OmniChat by column OperatorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.OperatorId))]
		public virtual List<OmniChat> CollectionOfOmniChatByOperator { get; set; }

		/// <summary>
		/// Collection of OperatorSession by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorSession">See more about the OperatorSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorSession.SysUserId))]
		public virtual List<OperatorSession> CollectionOfOperatorSessionBySysUser { get; set; }

		/// <summary>
		/// Collection of OperatorTemplateUsage by column OperatorId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorTemplateUsage">See more about the OperatorTemplateUsage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorTemplateUsage.OperatorId))]
		public virtual List<OperatorTemplateUsage> CollectionOfOperatorTemplateUsageByOperator { get; set; }

		/// <summary>
		/// Collection of OptionalFuncSspRole by column FuncRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OptionalFuncSspRole">See more about the OptionalFuncSspRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OptionalFuncSspRole.FuncRoleId))]
		public virtual List<OptionalFuncSspRole> CollectionOfOptionalFuncSspRoleByFuncRole { get; set; }

		/// <summary>
		/// Collection of OptionalFuncSspRole by column OrgRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OptionalFuncSspRole">See more about the OptionalFuncSspRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OptionalFuncSspRole.OrgRoleId))]
		public virtual List<OptionalFuncSspRole> CollectionOfOptionalFuncSspRoleByOrgRole { get; set; }

		/// <summary>
		/// Collection of OrganizationProperty by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OrganizationProperty">See more about the OrganizationProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OrganizationProperty.SysAdminUnitId))]
		public virtual List<OrganizationProperty> CollectionOfOrganizationPropertyBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of PushNotificationToken by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PushNotificationToken">See more about the PushNotificationToken model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PushNotificationToken.SysAdminUnitId))]
		public virtual List<PushNotificationToken> CollectionOfPushNotificationTokenBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of QuickAddMenuSettings by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.QuickAddMenuSettings">See more about the QuickAddMenuSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.QuickAddMenuSettings.SysAdminUnitId))]
		public virtual List<QuickAddMenuSettings> CollectionOfQuickAddMenuSettingsBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SecFolderTreeFavorite by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SecFolderTreeFavorite">See more about the SecFolderTreeFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SecFolderTreeFavorite.SysAdminUnitId))]
		public virtual List<SecFolderTreeFavorite> CollectionOfSecFolderTreeFavoriteBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SecuredFolderFavorite by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SecuredFolderFavorite">See more about the SecuredFolderFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SecuredFolderFavorite.SysAdminUnitId))]
		public virtual List<SecuredFolderFavorite> CollectionOfSecuredFolderFavoriteBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SocialAccount by column UserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialAccount">See more about the SocialAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialAccount.UserId))]
		public virtual List<SocialAccount> CollectionOfSocialAccountByUser { get; set; }

		/// <summary>
		/// Collection of SocialChannelPublisher by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelPublisher">See more about the SocialChannelPublisher model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelPublisher.SysAdminUnitId))]
		public virtual List<SocialChannelPublisher> CollectionOfSocialChannelPublisherBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SocialFeedFavoriteTpl by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialFeedFavoriteTpl">See more about the SocialFeedFavoriteTpl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialFeedFavoriteTpl.SysAdminUnitId))]
		public virtual List<SocialFeedFavoriteTpl> CollectionOfSocialFeedFavoriteTplBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SocialLike by column UserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialLike">See more about the SocialLike model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialLike.UserId))]
		public virtual List<SocialLike> CollectionOfSocialLikeByUser { get; set; }

		/// <summary>
		/// Collection of SocialSubscription by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialSubscription">See more about the SocialSubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialSubscription.SysAdminUnitId))]
		public virtual List<SocialSubscription> CollectionOfSocialSubscriptionBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SocialUnsubscription by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialUnsubscription">See more about the SocialUnsubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialUnsubscription.SysAdminUnitId))]
		public virtual List<SocialUnsubscription> CollectionOfSocialUnsubscriptionBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationGrantee by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationGrantee">See more about the SysAdminOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationGrantee.SysAdminUnitId))]
		public virtual List<SysAdminOperationGrantee> CollectionOfSysAdminOperationGranteeBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column ParentRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.ParentRoleId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByParentRole { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInFolder by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInFolder">See more about the SysAdminUnitInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInFolder.SysAdminUnitId))]
		public virtual List<SysAdminUnitInFolder> CollectionOfSysAdminUnitInFolderBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInRole by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInRole">See more about the SysAdminUnitInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInRole.SysAdminUnitId))]
		public virtual List<SysAdminUnitInRole> CollectionOfSysAdminUnitInRoleBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitInWorkplace by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInWorkplace">See more about the SysAdminUnitInWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInWorkplace.SysAdminUnitId))]
		public virtual List<SysAdminUnitInWorkplace> CollectionOfSysAdminUnitInWorkplaceBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitIPRange by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitIPRange">See more about the SysAdminUnitIPRange model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitIPRange.SysAdminUnitId))]
		public virtual List<SysAdminUnitIPRange> CollectionOfSysAdminUnitIPRangeBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysAlmRole by column RoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAlmRole">See more about the SysAlmRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAlmRole.RoleId))]
		public virtual List<SysAlmRole> CollectionOfSysAlmRoleByRole { get; set; }

		/// <summary>
		/// Collection of SysApproval by column DelegatedFromId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysApproval">See more about the SysApproval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysApproval.DelegatedFromId))]
		public virtual List<SysApproval> CollectionOfSysApprovalByDelegatedFrom { get; set; }

		/// <summary>
		/// Collection of SysApproval by column VisaOwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysApproval">See more about the SysApproval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysApproval.VisaOwnerId))]
		public virtual List<SysApproval> CollectionOfSysApprovalByVisaOwner { get; set; }

		/// <summary>
		/// Collection of SysBaseSchemaOperationRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBaseSchemaOperationRight">See more about the SysBaseSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBaseSchemaOperationRight.SysAdminUnitId))]
		public virtual List<SysBaseSchemaOperationRight> CollectionOfSysBaseSchemaOperationRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysEntityOperationGrantee by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntityOperationGrantee">See more about the SysEntityOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntityOperationGrantee.SysAdminUnitId))]
		public virtual List<SysEntityOperationGrantee> CollectionOfSysEntityOperationGranteeBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaOperationRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaOperationRight">See more about the SysEntitySchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaOperationRight.SysAdminUnitId))]
		public virtual List<SysEntitySchemaOperationRight> CollectionOfSysEntitySchemaOperationRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecordRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordRight">See more about the SysEntitySchemaRecordRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordRight.SysAdminUnitId))]
		public virtual List<SysEntitySchemaRecordRight> CollectionOfSysEntitySchemaRecordRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysExtServiceOperationRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysExtServiceOperationRight">See more about the SysExtServiceOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysExtServiceOperationRight.SysAdminUnitId))]
		public virtual List<SysExtServiceOperationRight> CollectionOfSysExtServiceOperationRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysFuncRoleInOrgRole by column FuncRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFuncRoleInOrgRole">See more about the SysFuncRoleInOrgRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFuncRoleInOrgRole.FuncRoleId))]
		public virtual List<SysFuncRoleInOrgRole> CollectionOfSysFuncRoleInOrgRoleByFuncRole { get; set; }

		/// <summary>
		/// Collection of SysFuncRoleInOrgRole by column OrgRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFuncRoleInOrgRole">See more about the SysFuncRoleInOrgRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFuncRoleInOrgRole.OrgRoleId))]
		public virtual List<SysFuncRoleInOrgRole> CollectionOfSysFuncRoleInOrgRoleByOrgRole { get; set; }

		/// <summary>
		/// Collection of SysLastUserPassword by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLastUserPassword">See more about the SysLastUserPassword model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLastUserPassword.SysAdminUnitId))]
		public virtual List<SysLastUserPassword> CollectionOfSysLastUserPasswordBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysLicPackageInRole by column SysRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicPackageInRole">See more about the SysLicPackageInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicPackageInRole.SysRoleId))]
		public virtual List<SysLicPackageInRole> CollectionOfSysLicPackageInRoleBySysRole { get; set; }

		/// <summary>
		/// Collection of SysLicUser by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicUser">See more about the SysLicUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicUser.SysUserId))]
		public virtual List<SysLicUser> CollectionOfSysLicUserBySysUser { get; set; }

		/// <summary>
		/// Collection of SysMsgUserSettings by column UserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserSettings">See more about the SysMsgUserSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserSettings.UserId))]
		public virtual List<SysMsgUserSettings> CollectionOfSysMsgUserSettingsByUser { get; set; }

		/// <summary>
		/// Collection of SysProcessSchemaOperationRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessSchemaOperationRight">See more about the SysProcessSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessSchemaOperationRight.SysAdminUnitId))]
		public virtual List<SysProcessSchemaOperationRight> CollectionOfSysProcessSchemaOperationRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysProfileData by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProfileData">See more about the SysProfileData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProfileData.SysUserId))]
		public virtual List<SysProfileData> CollectionOfSysProfileDataBySysUser { get; set; }

		/// <summary>
		/// Collection of SysRecentEntity by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRecentEntity">See more about the SysRecentEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRecentEntity.SysUserId))]
		public virtual List<SysRecentEntity> CollectionOfSysRecentEntityBySysUser { get; set; }

		/// <summary>
		/// Collection of SysRecoveryHashCode by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRecoveryHashCode">See more about the SysRecoveryHashCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRecoveryHashCode.SysAdminUnitId))]
		public virtual List<SysRecoveryHashCode> CollectionOfSysRecoveryHashCodeBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysRegistrationData by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRegistrationData">See more about the SysRegistrationData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRegistrationData.SysAdminUnitId))]
		public virtual List<SysRegistrationData> CollectionOfSysRegistrationDataBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysRepositoryUser by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRepositoryUser">See more about the SysRepositoryUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRepositoryUser.SysAdminUnitId))]
		public virtual List<SysRepositoryUser> CollectionOfSysRepositoryUserBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysRoleInMobWorkplace by column SysRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRoleInMobWorkplace">See more about the SysRoleInMobWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRoleInMobWorkplace.SysRoleId))]
		public virtual List<SysRoleInMobWorkplace> CollectionOfSysRoleInMobWorkplaceBySysRole { get; set; }

		/// <summary>
		/// Collection of SysSchemaAdminUnitRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnitRight">See more about the SysSchemaAdminUnitRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaAdminUnitRight.SysAdminUnitId))]
		public virtual List<SysSchemaAdminUnitRight> CollectionOfSysSchemaAdminUnitRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysSchema by column LockedById
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchema">See more about the SysSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchema.LockedById))]
		public virtual List<SysSchema> CollectionOfSysSchemaByLockedBy { get; set; }

		/// <summary>
		/// Collection of SysSchemaDefOperationRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaDefOperationRight">See more about the SysSchemaDefOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaDefOperationRight.SysAdminUnitId))]
		public virtual List<SysSchemaDefOperationRight> CollectionOfSysSchemaDefOperationRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysSchemaOperationRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSchemaOperationRight">See more about the SysSchemaOperationRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSchemaOperationRight.SysAdminUnitId))]
		public virtual List<SysSchemaOperationRight> CollectionOfSysSchemaOperationRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysSettingsValue by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsValue">See more about the SysSettingsValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsValue.SysAdminUnitId))]
		public virtual List<SysSettingsValue> CollectionOfSysSettingsValueBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysTwoFactorCode by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTwoFactorCode">See more about the SysTwoFactorCode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTwoFactorCode.SysAdminUnitId))]
		public virtual List<SysTwoFactorCode> CollectionOfSysTwoFactorCodeBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysUserInRole by column SysRoleId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserInRole">See more about the SysUserInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserInRole.SysRoleId))]
		public virtual List<SysUserInRole> CollectionOfSysUserInRoleBySysRole { get; set; }

		/// <summary>
		/// Collection of SysUserInRole by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserInRole">See more about the SysUserInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserInRole.SysUserId))]
		public virtual List<SysUserInRole> CollectionOfSysUserInRoleBySysUser { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchema by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchema">See more about the SysUserLevelSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchema.SysAdminUnitId))]
		public virtual List<SysUserLevelSchema> CollectionOfSysUserLevelSchemaBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysUserRoleNotInhByMng by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserRoleNotInhByMng">See more about the SysUserRoleNotInhByMng model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserRoleNotInhByMng.SysAdminUnitId))]
		public virtual List<SysUserRoleNotInhByMng> CollectionOfSysUserRoleNotInhByMngBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of SysUserSession by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserSession">See more about the SysUserSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserSession.SysUserId))]
		public virtual List<SysUserSession> CollectionOfSysUserSessionBySysUser { get; set; }

		/// <summary>
		/// Collection of TagAccessGrantee by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TagAccessGrantee">See more about the TagAccessGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TagAccessGrantee.SysAdminUnitId))]
		public virtual List<TagAccessGrantee> CollectionOfTagAccessGranteeBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of TotpSecret by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TotpSecret">See more about the TotpSecret model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TotpSecret.SysAdminUnitId))]
		public virtual List<TotpSecret> CollectionOfTotpSecretBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of TotpSetupToken by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.TotpSetupToken">See more about the TotpSetupToken model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.TotpSetupToken.SysAdminUnitId))]
		public virtual List<TotpSetupToken> CollectionOfTotpSetupTokenBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of UISwitcherAdminUnitUIType by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UISwitcherAdminUnitUIType">See more about the UISwitcherAdminUnitUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UISwitcherAdminUnitUIType.SysAdminUnitId))]
		public virtual List<UISwitcherAdminUnitUIType> CollectionOfUISwitcherAdminUnitUITypeBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of UserOAuthSharedAccess by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.UserOAuthSharedAccess">See more about the UserOAuthSharedAccess model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.UserOAuthSharedAccess.SysUserId))]
		public virtual List<UserOAuthSharedAccess> CollectionOfUserOAuthSharedAccessBySysUser { get; set; }

		/// <summary>
		/// Collection of VwCopilotSessionEx by column UserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx">See more about the VwCopilotSessionEx model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwCopilotSessionEx.UserId))]
		public virtual List<VwCopilotSessionEx> CollectionOfVwCopilotSessionExByUser { get; set; }

		/// <summary>
		/// Collection of VwEmployeesHierarchy by column ManagerUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEmployeesHierarchy">See more about the VwEmployeesHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEmployeesHierarchy.ManagerUserId))]
		public virtual List<VwEmployeesHierarchy> CollectionOfVwEmployeesHierarchyByManagerUser { get; set; }

		/// <summary>
		/// Collection of VwOAuthAppUser by column SysUserId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwOAuthAppUser">See more about the VwOAuthAppUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwOAuthAppUser.SysUserId))]
		public virtual List<VwOAuthAppUser> CollectionOfVwOAuthAppUserBySysUser { get; set; }

		/// <summary>
		/// Collection of VwRemindingsCount by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRemindingsCount">See more about the VwRemindingsCount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRemindingsCount.SysAdminUnitId))]
		public virtual List<VwRemindingsCount> CollectionOfVwRemindingsCountBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of VwSocialSubscription by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSocialSubscription">See more about the VwSocialSubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSocialSubscription.SysAdminUnitId))]
		public virtual List<VwSocialSubscription> CollectionOfVwSocialSubscriptionBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of VwSocialUnsubscription by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSocialUnsubscription">See more about the VwSocialUnsubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSocialUnsubscription.SysAdminUnitId))]
		public virtual List<VwSocialUnsubscription> CollectionOfVwSocialUnsubscriptionBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of VwSysAdminOperationGrantee by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminOperationGrantee">See more about the VwSysAdminOperationGrantee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminOperationGrantee.SysAdminUnitId))]
		public virtual List<VwSysAdminOperationGrantee> CollectionOfVwSysAdminOperationGranteeBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.SysAdminUnitId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of VwSysProcessSchemaUserRight by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessSchemaUserRight">See more about the VwSysProcessSchemaUserRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessSchemaUserRight.SysAdminUnitId))]
		public virtual List<VwSysProcessSchemaUserRight> CollectionOfVwSysProcessSchemaUserRightBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of VwUserEmailsCount by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwUserEmailsCount">See more about the VwUserEmailsCount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwUserEmailsCount.SysAdminUnitId))]
		public virtual List<VwUserEmailsCount> CollectionOfVwUserEmailsCountBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of VwUserRemindingsCount by column SysAdminUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwUserRemindingsCount">See more about the VwUserRemindingsCount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwUserRemindingsCount.SysAdminUnitId))]
		public virtual List<VwUserRemindingsCount> CollectionOfVwUserRemindingsCountBySysAdminUnit { get; set; }

		/// <summary>
		/// Collection of VwVisa by column DelegatedFromId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwVisa">See more about the VwVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwVisa.DelegatedFromId))]
		public virtual List<VwVisa> CollectionOfVwVisaByDelegatedFrom { get; set; }

		/// <summary>
		/// Collection of VwVisa by column VisaOwnerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwVisa">See more about the VwVisa model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwVisa.VisaOwnerId))]
		public virtual List<VwVisa> CollectionOfVwVisaByVisaOwner { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
