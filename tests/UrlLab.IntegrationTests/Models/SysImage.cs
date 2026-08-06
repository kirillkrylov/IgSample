#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysImage")]
	public class SysImage: BaseModel {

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

		[SchemaProperty("UploadedOn")]
		public DateTime UploadedOn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Data")]
		public string Data { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MimeType")]
		public string MimeType { get; set; }

		[SchemaProperty("HasRef")]
		public bool HasRef { get; set; }

		[SchemaProperty("PreviewData")]
		public string PreviewData { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Hash")]
		public string Hash { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Account by column AccountLogoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.AccountLogoId))]
		public virtual List<Account> CollectionOfAccountByAccountLogo { get; set; }

		/// <summary>
		/// Collection of ApplicationPage by column PreviewImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ApplicationPage">See more about the ApplicationPage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ApplicationPage.PreviewImageId))]
		public virtual List<ApplicationPage> CollectionOfApplicationPageByPreviewImage { get; set; }

		/// <summary>
		/// Collection of BaseCodeImageLookup by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCodeImageLookup">See more about the BaseCodeImageLookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCodeImageLookup.ImageId))]
		public virtual List<BaseCodeImageLookup> CollectionOfBaseCodeImageLookupByImage { get; set; }

		/// <summary>
		/// Collection of CallDirection by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallDirection">See more about the CallDirection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallDirection.ImageId))]
		public virtual List<CallDirection> CollectionOfCallDirectionByImage { get; set; }

		/// <summary>
		/// Collection of ChannelProvider by column IconId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChannelProvider">See more about the ChannelProvider model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChannelProvider.IconId))]
		public virtual List<ChannelProvider> CollectionOfChannelProviderByIcon { get; set; }

		/// <summary>
		/// Collection of Communication by column ImageLinkId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Communication">See more about the Communication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Communication.ImageLinkId))]
		public virtual List<Communication> CollectionOfCommunicationByImageLink { get; set; }

		/// <summary>
		/// Collection of CommunicationType by column ImageLinkId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CommunicationType">See more about the CommunicationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CommunicationType.ImageLinkId))]
		public virtual List<CommunicationType> CollectionOfCommunicationTypeByImageLink { get; set; }

		/// <summary>
		/// Collection of ConnectedOAuthClientApp by column LogoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConnectedOAuthClientApp">See more about the ConnectedOAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConnectedOAuthClientApp.LogoId))]
		public virtual List<ConnectedOAuthClientApp> CollectionOfConnectedOAuthClientAppByLogo { get; set; }

		/// <summary>
		/// Collection of Contact by column PhotoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.PhotoId))]
		public virtual List<Contact> CollectionOfContactByPhoto { get; set; }

		/// <summary>
		/// Collection of ContentBlock by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlock">See more about the ContentBlock model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlock.ImageId))]
		public virtual List<ContentBlock> CollectionOfContentBlockByImage { get; set; }

		/// <summary>
		/// Collection of ContentUserBlock by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentUserBlock">See more about the ContentUserBlock model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentUserBlock.ImageId))]
		public virtual List<ContentUserBlock> CollectionOfContentUserBlockByImage { get; set; }

		/// <summary>
		/// Collection of EmailTemplate by column PreviewImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplate">See more about the EmailTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplate.PreviewImageId))]
		public virtual List<EmailTemplate> CollectionOfEmailTemplateByPreviewImage { get; set; }

		/// <summary>
		/// Collection of ESNNotificationType by column IconId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESNNotificationType">See more about the ESNNotificationType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESNNotificationType.IconId))]
		public virtual List<ESNNotificationType> CollectionOfESNNotificationTypeByIcon { get; set; }

		/// <summary>
		/// Collection of FolderType by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderType">See more about the FolderType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderType.ImageId))]
		public virtual List<FolderType> CollectionOfFolderTypeByImage { get; set; }

		/// <summary>
		/// Collection of MailServer by column LogoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServer">See more about the MailServer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServer.LogoId))]
		public virtual List<MailServer> CollectionOfMailServerByLogo { get; set; }

		/// <summary>
		/// Collection of MessagePublisher by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessagePublisher">See more about the MessagePublisher model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessagePublisher.ImageId))]
		public virtual List<MessagePublisher> CollectionOfMessagePublisherByImage { get; set; }

		/// <summary>
		/// Collection of MultiLookupImage by column LookupImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MultiLookupImage">See more about the MultiLookupImage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MultiLookupImage.LookupImageId))]
		public virtual List<MultiLookupImage> CollectionOfMultiLookupImageByLookupImage { get; set; }

		/// <summary>
		/// Collection of NotificationsSettings by column SysImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.NotificationsSettings">See more about the NotificationsSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.NotificationsSettings.SysImageId))]
		public virtual List<NotificationsSettings> CollectionOfNotificationsSettingsBySysImage { get; set; }

		/// <summary>
		/// Collection of OAuthApplications by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthApplications">See more about the OAuthApplications model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthApplications.ImageId))]
		public virtual List<OAuthApplications> CollectionOfOAuthApplicationsByImage { get; set; }

		/// <summary>
		/// Collection of OAuthClientApp by column LogoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuthClientApp">See more about the OAuthClientApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuthClientApp.LogoId))]
		public virtual List<OAuthClientApp> CollectionOfOAuthClientAppByLogo { get; set; }

		/// <summary>
		/// Collection of PageTemplate by column PreviewImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PageTemplate">See more about the PageTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PageTemplate.PreviewImageId))]
		public virtual List<PageTemplate> CollectionOfPageTemplateByPreviewImage { get; set; }

		/// <summary>
		/// Collection of Portal_SysModule by column Image32Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Portal_SysModule">See more about the Portal_SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Portal_SysModule.Image32Id))]
		public virtual List<Portal_SysModule> CollectionOfPortal_SysModuleByImage32 { get; set; }

		/// <summary>
		/// Collection of Portal_SysModule by column LogoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Portal_SysModule">See more about the Portal_SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Portal_SysModule.LogoId))]
		public virtual List<Portal_SysModule> CollectionOfPortal_SysModuleByLogo { get; set; }

		/// <summary>
		/// Collection of SocialChannel by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannel">See more about the SocialChannel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannel.ImageId))]
		public virtual List<SocialChannel> CollectionOfSocialChannelByImage { get; set; }

		/// <summary>
		/// Collection of SysAppTemplate by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppTemplate">See more about the SysAppTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppTemplate.ImageId))]
		public virtual List<SysAppTemplate> CollectionOfSysAppTemplateByImage { get; set; }

		/// <summary>
		/// Collection of SysAppTemplateInfoItem by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAppTemplateInfoItem">See more about the SysAppTemplateInfoItem model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAppTemplateInfoItem.ImageId))]
		public virtual List<SysAppTemplateInfoItem> CollectionOfSysAppTemplateInfoItemByImage { get; set; }

		/// <summary>
		/// Collection of SysChartSeriesKind by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysChartSeriesKind">See more about the SysChartSeriesKind model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysChartSeriesKind.ImageId))]
		public virtual List<SysChartSeriesKind> CollectionOfSysChartSeriesKindByImage { get; set; }

		/// <summary>
		/// Collection of SysCulture by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCulture">See more about the SysCulture model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCulture.ImageId))]
		public virtual List<SysCulture> CollectionOfSysCultureByImage { get; set; }

		/// <summary>
		/// Collection of SysImageInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysImageInTag">See more about the SysImageInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysImageInTag.EntityId))]
		public virtual List<SysImageInTag> CollectionOfSysImageInTagByEntity { get; set; }

		/// <summary>
		/// Collection of SysModuleAnalyticsReport by column LogoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReport">See more about the SysModuleAnalyticsReport model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReport.LogoId))]
		public virtual List<SysModuleAnalyticsReport> CollectionOfSysModuleAnalyticsReportByLogo { get; set; }

		/// <summary>
		/// Collection of SysModule by column Image32Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModule">See more about the SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModule.Image32Id))]
		public virtual List<SysModule> CollectionOfSysModuleByImage32 { get; set; }

		/// <summary>
		/// Collection of SysModule by column LogoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModule">See more about the SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModule.LogoId))]
		public virtual List<SysModule> CollectionOfSysModuleByLogo { get; set; }

		/// <summary>
		/// Collection of SysModuleByUIType by column Image32Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleByUIType">See more about the SysModuleByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleByUIType.Image32Id))]
		public virtual List<SysModuleByUIType> CollectionOfSysModuleByUITypeByImage32 { get; set; }

		/// <summary>
		/// Collection of SysModuleByUIType by column LogoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleByUIType">See more about the SysModuleByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleByUIType.LogoId))]
		public virtual List<SysModuleByUIType> CollectionOfSysModuleByUITypeByLogo { get; set; }

		/// <summary>
		/// Collection of SysMsgUserState by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserState">See more about the SysMsgUserState model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserState.ImageId))]
		public virtual List<SysMsgUserState> CollectionOfSysMsgUserStateByImage { get; set; }

		/// <summary>
		/// Collection of SysMsgUserStateReason by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysMsgUserStateReason">See more about the SysMsgUserStateReason model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysMsgUserStateReason.ImageId))]
		public virtual List<SysMsgUserStateReason> CollectionOfSysMsgUserStateReasonByImage { get; set; }

		/// <summary>
		/// Collection of SysOperationResult by column ImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysOperationResult">See more about the SysOperationResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysOperationResult.ImageId))]
		public virtual List<SysOperationResult> CollectionOfSysOperationResultByImage { get; set; }

		/// <summary>
		/// Collection of SysProcessUserTask by column SysImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessUserTask">See more about the SysProcessUserTask model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessUserTask.SysImageId))]
		public virtual List<SysProcessUserTask> CollectionOfSysProcessUserTaskBySysImage { get; set; }

		/// <summary>
		/// Collection of SysUserProfile by column PhotoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserProfile">See more about the SysUserProfile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserProfile.PhotoId))]
		public virtual List<SysUserProfile> CollectionOfSysUserProfileByPhoto { get; set; }

		/// <summary>
		/// Collection of VwPageTemplate by column PreviewImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwPageTemplate">See more about the VwPageTemplate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwPageTemplate.PreviewImageId))]
		public virtual List<VwPageTemplate> CollectionOfVwPageTemplateByPreviewImage { get; set; }

		/// <summary>
		/// Collection of VwProcessLib by column StartOptionsImageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLib">See more about the VwProcessLib model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLib.StartOptionsImageId))]
		public virtual List<VwProcessLib> CollectionOfVwProcessLibByStartOptionsImage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
